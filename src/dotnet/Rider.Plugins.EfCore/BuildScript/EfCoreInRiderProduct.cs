using JetBrains.Application.BuildScript.Compile;
using JetBrains.Application.BuildScript.Solution;
using JetBrains.Build;
using JetBrains.Rider.Backend.BuildScript;
using JetBrains.Util;

namespace Rider.Plugins.EfCore.BuildScript;

public class EfCoreInRiderProduct
{
  public static readonly SubplatformName ThisSubplatformName =
    new((RelativePath)"Plugins" / "rider-efcore" / "src" / "dotnet" / "Rider.Plugins.EfCore");

  public const string PluginId = "me.seclerp.rider.plugins.efcore";

  public const string ProductTechnicalName = "EfCore";

  [BuildStep]
  public static SubplatformComponentForPackagingFast[] ProductMetaDependency(AllAssembliesOnSources allassSrc) =>
    RiderProductComponents.CreateIfOnSources(allassSrc, ThisSubplatformName);
}
