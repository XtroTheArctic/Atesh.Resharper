using System;
using System.Collections.Generic;
using JetBrains.Application.BuildScript.Application.Zones;
using JetBrains.Application.Parts;
using JetBrains.ReSharper.Feature.Services.Daemon;
using JetBrains.ReSharper.Psi;
using JetBrains.ReSharper.Psi.CodeAnnotations;
using JetBrains.ReSharper.Psi.Impl.Reflection2.ExternalAnnotations;
using JetBrains.ReSharper.Psi.Impl.Special;

namespace Atesh.Resharper.PublicApi;

[ZoneMarker(typeof(DaemonZone))]
[PsiComponent(Instantiation.DemandAnyThreadSafe)]
public partial class PublicApiAnnotationProvider(ExternalAnnotationsModuleFactory AnnotationsModuleFactory) : ISyntheticElementCodeAnnotationProvider
{
    ExternalAnnotationsModuleFactory AnnotationsModuleFactory { get; } = AnnotationsModuleFactory;

    public IList<IAttributeInstance> GetAttributeInstances(IClrDeclaredElement Element)
    {
        if (!IsExternallyAccessibleLibraryDeclaration(Element) || Element is IAttributesOwner AttributesOwner && AttributesOwner.HasAttributeInstance(UsedImplicitlyAttributeName, AttributesSource.Self)) return Array.Empty<IAttributeInstance>();

        return [new SpecialAttributeInstance(UsedImplicitlyAttributeName, AnnotationsModuleFactory.GetPsiModule(Element.Module.TargetFrameworkId) ?? Element.Module)];
    }
}