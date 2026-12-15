using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp.Tree;
using JetBrains.ReSharper.Psi.Tree;

namespace Atesh.Resharper.MemberOrderInspection;

partial class RecursiveElementProcessor
{
    static (MemberOrder MemberOrder, bool IsStatic) GetMemberType(ICSharpDeclaration Declaration) =>
        Declaration switch
        {
            IPropertyDeclaration PropertyDeclaration => (GetMemberOrder(PropertyDeclaration.GetAccessRights(), MemberOrder.PublicProperty), PropertyDeclaration.IsStatic),
            IIndexerDeclaration IndexerDeclaration => (MemberOrder.Indexer, IndexerDeclaration.IsStatic),
            IEventDeclaration EventDeclaration => (GetMemberOrder(EventDeclaration.GetAccessRights(), MemberOrder.PublicEvent), EventDeclaration.IsStatic),
            IFieldDeclaration FieldDeclaration => (GetMemberOrder(FieldDeclaration.GetAccessRights(), MemberOrder.PublicField), FieldDeclaration.IsStatic),
            IConstructorDeclaration ConstructorDeclaration => (GetMemberOrder(ConstructorDeclaration.GetAccessRights(), MemberOrder.PublicConstructor), ConstructorDeclaration.IsStatic),
            IDestructorDeclaration DestructorDeclaration => (MemberOrder.Destructor, DestructorDeclaration.IsStatic),
            IMethodDeclaration MethodDeclaration => (MemberOrder.Method, MethodDeclaration.IsStatic),
            IInterfaceDeclaration => (MemberOrder.Interface, false),
            IStructDeclaration => (MemberOrder.Struct, false),
            IClassDeclaration ClassDeclaration => (MemberOrder.Class, ClassDeclaration.IsStatic),
            IConstantDeclaration ConstantDeclaration => (GetMemberOrder(ConstantDeclaration.GetAccessRights(), MemberOrder.PublicConstant), false),
            IDelegateDeclaration => (MemberOrder.Delegate, false),
            IEnumDeclaration => (MemberOrder.Enum, false),
            _ => (MemberOrder.None, false)
        };

    static MemberOrder GetMemberOrder(AccessRights AccessRights, MemberOrder PublicMemberOrder) =>
        AccessRights switch
        {
            AccessRights.PUBLIC => PublicMemberOrder,
            AccessRights.INTERNAL => PublicMemberOrder + 1,
            AccessRights.PROTECTED_OR_INTERNAL => PublicMemberOrder + 2,
            AccessRights.PROTECTED => PublicMemberOrder + 3,
            AccessRights.PROTECTED_AND_INTERNAL => PublicMemberOrder + 4,
            _ => PublicMemberOrder + 5
        };

    static bool IsContainer(ITreeNode Element) => Element is ICSharpFile or INamespaceBody or IInterfaceDeclaration or IStructDeclaration or IClassBody;
}