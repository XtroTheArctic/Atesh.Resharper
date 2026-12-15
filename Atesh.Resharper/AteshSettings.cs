using JetBrains.Application.Settings;
using JetBrains.ReSharper.Resources.Settings;

namespace Atesh.Resharper;

[SettingsKey(typeof(CodeInspectionSettings), "Atesh")]
public class AteshSettings
{
    [SettingsEntry(true, "Treat externally accessible declarations in library projects as implicitly used")]
    public bool TreatPublicLibraryDeclarationsAsImplicitlyUsed;

    [SettingsEntry(true, "Treat parameters of externally accessible overridable methods as implicitly used")]
    public bool TreatOverridableMethodParametersAsImplicitlyUsed;
}