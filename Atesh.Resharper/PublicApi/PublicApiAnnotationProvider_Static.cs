using JetBrains.Annotations;
using JetBrains.Metadata.Reader.API;
using JetBrains.Metadata.Reader.Impl;
using JetBrains.ProjectModel;
using JetBrains.ProjectModel.Properties.Managed;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.Modules;

namespace Atesh.Resharper.PublicApi
{
    public partial class PublicApiAnnotationProvider
    {
        static readonly IClrTypeName UsedImplicitlyAttributeName = new ClrTypeName(typeof(UsedImplicitlyAttribute).FullName);

        static bool IsExternallyAccessibleLibraryDeclaration(IDeclaredElement Element)
        {
            if (!(Element is ITypeMember Member) || !(Member.Module is IProjectPsiModule ProjectModule)) return false;

            for (var Declaration = Member; Declaration != null; Declaration = Declaration.ContainingType)
            {
                var Rights = Declaration.GetAccessRights();

                if (Rights == AccessRights.PUBLIC) continue;
                if (Rights != AccessRights.PROTECTED && Rights != AccessRights.PROTECTED_OR_INTERNAL || Declaration.ContainingType == null || Declaration.ContainingType.IsSealed) return false;
            }

            var Project = ProjectModule.Project;

            if (!Project.GetSolution().GetSettingsStore().GetValue((AteshSettings Settings) => Settings.TreatPublicLibraryDeclarationsAsImplicitlyUsed)) return false;

            return Project.ProjectProperties.ActiveConfigurations.TryGetConfiguration(ProjectModule.TargetFrameworkId) is IManagedProjectConfiguration Configuration && Configuration.OutputType == ProjectOutputType.LIBRARY;
        }
    }
}