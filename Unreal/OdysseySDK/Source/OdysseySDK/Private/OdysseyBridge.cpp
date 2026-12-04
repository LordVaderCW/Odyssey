#include "OdysseyBridge.h"
#include "Async/Async.h"
#include "Dom/JsonObject.h"
#include "HAL/FileManager.h"
#include "HAL/RunnableThread.h"
#include "Misc/Paths.h"
#include "Serialization/JsonReader.h"
#include "Serialization/JsonSerializer.h"
#include "Policies/CondensedJsonPrintPolicy.h"

namespace
{
    FString DecodeUtf8(const TArray<uint8>& Bytes)
    {
        if (Bytes.IsEmpty()) return FString();
        const FUTF8ToTCHAR Converted(reinterpret_cast<const ANSICHAR*>(Bytes.GetData()), Bytes.Num());
        return FString(Converted.Length(), Converted.Get());
    }
}

FOdysseyBridge::FOdysseyBridge(FString InExecutable, float InTimeout)
    : Executable(MoveTemp(InExecutable)), Timeout(FMath::Clamp(InTimeout, 1.0f, 600.0f))
{
    Wake = FPlatformProcess::GetSynchEventFromPool(false);
    Thread = FRunnableThread::Create(this, TEXT("Odyssey SDK Bridge"));
}

FOdysseyBridge::~FOdysseyBridge()
{
    Stop();
    if (Thread) { Thread->WaitForCompletion(); delete Thread; }
    FPlatformProcess::ReturnSynchEventToPool(Wake);
}

bool FOdysseyBridge::Enqueue(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback)
{
    if (!Thread || bStopping || Pending.GetValue() >= 64) return false;
    Pending.Increment();
    Queue.Enqueue({ Tool, Value, MoveTemp(Callback) });
    Wake->Trigger();
    return true;
}

void FOdysseyBridge::Stop() { bStopping = true; Wake->Trigger(); }

void FOdysseyBridge::Deliver(FOdysseyResultCallback Callback, FOdysseyCommandResult Result)
{
    AsyncTask(ENamedThreads::GameThread, [Callback = MoveTemp(Callback), Result = MoveTemp(Result)]() mutable {
        Callback.ExecuteIfBound(Result);
    });
}

uint32 FOdysseyBridge::Run()
{
    while (!bStopping)
    {
        FRequest Request;
        if (!Queue.Dequeue(Request)) { Wake->Wait(50); continue; }
        FOdysseyCommandResult Result = Execute(Request);
        Deliver(MoveTemp(Request.Callback), MoveTemp(Result));
        Pending.Decrement();
    }
    Close();
    FRequest Request;
    while (Queue.Dequeue(Request))
    {
        Deliver(MoveTemp(Request.Callback), FOdysseyCommandResult::Failure(TEXT("Odyssey connection closed. The command was not run.")));
        Pending.Decrement();
    }
    return 0;
}

bool FOdysseyBridge::Connect(FString& Error)
{
    if (Process.IsValid() && FPlatformProcess::IsProcRunning(Process)) return true;
    if (Process.IsValid()) bSessionLost = true;
    Close();
    if (bSessionLost)
    {
        Error = TEXT("The Odyssey session ended. Disconnect, then configure the game again; in-memory state was lost."); return false;
    }
    if (!IFileManager::Get().FileExists(*Executable))
    {
        Error = TEXT("Odyssey terminal not found. Stage the host or set its executable in Project Settings > Plugins > Odyssey SDK. Path: ") + Executable;
        return false;
    }
    void* ChildOut = nullptr;
    void* ChildIn = nullptr;
    void* ChildError = nullptr;
    const bool bPipes = FPlatformProcess::CreatePipe(ReadOut, ChildOut) &&
        FPlatformProcess::CreatePipe(ChildIn, WriteIn, true) && FPlatformProcess::CreatePipe(ReadError, ChildError);
    if (bPipes)
        Process = FPlatformProcess::CreateProc(*Executable, TEXT("--mcp"), false, true, true, nullptr,
            0, *FPaths::GetPath(Executable), ChildOut, ChildIn, ChildError);
    FPlatformProcess::ClosePipe(nullptr, ChildOut);
    FPlatformProcess::ClosePipe(ChildIn, nullptr);
    FPlatformProcess::ClosePipe(nullptr, ChildError);
    if (!Process.IsValid())
    { Close(); Error = TEXT("Could not start Odyssey. Check the .NET Framework installation and host DLLs."); return false; }
    const TSharedRef<FJsonObject> Params = MakeShared<FJsonObject>();
    Params->SetStringField(TEXT("protocolVersion"), TEXT("2025-11-25"));
    Params->SetObjectField(TEXT("capabilities"), MakeShared<FJsonObject>());
    const TSharedRef<FJsonObject> Client = MakeShared<FJsonObject>();
    Client->SetStringField(TEXT("name"), TEXT("odyssey-unreal"));
    Client->SetStringField(TEXT("version"), TEXT("0.1.0"));
    Params->SetObjectField(TEXT("clientInfo"), Client);
    TSharedPtr<FJsonObject> Result;
    if (!Exchange(TEXT("initialize"), Params, Result, Error)) { Close(); return false; }
    FString Version;
    if (!Result->TryGetStringField(TEXT("protocolVersion"), Version) || Version != TEXT("2025-11-25"))
    { Error = TEXT("Unsupported MCP protocol version."); Close(); return false; }
    const TSharedRef<FJsonObject> Ready = MakeShared<FJsonObject>();
    Ready->SetStringField(TEXT("jsonrpc"), TEXT("2.0"));
    Ready->SetStringField(TEXT("method"), TEXT("notifications/initialized"));
    if (!Send(Ready, Error)) { Close(); return false; }
    return true;
}

void FOdysseyBridge::Close()
{
    FPlatformProcess::ClosePipe(nullptr, WriteIn); WriteIn = nullptr;
    if (Process.IsValid())
    {
        const double Deadline = FPlatformTime::Seconds() + 0.25;
        while (FPlatformProcess::IsProcRunning(Process) && FPlatformTime::Seconds() < Deadline)
            FPlatformProcess::Sleep(0.01f);
        if (FPlatformProcess::IsProcRunning(Process)) FPlatformProcess::TerminateProc(Process, true);
        FPlatformProcess::CloseProc(Process);
        Process.Reset();
    }
    FPlatformProcess::ClosePipe(ReadOut, nullptr); ReadOut = nullptr;
    FPlatformProcess::ClosePipe(ReadError, nullptr); ReadError = nullptr;
    Incoming.Reset(); Diagnostics.Reset();
}

bool FOdysseyBridge::Send(const TSharedRef<FJsonObject>& Message, FString& Error)
{
    FString Text;
    const auto Writer = TJsonWriterFactory<TCHAR, TCondensedJsonPrintPolicy<TCHAR>>::Create(&Text);
    FJsonSerializer::Serialize(Message, Writer);
    Text += TEXT("\n");
    FTCHARToUTF8 Bytes(*Text);
    int32 Written = 0;
    if (!FPlatformProcess::WritePipe(WriteIn, reinterpret_cast<const uint8*>(Bytes.Get()), Bytes.Length(), &Written) || Written != Bytes.Length())
    { Error = TEXT("Could not send the command to Odyssey."); return false; }
    return true;
}

bool FOdysseyBridge::Exchange(const FString& Method, const TSharedRef<FJsonObject>& Params, TSharedPtr<FJsonObject>& Result, FString& Error)
{
    const int32 Id = ++NextId;
    const TSharedRef<FJsonObject> Message = MakeShared<FJsonObject>();
    Message->SetStringField(TEXT("jsonrpc"), TEXT("2.0"));
    Message->SetNumberField(TEXT("id"), Id);
    Message->SetStringField(TEXT("method"), Method);
    Message->SetObjectField(TEXT("params"), Params);
    return Send(Message, Error) && ReadResponse(Id, Result, Error);
}

bool FOdysseyBridge::ReadResponse(int32 Id, TSharedPtr<FJsonObject>& Result, FString& Error)
{
    const double Deadline = FPlatformTime::Seconds() + Timeout;
    while (!bStopping && FPlatformTime::Seconds() < Deadline)
    {
        TArray<uint8> Bytes;
        FPlatformProcess::ReadPipeToArray(ReadOut, Bytes);
        Incoming.Append(Bytes);
        Bytes.Reset();
        FPlatformProcess::ReadPipeToArray(ReadError, Bytes);
        Diagnostics.Append(Bytes.GetData(), FMath::Min(Bytes.Num(), 65536 - Diagnostics.Num()));
        if (Incoming.Num() > 4 * 1024 * 1024) { Error = TEXT("Odyssey response exceeded 4 MiB."); return false; }
        int32 End;
        while (Incoming.Find(static_cast<uint8>('\n'), End))
        {
            TArray<uint8> Line;
            Line.Append(Incoming.GetData(), End);
            Incoming.RemoveAt(0, End + 1, EAllowShrinking::No);
            TSharedPtr<FJsonObject> Message;
            if (!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(DecodeUtf8(Line)), Message) || !Message.IsValid())
            { Error = TEXT("Odyssey wrote invalid JSON to the protocol stream."); return false; }
            if (!Message->HasField(TEXT("id"))) continue;
            double ResponseId;
            if (!Message->TryGetNumberField(TEXT("id"), ResponseId) || ResponseId != Id)
            { Error = TEXT("Unexpected Odyssey response identifier."); return false; }
            const TSharedPtr<FJsonObject>* Object;
            if (Message->TryGetObjectField(TEXT("error"), Object))
            {
                (*Object)->TryGetStringField(TEXT("message"), Error);
                if (Error.IsEmpty()) Error = TEXT("Odyssey returned a protocol error.");
                return false;
            }
            if (!Message->TryGetObjectField(TEXT("result"), Object))
            { Error = TEXT("Odyssey response did not contain a result."); return false; }
            Result = *Object;
            return true;
        }
        if (!FPlatformProcess::IsProcRunning(Process))
        { Error = TEXT("Odyssey process exited. ") + DecodeUtf8(Diagnostics); return false; }
        FPlatformProcess::Sleep(0.01f);
    }
    Error = bStopping ? TEXT("Odyssey connection closed.") : TEXT("Odyssey command timed out. The host was stopped; session state was lost.");
    return false;
}

FOdysseyCommandResult FOdysseyBridge::Execute(const FRequest& Request)
{
    FString Error;
    if (!Connect(Error)) return FOdysseyCommandResult::Failure(Error);
    const TSharedRef<FJsonObject> Params = MakeShared<FJsonObject>();
    Params->SetStringField(TEXT("name"), Request.Tool);
    const TSharedRef<FJsonObject> Arguments = MakeShared<FJsonObject>();
    if (Request.Tool == TEXT("terminal_execute")) Arguments->SetStringField(TEXT("command"), Request.Value);
    Params->SetObjectField(TEXT("arguments"), Arguments);
    TSharedPtr<FJsonObject> Response;
    if (!Exchange(TEXT("tools/call"), Params, Response, Error))
    { bSessionLost = true; Close(); return FOdysseyCommandResult::Failure(Error); }
    const TSharedPtr<FJsonObject>* Data;
    FOdysseyCommandResult Result;
    double ExitCode;
    bool bIsError;
    if (!Response->TryGetObjectField(TEXT("structuredContent"), Data) ||
        !(*Data)->TryGetNumberField(TEXT("exitCode"), ExitCode) ||
        !(*Data)->TryGetStringField(TEXT("stdout"), Result.Output) ||
        !(*Data)->TryGetStringField(TEXT("stderr"), Result.Error) ||
        !(*Data)->TryGetBoolField(TEXT("truncated"), Result.bTruncated) ||
        !Response->TryGetBoolField(TEXT("isError"), bIsError))
        return FOdysseyCommandResult::Failure(TEXT("Odyssey returned an incomplete tool result."));
    Result.ExitCode = static_cast<int32>(ExitCode);
    Result.bSuccess = !bIsError && Result.ExitCode == 0;
    return Result;
}
