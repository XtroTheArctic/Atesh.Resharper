using JetBrains.ReSharper.Psi;

namespace Atesh.Resharper;

static class DeclarationAccessibility
{
    public static bool IsExternallyAccessible(ITypeMember Member)
    {
        if (IsExternallyAccessible(Member.GetAccessRights(), Member.ContainingType))
        {
            for (var ContainingType = Member.ContainingType; ContainingType != null; ContainingType = ContainingType.GetContainingType())
            {
                if (ContainingType is not IAccessRightsOwner AccessRightsOwner || !IsExternallyAccessible(AccessRightsOwner.GetAccessRights(), ContainingType.GetContainingType())) return false;
            }

            return true;
        }

        return false;
    }

    static bool IsExternallyAccessible(AccessRights Rights, ITypeElement ContainingType) => Rights == AccessRights.PUBLIC || Rights is AccessRights.PROTECTED or AccessRights.PROTECTED_OR_INTERNAL && ContainingType is ITypeMember { IsSealed: false };
}