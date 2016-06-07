// -----------------------------------------------------------------------
// <copyright file="StructureXmlBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    using Xml.Schema.Linq;

    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.StructureType;

    /// <summary>
    ///     The structure xml bean builder.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It is OK. Big number of SDMX v2.0 artefacts")]
    public class StructureXmlBuilder : IBuilder<Structure, ISdmxObjects>
    {
        private readonly IBuilderFactory _builderFactory;

        /// <summary>
        /// The <c>AgencyScheme</c> XML Builder
        /// </summary>
        private readonly IBuilder<OrganisationSchemeType, IAgencyScheme> _agnencySchemeXmlBuilder;

        /// <summary>
        /// The <c>CategoryScheme</c> XML Builder
        /// </summary>
        private readonly ICategorisedBuilder<CategorySchemeType, ICategorySchemeObject> _categorySchemeXmlBuilder;

        /// <summary>
        /// The <c>Codelist</c> XML Builder
        /// </summary>
        private readonly IBuilder<CodeListType, ICodelistObject> _codelistXmlBuilder;

        /// <summary>
        /// The <c>ConceptScheme</c> XML Builder
        /// </summary>
        private readonly IBuilder<ConceptSchemeType, IConceptSchemeObject> _conceptSchemeXmlBuilder;

        /// <summary>
        /// The <c>Concept</c> XML Builder
        /// </summary>
        private readonly IBuilder<ConceptType, IConceptObject> _conceptXmlBuilder;

        /// <summary>
        /// The <c>DataConsumerScheme></c> XML Builder
        /// </summary>
        private readonly IBuilder<OrganisationSchemeType, IDataConsumerScheme> _dataConsumerXmlBuilder;

        /// <summary>
        /// The <c>Dataflow</c> XML Builder
        /// </summary>
        private readonly ICategorisedBuilder<DataflowType, IDataflowObject> _dataflowXmlBuilder;

        /// <summary>
        /// The <c>DataProviderScheme</c> XML Builder
        /// </summary>
        private readonly IBuilder<OrganisationSchemeType, IDataProviderScheme> _dataProviderBuilderXmlBuilder;

        /// <summary>
        /// The <c>DataStructure</c> XML Builder
        /// </summary>
        private readonly IBuilder<KeyFamilyType, IDataStructureObject> _dataStructureXmlBuilder;

        /// <summary>
        /// The <c>StructureHeader</c> XML Builder
        /// </summary>
        private readonly IBuilder<HeaderType, IHeader> _headerXmlsBuilder;

        /// <summary>
        /// The <c>HierarchicalCodelist</c> XML Builder
        /// </summary>
        private readonly IBuilder<HierarchicalCodelistType, IHierarchicalCodelistObject> _hierarchicalCodelistXmlBuilder;

        /// <summary>
        /// The <c>Metadataflow</c> XML Builder
        /// </summary>
        private readonly ICategorisedBuilder<MetadataflowType, IMetadataFlow> _metadataflowXmlBuilder;

        /// <summary>
        /// The <c>MetadataStructureDefinition</c> XML Builder
        /// </summary>
        private readonly IBuilder<MetadataStructureDefinitionType, IMetadataStructureDefinitionObject> _metadataStructureDefinitionXmlsBuilder;

        /// <summary>
        /// The <c>Process</c> XML Builder
        /// </summary>
        private readonly IBuilder<ProcessType, IProcessObject> _processXmlBuilder;

        /// <summary>
        /// The <c>ReportingTaxonomy</c> XML Builder
        /// </summary>
        private readonly IBuilder<ReportingTaxonomyType, IReportingTaxonomyObject> _reportingTaxonomyXmlBuilder;

        /// <summary>
        /// The <c>StructureSet</c> XML Builder
        /// </summary>
        private readonly IBuilder<StructureSetType, IStructureSetObject> _structureSetXmlBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureXmlBuilder"/> class.
        /// </summary>
        /// <param name="builderFactory">
        /// The builder factory.
        /// </param>
        public StructureXmlBuilder(IBuilderFactory builderFactory)
        {
            if (builderFactory == null)
            {
                throw new ArgumentNullException("builderFactory");
            }

            this._builderFactory = builderFactory;

            this._agnencySchemeXmlBuilder = builderFactory.GetBuilder<OrganisationSchemeType, IAgencyScheme>();
            this._categorySchemeXmlBuilder = builderFactory.GetCategorisedBuilder<CategorySchemeType, ICategorySchemeObject>();
            this._codelistXmlBuilder = builderFactory.GetBuilder<CodeListType, ICodelistObject>();
            this._conceptSchemeXmlBuilder = builderFactory.GetBuilder<ConceptSchemeType, IConceptSchemeObject>();
            this._dataConsumerXmlBuilder = builderFactory.GetBuilder<OrganisationSchemeType, IDataConsumerScheme>();
            this._dataflowXmlBuilder = builderFactory.GetCategorisedBuilder<DataflowType, IDataflowObject>();
            this._dataProviderBuilderXmlBuilder = builderFactory.GetBuilder<OrganisationSchemeType, IDataProviderScheme>();
            this._dataStructureXmlBuilder = builderFactory.GetBuilder<KeyFamilyType, IDataStructureObject>();
            this._headerXmlsBuilder = builderFactory.GetBuilder<HeaderType, IHeader>();
            this._hierarchicalCodelistXmlBuilder = builderFactory.GetBuilder<HierarchicalCodelistType, IHierarchicalCodelistObject>();
            this._metadataflowXmlBuilder = builderFactory.GetCategorisedBuilder<MetadataflowType, IMetadataFlow>();
            this._metadataStructureDefinitionXmlsBuilder = builderFactory.GetBuilder<MetadataStructureDefinitionType, IMetadataStructureDefinitionObject>();
            this._processXmlBuilder = builderFactory.GetBuilder<ProcessType, IProcessObject>();
            this._reportingTaxonomyXmlBuilder = builderFactory.GetBuilder<ReportingTaxonomyType, IReportingTaxonomyObject>();
            this._structureSetXmlBuilder = builderFactory.GetBuilder<StructureSetType, IStructureSetObject>();
            this._conceptXmlBuilder = builderFactory.GetBuilder<ConceptType, IConceptObject>();
        }

        /// <summary>
        /// Build <see cref="Structure"/> from <paramref name="buildFrom"/>.
        /// </summary>
        /// <param name="buildFrom">
        /// The source SDMX Object.
        /// </param>
        /// <returns>
        /// The <see cref="Structure"/> from <paramref name="buildFrom"/> .
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="buildFrom"/> is <see langword="null"/>.
        /// </exception>
        public virtual Structure Build(ISdmxObjects buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            var doc = new Structure();
            StructureType returnType = doc.Content;

            // HEADER
            HeaderType headerType;
            if (buildFrom.Header != null)
            {
                headerType = this._headerXmlsBuilder.Build(buildFrom.Header);
                returnType.Header = headerType;
            }
            else
            {
                headerType = new HeaderType();
                returnType.Header = headerType;

                V2Helper.SetHeader(headerType, buildFrom);
            }

            // TOP LEVEL STRUCTURES ELEMENT
            ISet<ICategorisationObject> categorisations = buildFrom.Categorisations;

            // GET CATEGORY SCHEMES
            returnType.CategorySchemes = this.Build(categorisations, buildFrom.CategorySchemes);

            // GET CODELISTS
            ISet<ICodelistObject> codelistObjects = buildFrom.Codelists;
            returnType.CodeLists = this.Build(codelistObjects);

            // CONCEPT SCHEMES
            ISet<IConceptSchemeObject> conceptSchemeObjects = buildFrom.ConceptSchemes;
            returnType.Concepts = this.Build(conceptSchemeObjects);

            // DATAFLOWS
            ISet<IDataflowObject> dataflowObjects = buildFrom.Dataflows;
            returnType.Dataflows = this.Build(dataflowObjects, categorisations);

            // HIERARCIC CODELIST
            ISet<IHierarchicalCodelistObject> hierarchicalCodelistObjects = buildFrom.HierarchicalCodelists;
            returnType.HierarchicalCodelists = this.Build(hierarchicalCodelistObjects);

            // KEY FAMILY
            ISet<IDataStructureObject> dataStructureObjects = buildFrom.DataStructures;
            returnType.KeyFamilies = this.Build(dataStructureObjects);

            // METADATA FLOW
            ISet<IMetadataFlow> metadataFlows = buildFrom.Metadataflows;
            returnType.Metadataflows = this.Build(metadataFlows, categorisations);

            // METADATA STRUCTURE
            ISet<IMetadataStructureDefinitionObject> metadataStructureDefinitionObjects = buildFrom.MetadataStructures;
            returnType.MetadataStructureDefinitions = this.Build(metadataStructureDefinitionObjects);

            // ORGAISATION SCHEME
            returnType.OrganisationSchemes = this.BuildOrganisationSchemes(buildFrom);

            // PROCESSES
            ISet<IProcessObject> processObjects = buildFrom.Processes;
            returnType.Processes = this.Build(processObjects);

            // STRUCTURE SETS
            ISet<IStructureSetObject> structureSetObjects = buildFrom.StructureSets;
            returnType.StructureSets = this.Build(structureSetObjects);

            // REPORTING TAXONOMIES
            ISet<IReportingTaxonomyObject> reportingTaxonomyObjects = buildFrom.ReportingTaxonomys;
            returnType.ReportingTaxonomies = this.Build(reportingTaxonomyObjects);

            ISet<IAttachmentConstraintObject> attachmentConstraintObjects = buildFrom.AttachmentConstraints;
            if (attachmentConstraintObjects.Count > 0)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "Attachment Constraint at SMDX v2.0 - please use SDMX v2.1");
            }

            ISet<IContentConstraintObject> contentConstraintObjects = buildFrom.ContentConstraintObjects;
            if (contentConstraintObjects.Count > 0)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "Content Constraint at SMDX v2.0 - please use SDMX v2.1");
            }

            return doc;
        }

        /// <summary>
        /// Build the XMLObject if Dataflow will return DataflowType
        /// </summary>
        /// <param name="bean">
        /// - the Bean to build the type for
        /// </param>
        /// <param name="categorisations">
        /// - optional (for v2 only if Maintainable is Dataflow, Metadataflow or Category)
        /// </param>
        /// <returns>
        /// The <see cref="XTypedElement"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="categorisations"/> is <see langword="null"/>.
        /// </exception>
        public XTypedElement Build(IMaintainableObject bean, ISet<ICategorisationObject> categorisations)
        {
            if (bean == null)
            {
                throw new ArgumentNullException("bean");
            }

            if (categorisations == null)
            {
                throw new ArgumentNullException("categorisations");
            }

            // FUNC 2.1 support IAgencyScheme, IDataConsumerScheme and IDataProviderScheme
            switch (bean.StructureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                    return this.Build((ICategorySchemeObject)bean, categorisations);
                case SdmxStructureEnumType.CodeList:
                    return this.Build((ICodelistObject)bean);
                case SdmxStructureEnumType.ConceptScheme:
                    return this.Build((IConceptSchemeObject)bean);
                case SdmxStructureEnumType.Dataflow:
                    return this.Build((IDataflowObject)bean, categorisations);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return this.Build((IHierarchicalCodelistObject)bean);
                case SdmxStructureEnumType.Dsd:
                    return this.Build((IDataStructureObject)bean);
                case SdmxStructureEnumType.MetadataFlow:
                    return this.Build((IMetadataFlow)bean, categorisations);
                case SdmxStructureEnumType.Msd:
                    return this.Build((IMetadataStructureDefinitionObject)bean);
                case SdmxStructureEnumType.Process:
                    return this.Build((IProcessObject)bean);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return this.Build((IReportingTaxonomyObject)bean);
                case SdmxStructureEnumType.StructureSet:
                    return this.Build((IStructureSetObject)bean);
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, bean.StructureType);
            }
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// The <see cref="CategorySchemeType"/>.
        /// </returns>
        public CategorySchemeType Build(ICategorySchemeObject bean, ISet<ICategorisationObject> categorisations)
        {
            return this._categorySchemeXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="CodeListType"/>.
        /// </returns>
        public CodeListType Build(ICodelistObject bean)
        {
            return this._codelistXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="ConceptSchemeType"/>.
        /// </returns>
        public ConceptSchemeType Build(IConceptSchemeObject bean)
        {
            return this._conceptSchemeXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="ConceptType"/>.
        /// </returns>
        public ConceptType Build(IConceptObject bean)
        {
            return this._conceptXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// The <see cref="DataflowType"/>.
        /// </returns>
        public DataflowType Build(IDataflowObject bean, ISet<ICategorisationObject> categorisations)
        {
            return this._dataflowXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="HierarchicalCodelistType"/>.
        /// </returns>
        public HierarchicalCodelistType Build(IHierarchicalCodelistObject bean)
        {
            return this._hierarchicalCodelistXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="KeyFamilyType"/>.
        /// </returns>
        public KeyFamilyType Build(IDataStructureObject bean)
        {
            return this._dataStructureXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// The <see cref="MetadataflowType"/>.
        /// </returns>
        public MetadataflowType Build(IMetadataFlow bean, ISet<ICategorisationObject> categorisations)
        {
            return this._metadataflowXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="MetadataStructureDefinitionType"/>.
        /// </returns>
        public MetadataStructureDefinitionType Build(IMetadataStructureDefinitionObject bean)
        {
            return this._metadataStructureDefinitionXmlsBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="ProcessType"/>.
        /// </returns>
        public ProcessType Build(IProcessObject bean)
        {
            return this._processXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="ReportingTaxonomyType"/>.
        /// </returns>
        public ReportingTaxonomyType Build(IReportingTaxonomyObject bean)
        {
            return this._reportingTaxonomyXmlBuilder.Build(bean);
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        /// <returns>
        /// The <see cref="StructureSetType"/>.
        /// </returns>
        public StructureSetType Build(IStructureSetObject bean)
        {
            return this._structureSetXmlBuilder.Build(bean);
        }

        /// <summary>
        /// Gets the categorisations.
        /// </summary>
        /// <param name="maintainable">
        /// The maintainable.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// the set of categorisations
        /// </returns>
        private static ISet<ICategorisationObject> GetCategorisations(IMaintainableObject maintainable, IEnumerable<ICategorisationObject> categorisations)
        {
            ISet<ICategorisationObject> returnSet = new HashSet<ICategorisationObject>();
            if (maintainable.IsExternalReference.IsTrue)
            {
                return returnSet;
            }

            foreach (ICategorisationObject cat in categorisations)
            {
                if (cat.IsExternalReference.IsTrue)
                {
                    continue;
                }

                if (cat.StructureReference.TargetReference.EnumType == maintainable.StructureType.EnumType)
                {
                    if (MaintainableUtil<IMaintainableObject>.Match(maintainable, cat.StructureReference))
                    {
                        returnSet.Add(cat);
                    }
                }
            }

            return returnSet;
        }

        /// <summary>
        /// Builds the specified reporting taxonomy objects.
        /// </summary>
        /// <param name="reportingTaxonomyObjects">
        /// The reporting taxonomy objects.
        /// </param>
        /// <returns>
        /// The <see cref="ReportingTaxonomiesType"/>.
        /// </returns>
        private ReportingTaxonomiesType Build(ISet<IReportingTaxonomyObject> reportingTaxonomyObjects)
        {
            if (reportingTaxonomyObjects.Count > 0)
            {
                var reportingTaxonomiesType = new ReportingTaxonomiesType();

                foreach (IReportingTaxonomyObject currentBean9 in reportingTaxonomyObjects)
                {
                    reportingTaxonomiesType.ReportingTaxonomy.Add(this.Build(currentBean9));
                }

                return reportingTaxonomiesType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified structure set objects.
        /// </summary>
        /// <param name="structureSetObjects">
        /// The structure set objects.
        /// </param>
        /// <returns>
        /// The <see cref="StructureSetsType"/>.
        /// </returns>
        private StructureSetsType Build(ISet<IStructureSetObject> structureSetObjects)
        {
            if (structureSetObjects.Count > 0)
            {
                var structureSetsType = new StructureSetsType();

                foreach (IStructureSetObject currentBean8 in structureSetObjects)
                {
                    structureSetsType.StructureSet.Add(this.Build(currentBean8));
                }

                return structureSetsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified process objects.
        /// </summary>
        /// <param name="processObjects">
        /// The process objects.
        /// </param>
        /// <returns>
        /// The <see cref="ProcessesType"/>.
        /// </returns>
        private ProcessesType Build(ISet<IProcessObject> processObjects)
        {
            if (processObjects.Count > 0)
            {
                var processesType = new ProcessesType();

                foreach (IProcessObject currentBean7 in processObjects)
                {
                    processesType.Process.Add(this.Build(currentBean7));
                }

                return processesType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified metadata structure definition objects.
        /// </summary>
        /// <param name="metadataStructureDefinitionObjects">
        /// The metadata structure definition objects.
        /// </param>
        /// <returns>
        /// The <see cref="MetadataStructureDefinitionsType"/>.
        /// </returns>
        private MetadataStructureDefinitionsType Build(ISet<IMetadataStructureDefinitionObject> metadataStructureDefinitionObjects)
        {
            if (metadataStructureDefinitionObjects.Count > 0)
            {
                var msdsType = new MetadataStructureDefinitionsType();

                foreach (IMetadataStructureDefinitionObject currentBean3 in metadataStructureDefinitionObjects)
                {
                    msdsType.MetadataStructureDefinition.Add(this.Build(currentBean3));
                }

                return msdsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified metadata flows.
        /// </summary>
        /// <param name="metadataFlows">
        /// The metadata flows.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// The <see cref="MetadataflowsType"/>.
        /// </returns>
        private MetadataflowsType Build(ISet<IMetadataFlow> metadataFlows, ISet<ICategorisationObject> categorisations)
        {
            if (metadataFlows.Count > 0)
            {
                var metadataflowsType = new MetadataflowsType();

                /* foreach */
                foreach (IMetadataFlow currentBean2 in metadataFlows)
                {
                    metadataflowsType.Metadataflow.Add(this.Build(currentBean2, GetCategorisations(currentBean2, categorisations)));
                }

                return metadataflowsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified data structure objects.
        /// </summary>
        /// <param name="dataStructureObjects">
        /// The data structure objects.
        /// </param>
        /// <returns>
        /// The <see cref="KeyFamiliesType"/>.
        /// </returns>
        private KeyFamiliesType Build(ISet<IDataStructureObject> dataStructureObjects)
        {
            if (dataStructureObjects.Count > 0)
            {
                var keyFamiliesType = new KeyFamiliesType();

                foreach (IDataStructureObject currentBean1 in dataStructureObjects)
                {
                    keyFamiliesType.KeyFamily.Add(this.Build(currentBean1));
                }

                return keyFamiliesType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified hierarchical codelist objects.
        /// </summary>
        /// <param name="hierarchicalCodelistObjects">
        /// The hierarchical codelist objects.
        /// </param>
        /// <returns>
        /// The <see cref="HierarchicalCodelistsType"/>.
        /// </returns>
        private HierarchicalCodelistsType Build(ISet<IHierarchicalCodelistObject> hierarchicalCodelistObjects)
        {
            if (hierarchicalCodelistObjects.Count > 0)
            {
                var hierarchicalCodelistsType = new HierarchicalCodelistsType();

                foreach (IHierarchicalCodelistObject currentBean0 in hierarchicalCodelistObjects)
                {
                    hierarchicalCodelistsType.HierarchicalCodelist.Add(this.Build(currentBean0));
                }

                return hierarchicalCodelistsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified dataflow objects.
        /// </summary>
        /// <param name="dataflowObjects">
        /// The dataflow objects.
        /// </param>
        /// <param name="categorisations">
        /// The categorisations.
        /// </param>
        /// <returns>
        /// The <see cref="DataflowsType"/>.
        /// </returns>
        private DataflowsType Build(ISet<IDataflowObject> dataflowObjects, ISet<ICategorisationObject> categorisations)
        {
            if (dataflowObjects.Count > 0)
            {
                var dataflowsType = new DataflowsType();

                /* foreach */
                foreach (IDataflowObject currentBean in dataflowObjects)
                {
                    dataflowsType.Dataflow.Add(this.Build(currentBean, GetCategorisations(currentBean, categorisations)));
                }

                return dataflowsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified concept scheme objects.
        /// </summary>
        /// <param name="conceptSchemeObjects">
        /// The concept scheme objects.
        /// </param>
        /// <returns>
        /// The <see cref="ConceptsType"/>.
        /// </returns>
        private ConceptsType Build(ISet<IConceptSchemeObject> conceptSchemeObjects)
        {
            if (conceptSchemeObjects.Count > 0)
            {
                var conceptsType = new ConceptsType();

                foreach (IConceptSchemeObject conceptSchemeBean in conceptSchemeObjects)
                {
                    conceptsType.ConceptScheme.Add(this.Build(conceptSchemeBean));
                }

                return conceptsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified codelist objects.
        /// </summary>
        /// <param name="codelistObjects">
        /// The codelist objects.
        /// </param>
        /// <returns>
        /// The <see cref="CodeListsType"/>
        /// </returns>
        private CodeListsType Build(ISet<ICodelistObject> codelistObjects)
        {
            if (codelistObjects.Count > 0)
            {
                var codeListsType = new CodeListsType();

                foreach (ICodelistObject codelistBean in codelistObjects)
                {
                    codeListsType.CodeList.Add(this.Build(codelistBean));
                }

                return codeListsType;
            }

            return null;
        }

        /// <summary>
        /// Builds the specified build from.
        /// </summary>
        /// <param name="categorisations">The categorisations.</param>
        /// <param name="categorySchemeObjects">The category scheme objects.</param>
        /// <returns>
        /// The <see cref="CategorySchemesType" />.
        /// </returns>
        private CategorySchemesType Build(ISet<ICategorisationObject> categorisations, ISet<ICategorySchemeObject> categorySchemeObjects)
        {
            if (categorySchemeObjects.Count > 0)
            {
                var catSchemesType = new CategorySchemesType();

                foreach (ICategorySchemeObject cateogrySchemeBean in categorySchemeObjects)
                {
                    ISet<ICategorisationObject> matchingCategorisations = new HashSet<ICategorisationObject>();

                    foreach (ICategorisationObject cat in categorisations)
                    {
                        if (cat.IsExternalReference.IsTrue)
                        {
                            continue;
                        }

                        if (MaintainableUtil<ICategorySchemeObject>.Match(cateogrySchemeBean, cat.CategoryReference))
                        {
                            matchingCategorisations.Add(cat);
                        }
                    }

                    catSchemesType.CategoryScheme.Add(this.Build(cateogrySchemeBean, categorisations));
                }

                return catSchemesType;
            }

            return null;
        }

        /// <summary>
        /// Builds the organisation schemes.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <exception cref="SdmxNotImplementedException">
        /// Organisation unit not supported for SDMX v2.0
        /// </exception>
        /// <returns>
        /// The <see cref="OrganisationSchemesType"/>.
        /// </returns>
        private OrganisationSchemesType BuildOrganisationSchemes(ISdmxObjects buildFrom)
        {
            ISet<IOrganisationUnitSchemeObject> organisationUnitSchemeObjects = buildFrom.OrganisationUnitSchemes;
            if (organisationUnitSchemeObjects.Count > 0)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme).StructureType);
            }

            OrganisationSchemesType orgSchemesType = null;

            // AGENCY SCHEMES
            ISet<IAgencyScheme> agenciesSchemes = buildFrom.AgenciesSchemes;
            if (agenciesSchemes.Count > 0)
            {
                orgSchemesType = new OrganisationSchemesType();

                foreach (IAgencyScheme currentBean4 in agenciesSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._agnencySchemeXmlBuilder.Build(currentBean4));
                }
            }

            // DATA CONSUMER SCHEMES
            ISet<IDataConsumerScheme> dataConsumerSchemes = buildFrom.DataConsumerSchemes;
            if (dataConsumerSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                }

                foreach (IDataConsumerScheme currentBean5 in dataConsumerSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._dataConsumerXmlBuilder.Build(currentBean5));
                }
            }

            // DATA PROVIDER SCHEMES
            ISet<IDataProviderScheme> dataProviderSchemes = buildFrom.DataProviderSchemes;
            if (dataProviderSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                }

                foreach (IDataProviderScheme currentBean6 in dataProviderSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._dataProviderBuilderXmlBuilder.Build(currentBean6));
                }
            }

            return orgSchemesType;
        }
    }
}