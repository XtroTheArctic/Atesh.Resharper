using JetBrains.Annotations;
using JetBrains.Metadata.Reader.API;
using JetBrains.Metadata.Reader.Impl;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Properties.Managed;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.Modules;

namespace Atesh.Resharper.PublicApi;

public partial class PublicApiAnnotationProvider
{
    static readonly IClrTypeName UsedImplicitlyAttributeName = new ClrTypeName(typeof(UsedImplicitlyAttribute).FullName);

    internal static bool IsExternallyAccessibleLibraryDeclaration(IDeclaredElement Element)
    {
        if (Element is not ITypeMember Member || !DeclarationAccessibility.IsExternallyAccessible(Member) || Member.Module is not IProjectPsiModule ProjectModule) return false;

        var Project = ProjectModule.Project;

        if (!Project.GetSolution().GetSettingsStore().GetValue((AteshSettings Settings) => Settings.TreatPublicLibraryDeclarationsAsImplicitlyUsed)) return false;

        return Project.ProjectProperties.ActiveConfigurations.TryGetConfiguration(ProjectModule.TargetFrameworkId) is IManagedProjectConfiguration { OutputType: ProjectOutputType.LIBRARY };
    }
}