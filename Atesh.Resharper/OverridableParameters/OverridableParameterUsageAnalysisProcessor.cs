using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Parts;
using JetBrains.ProjectModel;
using JetBrains.ReSharper.Daemon.UsageChecking;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CSharp;
using JetBrains.ReSharper.Psi.Modules;
using JetBrains.ReSharper.Psi.Resolve;
using JetBrains.ReSharper.Psi.Tree;

namespace Atesh.Resharper.OverridableParameters;

[ZoneMarker(typeof(DaemonZone))]
[Language(typeof(CSharpLanguage), Instantiation.DemandAnyThreadSafe)]
public class OverridableParameterUsageAnalysisProcessor : ICustomUsageAnalysisProcessor
{
    public void ProcessElement(ITreeNode TreeNode, IParameters Parameters) { }

    public void ProcessMemberUsage(ITypeMember Member, IReference Reference, IParameters Parameters) { }

    public void ProcessDeclaration(IDeclaration Declaration, IDeclaredElement Element, IParameters Parameters)
    {
        if (Element is not IParameter { ContainingParametersOwner: IMethod { IsStatic: false, IsSealed: false } Method } Parameter || !(Method.IsVirtual || Method.IsAbstract || Method.IsOverride) || Method.ContainingType is not ITypeMember { IsSealed: false } || !DeclarationAccessibility.IsExternallyAccessible(Method) || Parameter.Module is not IProjectPsiModule ProjectModule) return;

        if (ProjectModule.Project.GetSolution().GetSettingsStore().GetValue((AteshSettings Settings) => Settings.TreatOverridableMethodParametersAsImplicitlyUsed)) Parameters.UsageData.SetElementState(Parameter, UsageState.PARAMETER_USED_IMPLICITLY);
    }
}