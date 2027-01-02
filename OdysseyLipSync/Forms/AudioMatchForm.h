#pragma once
#include "../UI/OdysseyWindow.h"
#include "../Application/DocumentSession.h"
using namespace System;
using namespace System::Windows::Forms;
using namespace Odyssey::Classes::Systems::Dialogue::Alignment;

namespace OdysseyLipSync { namespace Forms {
    /// <summary>Independent audition and export surface for acoustic transcript-to-screenplay candidates.</summary>
    public ref class AudioMatchForm sealed : public OdysseyLipSync::UI::OdysseyWindow
    {
    public:
        AudioMatchForm(Application::DocumentSession^ session, DialogueAudioMatchReport^ report);
    private:
        void PausePlayback(Object^ sender,EventArgs^ e);
        void StopPlayback(Object^ sender,EventArgs^ e);
        Application::DocumentSession^ session_;
        DialogueAudioMatchReport^ report_;
        Odyssey::Classes::Systems::Dialogue::Audio::PcmAudio^ audio_;
        DataGridView^ grid_;
        void SeekSelected(Object^ sender, EventArgs^ e);
        void PlaySelected(Object^ sender, EventArgs^ e);
        void Export(Object^ sender, EventArgs^ e);
    };
}}
