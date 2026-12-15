using JetBrains.DocumentModel;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.CSharp.Tree;

namespace Atesh.Resharper.MemberOrderInspection;

[RegisterConfigurableSeverity(SeverityId, null, HighlightingGroupIds.CodeStyleIssues, Description, Description, Severity.ERROR)]
[ConfigurableSeverityHighlighting(SeverityId, CSharpLanguage.Name, OverlapResolve = OverlapResolveKind.ERROR, OverloadResolvePriority = 0, ToolTipFormatString = Message)]
public partial class Highlighting(ICSharpDeclaration Declaration) : IHighlighting
{
    public string ToolTip => string.Format(Message, Declaration.DeclaredName);
    public string ErrorStripeToolTip => ToolTip;

    ICSharpDeclaration Declaration { get; } = Declaration;

    public bool IsValid() => Declaration.IsValid();

    public DocumentRange CalculateRange()
    {
        if (Declaration.NameIdentifier != null) return Declaration.NameIdentifier.GetHighlightingRange();

        return Declaration switch
        {
            IConstructorDeclaration ConstructorDeclaration => ConstructorDeclaration.TypeName.GetHighlightingRange(),
            IDestructorDeclaration DestructorDeclaration => DestructorDeclaration.TypeName.GetHighlightingRange(),
            IIndexerDeclaration IndexerDeclaration => IndexerDeclaration.ThisKeyword.GetHighlightingRange(),
            _ => DocumentRange.InvalidRange
        };
    }
}