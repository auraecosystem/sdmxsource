// -----------------------------------------------------------------------
// <copyright file="CrossReferenceReversionEngine.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class CrossReferenceReversionEngine : ICrossReferenceReversionEngine
    {
        private readonly ICategorisationCrossReferenceUpdaterEngine categorisationCrossReferenceUpdaterEngine =
            new CategorisationCrossReferenceUpdaterEngine();

        private readonly IConceptSchemeCrossReferenceUpdaterEngine conceptSchemeCrossReferenceUpdaterEngine =
            new ConceptSchemeCrossReferenceUpdaterEngine();

        private readonly IDataflowCrossReferenceUpdaterEngine dataflowCrossReferenceUpdaterEngine =
            new DataflowCrossReferenceUpdaterEngine();

        private readonly IDataStructureCrossReferenceUpdaterEngine dataStructureCrossReferenceUpdaterEngine =
            new DataStructureCrossReferenceUpdaterEngine();

        private readonly IHierarchicCodelistCrossReferenceUpdaterEngine hierarchicCodelistCrossReferenceUpdaterEngine =
            new HierarchicCodelistCrossReferenceUpdaterEngine();

        private readonly IMetadataflowCrossReferenceUpdaterEngine metadataflowCrossReferenceUpdaterEngine =
            new MetadataflowCrossReferenceUpdaterEngine();

        private readonly IMetadataStructureCrossReferenceUpdaterEngine metadataStructureCrossReferenceUpdaterEngine =
            new MetadataStructureCrossReferenceUpdaterEngine();

        private readonly IProcessCrossReferenceUpdater processCrossReferenceUpdater = new ProcessCrossReferenceUpdater();

        private readonly IProvisionCrossReferenceUpdaterEngine provisionCrossReferenceUpdaterEngine =
            new ProvisionCrossReferenceUpdaterEngine();

        private readonly IReportingTaxonomyBeanCrossReferenceUpdaterEngine
            reportingTaxonomyBeanCrossReferenceUpdaterEngine = new ReportingTaxonomyBeanCrossReferenceUpdaterEngine();

        private readonly IStructureSetCrossReferenceUpdaterEngine structureSetCrossReferenceUpdaterEngine =
            new StructureSetCrossReferenceUpdaterEngine();

        /// <summary>
        /// </summary>
        /// <param name="structures"> The structures</param>
        /// <param name="resolveAgencies"> Flag indicating resolve agencies .</param>
        /// <param name="resolutionDepth"> The resolution depth. </param>
        /// <param name="retrievalManager"> The retrieval manager </param>
        /// <returns> The references </returns>
        public IDictionary<IIdentifiableObject, ISet<IIdentifiableObject>> ResolveReferences(
            ISdmxObjects structures, 
            bool resolveAgencies, 
            int resolutionDepth, 
            IIdentifiableRetrievalManager retrievalManager)
        {
            ICrossReferenceResolverEngine crossReferenceResolver = new CrossReferenceResolverEngineCore();
            return crossReferenceResolver.ResolveReferences(
                structures, 
                resolveAgencies, 
                resolutionDepth, 
                retrievalManager);
        }

        public IMaintainableObject UdpateReferences(
            IMaintainableObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            switch (maintianable.StructureType.EnumType)
            {
                case SdmxStructureEnumType.AttachmentConstraint:
                    break;
                case SdmxStructureEnumType.Categorisation:
                    return
                        this.categorisationCrossReferenceUpdaterEngine.UpdateReferences(
                            (ICategorisationObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.ConceptScheme:
                    return
                        this.conceptSchemeCrossReferenceUpdaterEngine.UpdateReferences(
                            (IConceptSchemeObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.ContentConstraint:
                    break;
                case SdmxStructureEnumType.Dataflow:
                    return this.dataflowCrossReferenceUpdaterEngine.UpdateReferences(
                        (IDataflowObject)maintianable, 
                        updateReferences, 
                        newVersionNumber);
                case SdmxStructureEnumType.Dsd:
                    return
                        this.dataStructureCrossReferenceUpdaterEngine.UpdateReferences(
                            (IDataStructureObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return
                        this.hierarchicCodelistCrossReferenceUpdaterEngine.UpdateReferences(
                            (IHierarchicalCodelistObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.MetadataFlow:
                    return this.metadataflowCrossReferenceUpdaterEngine.UpdateReferences(
                        (IMetadataFlow)maintianable, 
                        updateReferences, 
                        newVersionNumber);
                case SdmxStructureEnumType.Msd:
                    return
                        this.metadataStructureCrossReferenceUpdaterEngine.UpdateReferences(
                            (IMetadataStructureDefinitionObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.Process:
                    return this.processCrossReferenceUpdater.UpdateReferences(
                        (IProcessObject)maintianable, 
                        updateReferences, 
                        newVersionNumber);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return
                        this.provisionCrossReferenceUpdaterEngine.UpdateReferences(
                            (IProvisionAgreementObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return
                        this.reportingTaxonomyBeanCrossReferenceUpdaterEngine.UpdateReferences(
                            (IReportingTaxonomyObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
                case SdmxStructureEnumType.StructureSet:
                    return
                        this.structureSetCrossReferenceUpdaterEngine.UpdateReferences(
                            (IStructureSetObject)maintianable, 
                            updateReferences, 
                            newVersionNumber);
            }

            return maintianable;
        }
    }
}