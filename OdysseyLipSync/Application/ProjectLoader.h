#pragma once
#include "ProductionWorkflow.h"
namespace OdysseyLipSync { namespace Application {
    public ref class PreparedProject sealed {
    public:
        ProductionWorkflow^ Workflow;
        PreparedDocument^ Document;
        String^ ClipId;
        String^ RequestedPath;
        String^ Warning;
    };
    /// <summary>Disk access, validation, decoding and snapshot preparation run on the caller's worker.</summary>
    public ref class ProjectLoader abstract sealed {
    public:
        static PreparedProject^ Load(String^ path,System::Threading::CancellationToken token);
        static PreparedDocument^ LoadClip(ProductionWorkflow^ model,ProductionClip^ clip,System::Threading::CancellationToken token);
    };
}}
