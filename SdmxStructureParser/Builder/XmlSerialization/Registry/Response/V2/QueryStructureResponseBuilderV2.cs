// -----------------------------------------------------------------------
// <copyright file="QueryStructureResponseBuilderV2.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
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
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util;

    using TextType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType;

    /// <summary>
    ///     The query structure response builder v 2.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It is OK. We need to handle a big number of SDMX v2.0 artefacts.")]
    public class QueryStructureResponseBuilderV2 : AbstractResponseBuilder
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
        ///     The dataflow xml bean builder.
        /// </summary>
        private readonly DataflowXmlBuilder _dataflowXmlBuilder = new DataflowXmlBuilder();

        /// <summary>
        ///     The data structure xml bean builder.
        /// </summary>
        private readonly DataStructureXmlBuilder _dataStructureXmlBuilder = new DataStructureXmlBuilder();

        /// <summary>
        ///     The header xml beans builder.
        /// </summary>
        private readonly StructureHeaderXmlBuilder _headerXmlsBuilder = new StructureHeaderXmlBuilder();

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
        ///     The structure set xml bean builder.
        /// </summary>
        private readonly StructureSetXmlBuilder _structureSetXmlBuilder = new StructureSetXmlBuilder();

        /// <summary>
        ///     The build error response.
        /// </summary>
        /// <param name="exception">
        ///     The exception.
        /// </param>
        /// <returns>
        ///     The <see cref="RegistryInterface" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="exception"/> is <see langword="null" />.</exception>
        public RegistryInterface BuildErrorResponse(Exception exception)
        {
            if (exception == null)
            {
                throw new ArgumentNullException("exception");
            }

            var responseType = new RegistryInterface();
            RegistryInterfaceType regInterface = responseType.Content;
            var returnType = new QueryStructureResponseType();
            regInterface.QueryStructureResponse = returnType;
            V2Helper.SetHeader(regInterface);

            var statusMessage = new StatusMessageType();
            returnType.StatusMessage = statusMessage;

            statusMessage.status = StatusTypeConstants.Failure;

            var tt = new TextType();
            statusMessage.MessageText.Add(tt);

            var uncheckedException = exception as SdmxException;
            tt.TypedValue = uncheckedException != null ? uncheckedException.FullMessage : exception.Message;

            return responseType;
        }

        /// <summary>
        ///     The build success response.
        /// </summary>
        /// <param name="beans">
        ///     The beans.
        /// </param>
        /// <returns>
        ///     The <see cref="RegistryInterface" />.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">Unsupported artefact.</exception>
        public RegistryInterface BuildSuccessResponse(ISdmxObjects beans)
        {
            return this.BuildSuccessResponse(beans, null);
        }

        /// <summary>
        ///     Build success response.
        /// </summary>
        /// <param name="buildFrom">
        ///     The source sdmx objects.
        /// </param>
        /// <param name="warningMessage">
        ///     The warning message.
        /// </param>
        /// <returns>
        ///     The <see cref="RegistryInterface" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="buildFrom"/> is <see langword="null" />.</exception>
        /// <exception cref="SdmxNotImplementedException">Unsupported artefact.</exception>
        public RegistryInterface BuildSuccessResponse(ISdmxObjects buildFrom, string warningMessage)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            // PLEASE NOTE. The code here is slightly different than in Java.
            // That is because of the differences between Java XmlBeans and .NET Linq2Xsd generated classes.
            // Please consult GIT log before making any changes.
            var responseType = new RegistryInterface();

            RegistryInterfaceType regInterface = responseType.Content;
            HeaderType headerType;

            if (buildFrom.Header != null)
            {
                headerType = this._headerXmlsBuilder.Build(buildFrom.Header);
                regInterface.Header = headerType;
            }
            else
            {
                headerType = new HeaderType();
                regInterface.Header = headerType;
                V2Helper.SetHeader(headerType, buildFrom);
            }

            var returnType = new QueryStructureResponseType();
            regInterface.QueryStructureResponse = returnType;

            var statusMessage = new StatusMessageType();
            returnType.StatusMessage = statusMessage;

            if (!string.IsNullOrWhiteSpace(warningMessage) || !ObjectUtil.ValidCollection(buildFrom.GetAllMaintainables()))
            {
                statusMessage.status = StatusTypeConstants.Warning;
                var tt = new TextType();
                statusMessage.MessageText.Add(tt);
                tt.TypedValue = !string.IsNullOrWhiteSpace(warningMessage) ? warningMessage : "No Structures Match The Query Parameters";
            }
            else
            {
                statusMessage.status = StatusTypeConstants.Success;
            }

            ISet<ICategorisationObject> categorisations = buildFrom.Categorisations;

            // GET CATEGORY SCHEMES
            this.BuildCategoryScheme(buildFrom, returnType, categorisations);

            // GET CODELISTS
            this.BuildCodelists(buildFrom, returnType);

            // CONCEPT SCHEMES
            this.BuildConceptSchemes(buildFrom, returnType);

            // DATAFLOWS
            this.BuildDataflows(buildFrom, returnType, categorisations);

            // HIERARCIC CODELIST
            this.BuildHierarchicalCodelist(buildFrom, returnType);

            // KEY FAMILY
            this.BuildDsd(buildFrom, returnType);

            // METADATA FLOW
            this.BuildMetadataflows(buildFrom, returnType, categorisations);

            // METADATA STRUCTURE
            this.BuildMetadataStructures(buildFrom, returnType);

            this.BuildOrganisationSchemes(buildFrom, returnType);

            // PROCESSES
            this.BuildProcesses(buildFrom, returnType);

            // STRUCTURE SETS
            this.BuildStructureSets(buildFrom, returnType);

            // REPORTING TAXONOMIES
            this.BuildReportingTaxonomies(buildFrom, returnType);

            if (buildFrom.AttachmentConstraints.Count > 0)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "Attachment Constraint at SMDX v2.0 - please use SDMX v2.1");
            }

            if (buildFrom.ContentConstraintObjects.Count > 0)
            {
                throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "Content Constraint at SMDX v2.0 - please use SDMX v2.1");
            }

            return responseType;
        }

        /// <summary>
        ///     Gets the categorisations for <paramref name="maintainable" />
        /// </summary>
        /// <param name="maintainable">
        ///     The maintainable.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        /// <returns>
        ///     The set of <see cref="ICategorisationObject" /> for <paramref name="maintainable" />
        /// </returns>
        private static ISet<ICategorisationObject> GetCategorisations(IMaintainableObject maintainable, IEnumerable<ICategorisationObject> categorisations)
        {
            ISet<ICategorisationObject> returnSet = new HashSet<ICategorisationObject>();

            foreach (ICategorisationObject cat in categorisations)
            {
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
        /// Builds the category scheme.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void BuildCategoryScheme(ISdmxObjects buildFrom, QueryStructureResponseType returnType, ISet<ICategorisationObject> categorisations)
        {
            if (buildFrom.CategorySchemes.Count > 0)
            {
                var catSchemesType = new CategorySchemesType();
                returnType.CategorySchemes = catSchemesType;

                foreach (ICategorySchemeObject cateogrySchemeBean in buildFrom.CategorySchemes)
                {
                    ISet<ICategorisationObject> matchingCategorisations = new HashSet<ICategorisationObject>();

                    foreach (ICategorisationObject cat in categorisations)
                    {
                        if (MaintainableUtil<ICategorySchemeObject>.Match(cateogrySchemeBean, cat.CategoryReference))
                        {
                            matchingCategorisations.Add(cat);
                        }
                    }

                    catSchemesType.CategoryScheme.Add(this._categorySchemeXmlBuilder.Build(cateogrySchemeBean, categorisations));
                }
            }
        }

        /// <summary>
        /// Builds the codelists.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildCodelists(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.Codelists.Count > 0)
            {
                CodeListsType codeListsType = new CodeListsType();
                returnType.CodeLists = codeListsType;

                // CodeListsType codeListsType = returnType.CodeLists;
                foreach (ICodelistObject codelistBean in buildFrom.Codelists)
                {
                    codeListsType.CodeList.Add(this._codelistXmlBuilder.Build(codelistBean));
                }
            }
        }

        /// <summary>
        /// Builds the concept schemes.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildConceptSchemes(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.ConceptSchemes.Count > 0)
            {
                ConceptsType conceptsType = new ConceptsType();
                returnType.Concepts = conceptsType;

                foreach (IConceptSchemeObject conceptSchemeBean in buildFrom.ConceptSchemes)
                {
                    conceptsType.ConceptScheme.Add(this._conceptSchemeXmlBuilder.Build(conceptSchemeBean));
                }
            }
        }

        /// <summary>
        /// Builds the dataflows.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void BuildDataflows(ISdmxObjects buildFrom, QueryStructureResponseType returnType, ISet<ICategorisationObject> categorisations)
        {
            if (buildFrom.Dataflows.Count > 0)
            {
                var dataflowsType = new DataflowsType();
                returnType.Dataflows = dataflowsType;

                foreach (IDataflowObject currentBean in buildFrom.Dataflows)
                {
                    dataflowsType.Dataflow.Add(this._dataflowXmlBuilder.Build(currentBean, GetCategorisations(currentBean, categorisations)));
                }
            }
        }

        /// <summary>
        /// Builds the DSD.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildDsd(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.DataStructures.Count > 0)
            {
                var keyFamiliesType = new KeyFamiliesType();
                returnType.KeyFamilies = keyFamiliesType;

                foreach (IDataStructureObject currentBean1 in buildFrom.DataStructures)
                {
                    keyFamiliesType.KeyFamily.Add(this._dataStructureXmlBuilder.Build(currentBean1));
                }
            }
        }

        /// <summary>
        /// Builds the hierarchical codelist.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildHierarchicalCodelist(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.HierarchicalCodelists.Count > 0)
            {
                HierarchicalCodelistsType hierarchicalCodelistsType = new HierarchicalCodelistsType();
                returnType.HierarchicalCodelists = hierarchicalCodelistsType;

                foreach (IHierarchicalCodelistObject currentBean0 in buildFrom.HierarchicalCodelists)
                {
                    hierarchicalCodelistsType.HierarchicalCodelist.Add(this._hierarchicalCodelistXmlBuilder.Build(currentBean0));
                }
            }
        }

        /// <summary>
        /// Builds the metadataflows.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        /// <param name="categorisations">The categorisations.</param>
        private void BuildMetadataflows(ISdmxObjects buildFrom, QueryStructureResponseType returnType, ISet<ICategorisationObject> categorisations)
        {
            if (buildFrom.Metadataflows.Count > 0)
            {
                var metadataflowsType = new MetadataflowsType();
                returnType.Metadataflows = metadataflowsType;

                foreach (IMetadataFlow currentBean2 in buildFrom.Metadataflows)
                {
                    metadataflowsType.Metadataflow.Add(this._metadataflowXmlBuilder.Build(currentBean2, GetCategorisations(currentBean2, categorisations)));
                }
            }
        }

        /// <summary>
        /// Builds the metadata structures.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildMetadataStructures(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.MetadataStructures.Count > 0)
            {
                var msdsType = new MetadataStructureDefinitionsType();
                returnType.MetadataStructureDefinitions = msdsType;

                foreach (IMetadataStructureDefinitionObject currentBean3 in buildFrom.MetadataStructures)
                {
                    msdsType.MetadataStructureDefinition.Add(this._metadataStructureDefinitionXmlsBuilder.Build(currentBean3));
                }
            }
        }

        /// <summary>
        /// Builds the organisation schemes.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildOrganisationSchemes(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            OrganisationSchemesType orgSchemesType = null;

            // AGENCY SCHEMES
            if (buildFrom.AgenciesSchemes.Count > 0)
            {
                orgSchemesType = new OrganisationSchemesType();
                returnType.OrganisationSchemes = orgSchemesType;

                foreach (IAgencyScheme currentBean4 in buildFrom.AgenciesSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean4));
                }
            }

            // DATA CONSUMER SCHEMES
            if (buildFrom.DataConsumerSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                    returnType.OrganisationSchemes = orgSchemesType;
                }

                foreach (IDataConsumerScheme currentBean5 in buildFrom.DataConsumerSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean5));
                }
            }

            // DATA PROVIDER SCHEMES
            if (buildFrom.DataProviderSchemes.Count > 0)
            {
                if (orgSchemesType == null)
                {
                    orgSchemesType = new OrganisationSchemesType();
                    returnType.OrganisationSchemes = orgSchemesType;
                }

                foreach (IDataProviderScheme currentBean6 in buildFrom.DataProviderSchemes)
                {
                    orgSchemesType.OrganisationScheme.Add(this._organisationSchemeXmlBuilder.Build(currentBean6));
                }
            }
        }

        /// <summary>
        /// Builds the processes.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildProcesses(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.Processes.Count > 0)
            {
                var processesType = new ProcessesType();
                returnType.Processes = processesType;

                foreach (IProcessObject currentBean7 in buildFrom.Processes)
                {
                    processesType.Process.Add(this._processXmlBuilder.Build(currentBean7));
                }
            }
        }

        /// <summary>
        /// Builds the reporting taxonomies.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildReportingTaxonomies(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.ReportingTaxonomys.Count > 0)
            {
                var reportingTaxonomiesType = new ReportingTaxonomiesType();
                returnType.ReportingTaxonomies = reportingTaxonomiesType;

                foreach (IReportingTaxonomyObject currentBean9 in buildFrom.ReportingTaxonomys)
                {
                    reportingTaxonomiesType.ReportingTaxonomy.Add(this._reportingTaxonomyXmlBuilder.Build(currentBean9));
                }
            }
        }

        /// <summary>
        /// Builds the structure sets.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="returnType">Type of the return.</param>
        private void BuildStructureSets(ISdmxObjects buildFrom, QueryStructureResponseType returnType)
        {
            if (buildFrom.StructureSets.Count > 0)
            {
                var structureSetsType = new StructureSetsType();
                returnType.StructureSets = structureSetsType;

                foreach (IStructureSetObject currentBean8 in buildFrom.StructureSets)
                {
                    structureSetsType.StructureSet.Add(this._structureSetXmlBuilder.Build(currentBean8));
                }
            }
        }
    }
}