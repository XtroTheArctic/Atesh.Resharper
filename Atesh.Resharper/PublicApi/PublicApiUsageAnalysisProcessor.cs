using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Parts;
using JetBrains.ReSharper.Daemon.UsageChecking;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.Resolve;
using JetBrains.ReSharper.Psi.Tree;

namespace Atesh.Resharper.PublicApi;

[ZoneMarker(typeof(DaemonZone))]
[Language(typeof(CSharpLanguage), Instantiation.DemandAnyThreadSafe)]
public class PublicApiUsageAnalysisProcessor : ICustomUsageAnalysisProcessor
{
    public void ProcessElement(ITreeNode TreeNode, IParameters Parameters) { }

    public void ProcessMemberUsage(ITypeMember Member, IReference Reference, IParameters Parameters) { }

    public void ProcessDeclaration(IDeclaration Declaration, IDeclaredElement Element, IParameters Parameters)
    {
        // ReSharper's implicit-use processing does not set the complete implicit-use state for virtual events.
        if (Element is IEvent { IsVirtual: true, IsAbstract: false } && PublicApiAnnotationProvider.IsExternallyAccessibleLibraryDeclaration(Element)) Parameters.UsageData.SetElementState(Element, UsageState.IMPLICITLY_USED_TYPE_MEMBER);
    }
}