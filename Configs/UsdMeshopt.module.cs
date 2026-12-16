using System.IO;
using PlasmaBuild.Core.Configuration;
using PlasmaBuild.Core.Rules;

public class UsdMeshoptModule : ModuleRules
{
    public UsdMeshoptModule(BuildContext context) : base(context)
    {
        Type = ModuleType.ThirdParty;
        // The sources are one-line files in the package that include the SDK's; compiling the SDK folder directly
        // mirrors its full path below Intermediate, which passes MAX_PATH (cl D8022) with a deep SDK checkout.
        SourceDirectory = "ThirdParty/SdkMeshoptimizer";
        PublicIncludePaths.Add(Path.Combine(PlasmaPackageSdk.Root, "Code", "ThirdParty"));
        ExportsSymbols = false;
        CppStandard = CppStandard.Cpp20;
        OptimizeCode = OptimizationLevel.Shipping;
    }
}
