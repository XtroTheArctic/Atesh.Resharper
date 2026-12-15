using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.UI.Options;
using JetBrains.Application.UI.Options.OptionsDialog;
using JetBrains.IDE.UI.Options;
using JetBrains.Lifetimes;
using JetBrains.ReSharper.Daemon.SolutionAnalysis.Resources;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Feature.Services.Daemon.OptionPages;

namespace Atesh.Resharper;

[ZoneMarker(typeof(DaemonZone))]
[OptionsPage("Atesh", "Atesh", typeof(SolutionAnalysisThemedIcons.FindSimilarIssues), ParentId = CodeInspectionPage.PID)]
public class AteshOptionsPage : BeSimpleOptionsPage
{
    public AteshOptionsPage(Lifetime Lifetime, OptionsPageContext PageContext, OptionsSettingsSmartContext SettingsContext) : base(Lifetime, PageContext, SettingsContext)
    {
        AddBoolOption((AteshSettings Settings) => Settings.TreatPublicLibraryDeclarationsAsImplicitlyUsed, "Treat externally accessible declarations in library projects as implicitly used");
        AddBoolOption((AteshSettings Settings) => Settings.TreatOverridableMethodParametersAsImplicitlyUsed, "Treat parameters of externally accessible overridable methods as implicitly used");
    }
}