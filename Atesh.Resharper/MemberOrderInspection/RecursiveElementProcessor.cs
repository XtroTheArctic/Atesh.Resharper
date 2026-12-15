using System.Collections.Generic;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp.Tree;
using JetBrains.ReSharper.Psi.Tree;
using JetBrains.Util;

namespace Atesh.Resharper.MemberOrderInspection;

partial class RecursiveElementProcessor(IHighlightingConsumer Consumer) : IRecursiveElementProcessor
{
    public bool ProcessingIsFinished => false;

    IHighlightingConsumer Consumer { get; } = Consumer;

    readonly Key<Data> DataKey = new("Atesh.Resharper.MemberOrderInspection.Data");

    public bool InteriorShouldBeProcessed(ITreeNode Element) => Element is INamespaceDeclarationHolder or INamespaceBody or IClassBody or IInterfaceDeclaration or IStructDeclaration or IClassDeclaration;

    public void ProcessBeforeInterior(ITreeNode Element)
    {
        if (!IsContainer(Element)) return;

        var Data = Element.UserData.GetOrCreateDataNoLock(DataKey, static () => new());

        var ChildStack = new Stack<ITreeNode>();
        var Child = Element.FirstChild;

        do
        {
            while (Child != null)
            {
                if (Child is IMultipleEventDeclaration or IMultipleFieldDeclaration or IMultipleConstantDeclaration)
                {
                    ChildStack.Push(Child);
                    Child = Child.FirstChild;
                }

                if (Child is ICSharpDeclaration Declaration)
                {
                    var (DeclarationMemberOrder, DeclarationIsStatic) = GetMemberType(Declaration);

                    void CompareMemberOrder()
                    {
                        if (Data.CurrentMaximumMemberOrder < DeclarationMemberOrder) Data.CurrentMaximumMemberOrder = DeclarationMemberOrder;
                        else if (Data.CurrentMaximumMemberOrder > DeclarationMemberOrder) AddHighlighting(Declaration);
                    }

                    if (DeclarationMemberOrder != MemberOrder.None)
                    {
                        if (Data.CurrentMaximumMemberOrderIsStatic)
                        {
                            if (DeclarationIsStatic) CompareMemberOrder();
                            else AddHighlighting(Declaration);
                        }
                        else
                        {
                            if (DeclarationIsStatic)
                            {
                                Data.CurrentMaximumMemberOrderIsStatic = true;
                                Data.CurrentMaximumMemberOrder = DeclarationMemberOrder;
                            }
                            else CompareMemberOrder();
                        }
                    }
                }

                Child = Child.NextSibling;
            }

            Child = ChildStack.TryPop()?.NextSibling;
        } while (Child != null);
    }

    public void ProcessAfterInterior(ITreeNode Element)
    {
        if (IsContainer(Element)) Element.UserData.RemoveKey(DataKey);
    }

    void AddHighlighting(ICSharpDeclaration Declaration) => Consumer.AddHighlighting(new Highlighting(Declaration));

    class Data
    {
        public MemberOrder CurrentMaximumMemberOrder;
        public bool CurrentMaximumMemberOrderIsStatic;
    }
}