#include "Modules/ModuleManager.h"
class FOdysseySDKModule : public IModuleInterface
{
public:
    virtual bool SupportsDynamicReloading() override { return false; }
};
IMPLEMENT_MODULE(FOdysseySDKModule, OdysseySDK)
