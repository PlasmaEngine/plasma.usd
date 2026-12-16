using System.IO;
using PlasmaBuild.Core.Configuration;
using PlasmaBuild.Core.Rules;

// Compile the SDK's unchanged MikkTSpace source into the package. Its engine DLL symbols are not exported.
public class UsdMikkModule : ModuleRules
{
    public UsdMikkModule(BuildContext context) : base(context)
    {
        Type = ModuleType.ThirdParty;
        // The sources are one-line files in the package that include the SDK's; compiling the SDK folder directly
        // mirrors its full path below Intermediate, which passes MAX_PATH (cl D8022) with a deep SDK checkout.
        SourceDirectory = "ThirdParty/SdkMikktspace";
        PublicIncludePaths.Add(Path.Combine(PlasmaPackageSdk.Root, "Code", "ThirdParty"));
        ExportsSymbols = false;
        CStandard = CStandard.C17;
        OptimizeCode = OptimizationLevel.Shipping;
    }
}
