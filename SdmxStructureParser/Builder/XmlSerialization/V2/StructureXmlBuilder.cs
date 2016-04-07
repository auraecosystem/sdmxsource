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
    using Org.Sdmxsource.Sdmx.Util.Objects;

    using Xml.Schema.Linq;

    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.StructureType;

    /// <summary>
    ///     The structure xml bean builder.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It is OK. Big number of SDMX v2.0 artefacts")]
    public class StructureXmlBuilder : IBuilder<Structure, ISdmxObjects>
    {
        /// <summary>
        ///     The category scheme xml bean builder.
        /// </summary>
        private readonly CategorySchemeXmlBuilder _categorySchemeXmlBuilder = new CategorySchemeXmlBuilder();

        /// <summary>
        ///     The codelist xml bean builder.
        /// </summary>
        private readonly CodelistXmlBuilder _codelistXmlBuilder = new CodelistXmlBuilder();

        /// <summary>
        ///     The concept scheme xml bean builder.
        /// </summary>
        private readonly ConceptSchemeXmlBuilder _conceptSchemeXmlBuilder = new ConceptSchemeXmlBuilder();

        /// <summary>
        ///     The concept xml bean builder.
        /// </summary>
        private readonly ConceptXmlBuilder _conceptXmlBuilder = new ConceptXmlBuilder();

        /// <summary>
        ///     The dataflow xml bean builder.
        /// </summary>
        private readonly DataflowXmlBuilder _dataflowXmlBuilder = new DataflowXmlBuilder();

        /// <summary>
        ///     The data structure xml bean builder.
        /// </summary>
        private readonly DataStructureXmlBuilder _dataStructureXmlBuilder = new DataStructureXmlBuilder();

        /// <summary>
        ///     The hierarchical codelist xml bean builder.
        /// </summary>
        private readonly HierarchicalCodelistXmlBuilder _hierarchicalCodelistXmlBuilder = new HierarchicalCodelistXmlBuilder();

        /// <summary>
        ///     The metadataflow xml bean builder.
        /// </summary>
        private readonly MetadataflowXmlBuilder _metadataflowXmlBuilder = new MetadataflowXmlBuilder();

        /// <summary>
        ///     The metadata structure definition xml beans builder.
        /// </summary>
        private readonly MetadataStructureDefinitionXmlsBuilder _metadataStructureDefinitionXmlsBuilder = new MetadataStructureDefinitionXmlsBuilder();

        /// <summary>
        ///     The organisation scheme xml bean builder.
        /// </summary>
        private readonly OrganisationSchemeXmlBuilder _organisationSchemeXmlBuilder = new OrganisationSchemeXmlBuilder();

        /// <summary>
        ///     The process xml bean builder.
        /// </summary>
        private readonly ProcessXmlBuilder _processXmlBuilder = new ProcessXmlBuilder();

        /// <summary>
        ///     The reporting taxonomy xml bean builder.
        /// </summary>
        private readonly ReportingTaxonomyXmlBuilder _reportingTaxonomyXmlBuilder = new ReportingTaxonomyXmlBuilder();

        /// <summary>
        ///     The structure header xml bean builder.
        /// </summary>
        private readonly StructureHeaderXmlBuilder _structureHeaderXmlBuilder = new StructureHeaderXmlBuilder();

        /// <summary>
        ///     The structure set xml bean builder.
        /// </summary>
        private readonly StructureSetXmlBuilder _structureSetXmlBuilder = new StructureSetXmlBuilder();

        /// <summary>
        ///     Build <see cref="Structure" /> from <paramref name="buildFrom" />.
        /// </summary>
        /// <param name="buildFrom">
        ///     The source SDMX Object.
        /// </param>
        /// <returns>
        ///     The <see cref="Structure" /> from <paramref name="buildFrom" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="buildFrom"/> is <see langword="null" />.</exception>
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
                headerType = this._structureHeaderXmlBuilder.Build(buildFrom.Header);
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
            this.Build(buildFrom, returnType, categorisations);

            // GET CODELISTS
            ISet<ICodelistObject> codelistObjects = buildFrom.Codelists;
            this.Build(codelistObjects, returnType);

            // CONCEPT SCHEMES
            ISet<IConceptSchemeObject> conceptSchemeObjects = buildFrom.ConceptSchemes;
            this.Build(conceptSchemeObjects, returnType);

            // DATAFLOWS
            ISet<IDataflowObject> dataflowObjects = buildFrom.Dataflows;
            this.Build(dataflowObjects, returnType, categorisations);

            // HIERARCIC CODELIST
            ISet<IHierarchicalCodelistObject> hierarchicalCodelistObjects = buildFrom.HierarchicalCodelists;
            this.Build(hierarchicalCodelistObjects, returnType);

            // KEY FAMILY
            ISet<IDataStructureObject> dataStructureObjects = buildFrom.DataStructures;
            this.Build(dataStructureObjects, returnType);

            // METADATA FLOW
            ISet<IMetadataFlow> metadataFlows = buildFrom.Metadataflows;
            this.Build(metadataFlows, returnType, categorisations);

            // METADATA STRUCTURE
            ISet<IMetadataStructureDefinitionObject> metadataStructureDefinitionObjects = buildFrom.MetadataStructures;
            this.Build(metadataStructureDefinitionObjects, returnType);

            // ORGAISATION SCHEME
            this.BuildOrganisationSchemes(buildFrom, returnType);

            // PROCESSES
            ISet<IProcessObject> processObjects = buildFrom.Processes;
            this.Build(processObjects, returnType);

            // STRUCTURE SETS
            ISet<IStructureSetObject> structureSetObjects = buildFrom.StructureSets;
            this.Build(structureSetObjects, returnType);

            // REPORTING TAXONOMIES
            ISet<IReportingTaxonomyObject> reportingTaxonomyObjects = buildFrom.ReportingTaxonomys;
            this.Build(reportingTaxonomyObjects, returnType);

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
        ///     Build the XMLObject if Dataflow will return DataflowType
        /// </summary>
        /// <param name="bean">
        ///     - the Bean to build the type for
        /// </param>
        /// <param name="categorisations">
        ///     - optional (for v2 only if Maintainable is Dataflow, Metadataflow or Category)
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="categorisations"/> is <see langword="null" />.</exception>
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
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        /// <returns>
        ///     The <see cref="CategorySchemeType" />.
        /// </returns>
        public CategorySchemeType Build(ICategorySchemeObject bean, ISet<ICategorisationObject> categorisations)
        {
            return this._categorySchemeXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="CodeListType" />.
        /// </returns>
        public CodeListType Build(ICodelistObject bean)
        {
            return this._codelistXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="ConceptSchemeType" />.
        /// </returns>
        public ConceptSchemeType Build(IConceptSchemeObject bean)
        {
            return this._conceptSchemeXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="ConceptType" />.
        /// </returns>
        public ConceptType Build(IConceptObject bean)
        {
            return this._conceptXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        /// <returns>
        ///     The <see cref="DataflowType" />.
        /// </returns>
        public DataflowType Build(IDataflowObject bean, ISet<ICategorisationObject> categorisations)
        {
            return this._dataflowXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="HierarchicalCodelistType" />.
        /// </returns>
        public HierarchicalCodelistType Build(IHierarchicalCodelistObject bean)
        {
            return this._hierarchicalCodelistXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="KeyFamilyType" />.
        /// </returns>
        public KeyFamilyType Build(IDataStructureObject bean)
        {
            return this._dataStructureXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        /// <returns>
        ///     The <see cref="MetadataflowType" />.
        /// </returns>
        public MetadataflowType Build(IMetadataFlow bean, ISet<ICategorisationObject> categorisations)
        {
            return this._metadataflowXmlBuilder.Build(bean, categorisations);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="MetadataStructureDefinitionType" />.
        /// </returns>
        public MetadataStructureDefinitionType Build(IMetadataStructureDefinitionObject bean)
        {
            return this._metadataStructureDefinitionXmlsBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="ProcessType" />.
        /// </returns>
        public ProcessType Build(IProcessObject bean)
        {
            return this._processXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="ReportingTaxonomyType" />.
        /// </returns>
        public ReportingTaxonomyType Build(IReportingTaxonomyObject bean)
        {
            return this._reportingTaxonomyXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="bean">
        ///     The bean.
        /// </param>
        /// <returns>
        ///     The <see cref="StructureSetType" />.
        /// </returns>
        public StructureSetType Build(IStructureSetObject bean)
        {
            return this._structureSetXmlBuilder.Build(bean);
        }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        /// <param name="maintainable">
        ///     The maintainable.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        /// <returns>
        ///     the set of categorisations
        /// </returns>
        private static ISet<ICategorisationObject> GetCategorisations(IMaintainableObject maintainable, IEnumerable<ICategorisationObject> categorisations)
        {
            ISet<ICategorisationObject> returnSet = new HashSet<ICategorisationObject>();
            if (maintainable.IsExternalReference.IsTrue)
            {
                return returnSet;
            }

            /* foreach */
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
        /// <param name="reportingTaxonomyObjects">The reporting taxonomy objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IReportingTaxonomyObject> reportingTaxonomyObjects, StructureType returnType)
        {
            if (reportingTaxonomyObjects.Count > 0)
            {
                var reportingTaxonomiesType = new ReportingTaxonomiesType();
                returnType.ReportingTaxonomies = reportingTaxonomiesType;

                /* foreach */
                foreach (IReportingTaxonomyObject currentBean9 in reportingTaxonomyObjects)
                {
                    reportingTaxonomiesType.ReportingTaxonomy.Add(this.Build(currentBean9));
                }
            }
        }

        /// <summary>
        /// Builds the specified structure set objects.
        /// </summary>
        /// <param name="structureSetObjects">The structure set objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IStructureSetObject> structureSetObjects, StructureType returnType)
        {
            if (structureSetObjects.Count > 0)
            {
                var structureSetsType = new StructureSetsType();
                returnType.StructureSets = structureSetsType;

                /* foreach */
                foreach (IStructureSetObject currentBean8 in structureSetObjects)
                {
                    structureSetsType.StructureSet.Add(this.Build(currentBean8));
                }
            }
        }

        /// <summary>
        /// Builds the specified process objects.
        /// </summary>
        /// <param name="processObjects">The process objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IProcessObject> processObjects, StructureType returnType)
        {
            if (processObjects.Count > 0)
            {
                var processesType = new ProcessesType();
                returnType.Processes = processesType;

                /* foreach */
                foreach (IProcessObject currentBean7 in processObjects)
                {
                    processesType.Process.Add(this.Build(currentBean7));
                }
            }
        }

        /// <summary>
        /// Builds the specified metadata structure definition objects.
        /// </summary>
        /// <param name="metadataStructureDefinitionObjects">The metadata structure definition objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IMetadataStructureDefinitionObject> metadataStructureDefinitionObjects, StructureType returnType)
        {
            if (metadataStructureDefinitionObjects.Count > 0)
            {
                var msdsType = new MetadataStructureDefinitionsType();
                returnType.MetadataStructureDefinitions = msdsType;

                /* foreach */
                foreach (IMetadataStructureDefinitionObject currentBean3 in metadataStructureDefinitionObjects)
                {
                    msdsType.MetadataStructureDefinition.Add(this.Build(currentBean3));
                }
            }
        }

        /// <summary>
        /// Builds the specified metadata flows.
        /// </summary>
        /// <param name="metadataFlows">The metadata flows.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void Build(ISet<IMetadataFlow> metadataFlows, StructureType returnType, ISet<ICategorisationObject> categorisations)
        {
            if (metadataFlows.Count > 0)
            {
                var metadataflowsType = new MetadataflowsType();
                returnType.Metadataflows = metadataflowsType;

                /* foreach */
                foreach (IMetadataFlow currentBean2 in metadataFlows)
                {
                    metadataflowsType.Metadataflow.Add(this.Build(currentBean2, GetCategorisations(currentBean2, categorisations)));
                }
            }
        }

        /// <summary>
        /// Builds the specified data structure objects.
        /// </summary>
        /// <param name="dataStructureObjects">The data structure objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IDataStructureObject> dataStructureObjects, StructureType returnType)
        {
            if (dataStructureObjects.Count > 0)
            {
                var keyFamiliesType = new KeyFamiliesType();
                returnType.KeyFamilies = keyFamiliesType;

                /* foreach */
                foreach (IDataStructureObject currentBean1 in dataStructureObjects)
                {
                    keyFamiliesType.KeyFamily.Add(this.Build(currentBean1));
                }
            }
        }

        /// <summary>
        /// Builds the specified hierarchical codelist objects.
        /// </summary>
        /// <param name="hierarchicalCodelistObjects">The hierarchical codelist objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IHierarchicalCodelistObject> hierarchicalCodelistObjects, StructureType returnType)
        {
            if (hierarchicalCodelistObjects.Count > 0)
            {
                var hierarchicalCodelistsType = new HierarchicalCodelistsType();
                returnType.HierarchicalCodelists = hierarchicalCodelistsType;

                /* foreach */
                foreach (IHierarchicalCodelistObject currentBean0 in hierarchicalCodelistObjects)
                {
                    hierarchicalCodelistsType.HierarchicalCodelist.Add(this.Build(currentBean0));
                }
            }
        }

        /// <summary>
        /// Builds the specified dataflow objects.
        /// </summary>
        /// <param name="dataflowObjects">The dataflow objects.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void Build(ISet<IDataflowObject> dataflowObjects, StructureType returnType, ISet<ICategorisationObject> categorisations)
        {
            if (dataflowObjects.Count > 0)
            {
                var dataflowsType = new DataflowsType();
                returnType.Dataflows = dataflowsType;

                /* foreach */
                foreach (IDataflowObject currentBean in dataflowObjects)
                {
                    dataflowsType.Dataflow.Add(this.Build(currentBean, GetCategorisations(currentBean, categorisations)));
                }
            }
        }

        /// <summary>
        /// Builds the specified concept scheme objects.
        /// </summary>
        /// <param name="conceptSchemeObjects">The concept scheme objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<IConceptSchemeObject> conceptSchemeObjects, StructureType returnType)
        {
            if (conceptSchemeObjects.Count > 0)
            {
                var conceptsType = new ConceptsType();
                returnType.Concepts = conceptsType;

                /* foreach */
                foreach (IConceptSchemeObject conceptSchemeBean in conceptSchemeObjects)
                {
                    conceptsType.ConceptScheme.Add(this.Build(conceptSchemeBean));
                }
            }
        }

        /// <summary>
        /// Builds the specified codelist objects.
        /// </summary>
        /// <param name="codelistObjects">The codelist objects.</param>
        /// <param name="returnType">Type of the return.</param>
        private void Build(ISet<ICodelistObject> codelistObjects, StructureType returnType)
        {
            if (codelistObjects.Count > 0)
            {
                var codeListsType = new CodeListsType();
                returnType.CodeLists = codeListsType;

                /* foreach */
                foreach (ICodelistObject codelistBean in codelistObjects)
                {
                    codeListsType.CodeList.Add(this.Build(codelistBean));
                }
            }
        }

        /// <summary>
        /// Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void Build(ISdmxObjects buildFrom, StructureType returnType, ISet<ICategorisationObject> categorisations)
        {
            ISet<ICategorySchemeObject> categorySchemeObjects = buildFrom.CategorySchemes;
            if (categorySchemeObjects.Count > 0)
            {
                var catSchemesType = new CategorySchemesType();
                returnType.CategorySchemes = catSchemesType;

                /* foreach */
                foreach (ICategorySchemeObject cateogrySchemeBean in categorySchemeObjects)
                {
                    ISet<ICategorisationObject> matchingCategorisations = new HashSet<ICategorisationObject>();

                    /* foreach */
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
            }
        }

        /// <summary>
        /// Builds the organisation schemes.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <exception cref="SdmxNotImplementedException">Organisation unit not supported for SDMX v2.0</exception>
        private void BuildOrganisationSchemes(ISdmxObjects buildFrom, StructureType returnType)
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
                returnType.OrganisationSchemes = orgSchemesType;

                /* foreach */
                foreach (IAgencyScheme currentBean4 in agenciesSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean4));
                }
            }

            // DATA CONSUMER SCHEMES
            ISet<IDataConsumerScheme> dataConsumerSchemes = buildFrom.DataConsumerSchemes;
            if (dataConsumerSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                    returnType.OrganisationSchemes = orgSchemesType;
                }

                /* foreach */
                foreach (IDataConsumerScheme currentBean5 in dataConsumerSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean5));
                }
            }

            // DATA PROVIDER SCHEMES
            ISet<IDataProviderScheme> dataProviderSchemes = buildFrom.DataProviderSchemes;
            if (dataProviderSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                    returnType.OrganisationSchemes = orgSchemesType;
                }

                /* foreach */
                foreach (IDataProviderScheme currentBean6 in dataProviderSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean6));
                }
            }
        }
    }
}