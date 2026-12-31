// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
double PlaybackDeadline(double now,double targetPeriod);
namespace OdysseyLipSync { namespace Forms {
    using namespace System;
    using System::Diagnostics::Stopwatch;
    using System::Threading::Thread;
    using System::Threading::Interlocked;

    // Skip missed deadlines and post at most one frame. All HWNDs and the
    // document remain on the UI thread, including during nested modal loops.
    ref class PlaybackScheduler sealed {
        [Runtime::InteropServices::DllImport("kernel32.dll", EntryPoint="CreateWaitableTimerExW", ExactSpelling=true)]
        static IntPtr CreateTimer(IntPtr attributes,IntPtr name,unsigned flags,unsigned access);
        [Runtime::InteropServices::DllImport("kernel32.dll", EntryPoint="SetWaitableTimer")]
        static bool Arm(IntPtr timer,long long% due,int period,IntPtr callback,IntPtr arg,bool resume);
        System::Threading::SynchronizationContext^ ui_;
        System::Threading::SendOrPostCallback^ dispatch_;
        System::Threading::AutoResetEvent^ changed_;
        System::Threading::EventWaitHandle^ alarm_;
        Thread^ worker_;
        EventHandler^ tick_;
        int rate_,pending_,epoch_,failed_;
        void Dispatch(Object^ token) {
            try {
                if(tick_!=nullptr && rate_>0 && safe_cast<int>(token)==epoch_)tick_(this,EventArgs::Empty);
            } finally { Interlocked::Exchange(pending_,0); }
        }
        void Run() {
            auto waits=gcnew array<System::Threading::WaitHandle^>{changed_,alarm_};
            auto handle=alarm_->SafeWaitHandle->DangerousGetHandle();
            for(;;) {
                int epoch=Thread::VolatileRead(epoch_);
                int rate=Thread::VolatileRead(rate_);
                if(rate<0)return;
                if(!rate){changed_->WaitOne();continue;}
                double period=Stopwatch::Frequency/static_cast<double>(rate);
                double next=PlaybackDeadline(static_cast<double>(Stopwatch::GetTimestamp()),period);
                int resync=rate;
                while(epoch==Thread::VolatileRead(epoch_)) {
                    long long due=-Math::Max(1LL,static_cast<long long>((next-Stopwatch::GetTimestamp())*10000000.0/Stopwatch::Frequency));
                    bool armed=Arm(handle,due,0,IntPtr::Zero,IntPtr::Zero,false);
                    if(!armed)Interlocked::Exchange(failed_,1);
                    if(armed && System::Threading::WaitHandle::WaitAny(waits)==0)break;
                    if(Interlocked::CompareExchange(pending_,1,0)==0) {
                        try {ui_->Post(dispatch_,epoch);}
                        catch(InvalidOperationException^){return;}
                    }
                    if(!armed)return;
                    next+=period*Math::Max(1.0,1.0+Math::Floor((Stopwatch::GetTimestamp()-next)/period));
                    if(--resync==0){
                        // Follow fractional display rates without a sudden extra tick.
                        double aligned=PlaybackDeadline(next-period*.5,period);
                        if(Math::Abs(aligned-next)<period*.2)next=aligned;
                        resync=rate;
                    }
                }
            }
        }
    public:
        PlaybackScheduler(EventHandler^ tick) {
            tick_=tick;ui_=gcnew System::Windows::Forms::WindowsFormsSynchronizationContext();
            dispatch_=gcnew System::Threading::SendOrPostCallback(this,&PlaybackScheduler::Dispatch);
            IntPtr handle=CreateTimer(IntPtr::Zero,IntPtr::Zero,2,0x100002);
            if(handle==IntPtr::Zero)handle=CreateTimer(IntPtr::Zero,IntPtr::Zero,0,0x100002);
            if(handle==IntPtr::Zero){failed_=1;return;}
            changed_=gcnew System::Threading::AutoResetEvent(false);
            alarm_=gcnew System::Threading::EventWaitHandle(false,System::Threading::EventResetMode::AutoReset);
            alarm_->SafeWaitHandle=gcnew Microsoft::Win32::SafeHandles::SafeWaitHandle(handle,true);
            worker_=gcnew Thread(gcnew System::Threading::ThreadStart(this,&PlaybackScheduler::Run));
            worker_->IsBackground=true;worker_->Name="LipSync frame pacing";worker_->Start();
        }
        property int Rate {int get(){return rate_;}}
        bool SetRate(int rate) {
            if(Thread::VolatileRead(failed_))return false;
            if(rate_!=rate){Interlocked::Exchange(rate_,rate);Interlocked::Increment(epoch_);changed_->Set();}
            return true;
        }
        ~PlaybackScheduler() {
            tick_=nullptr;
            if(worker_!=nullptr){
                Interlocked::Exchange(rate_,-1);Interlocked::Increment(epoch_);changed_->Set();
                worker_->Join();delete changed_;delete alarm_;worker_=nullptr;
            }
        }
    };
}}
