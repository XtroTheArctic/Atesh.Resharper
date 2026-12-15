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

        internal static bool IsExternallyAccessibleLibraryDeclaration(IDeclaredElement Element)
        {
            if (!(Element is ITypeMember Member) || !IsExternallyAccessible(Member.GetAccessRights(), Member.ContainingType) || !(Member.Module is IProjectPsiModule ProjectModule)) return false;

            for (var ContainingType = Member.ContainingType; ContainingType != null; ContainingType = ContainingType.GetContainingType())
            {
                if (!(ContainingType is IAccessRightsOwner AccessRightsOwner) || !IsExternallyAccessible(AccessRightsOwner.GetAccessRights(), ContainingType.GetContainingType())) return false;
            }

            var Project = ProjectModule.Project;

            if (!Project.GetSolution().GetSettingsStore().GetValue((AteshSettings Settings) => Settings.TreatPublicLibraryDeclarationsAsImplicitlyUsed)) return false;

            return Project.ProjectProperties.ActiveConfigurations.TryGetConfiguration(ProjectModule.TargetFrameworkId) is IManagedProjectConfiguration Configuration && Configuration.OutputType == ProjectOutputType.LIBRARY;
        }

        static bool IsExternallyAccessible(AccessRights Rights, ITypeElement ContainingType) => Rights == AccessRights.PUBLIC || (Rights == AccessRights.PROTECTED || Rights == AccessRights.PROTECTED_OR_INTERNAL) && ContainingType is ITypeMember ContainingMember && !ContainingMember.IsSealed;
    }
}