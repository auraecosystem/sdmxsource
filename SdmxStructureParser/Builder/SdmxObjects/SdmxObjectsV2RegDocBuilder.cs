// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsV2RegDocBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry.StructureType;

    /// <summary>
    ///     The sdmx beans v 2 registry interface doc builder.
    /// </summary>
    public class SdmxObjectsV2RegDocBuilder : AbstractSdmxObjectsV2Builder, IBuilder<ISdmxObjects, RegistryInterface>
    {
        /// <summary>
        ///     Builds an <see cref="ISdmxObjects" /> object from the specified <paramref name="registryInterface" />
        /// </summary>
        /// <param name="registryInterface">
        ///     An <see cref="RegistryInterface" /> to build the output object from
        /// </param>
        /// <returns>
        ///     an <see cref="ISdmxObjects" /> object from the specified <paramref name="registryInterface" />
        /// </returns>
        /// <exception cref="BuilderException">
        ///     - If anything goes wrong during the build process
        /// </exception>
        public virtual ISdmxObjects Build(RegistryInterface registryInterface)
        {
            RegistryInterfaceType rit = registryInterface.Content;
            ISdmxObjects beans = new SdmxObjectsImpl(new HeaderImpl(rit.Header));
            if (rit.SubmitStructureRequest != null)
            {
                if (rit.SubmitStructureRequest.Structure != null)
                {
                    return this.Build(rit.SubmitStructureRequest.Structure, beans);
                }
            }

            if (rit.QueryStructureResponse != null)
            {
                return this.Build(rit.QueryStructureResponse, beans);
            }

            return beans;
        }

        /// <summary>
        ///     Builds an <see cref="ISdmxObjects" /> object from the specified <paramref name="structures" />
        /// </summary>
        /// <param name="structures">
        ///     An <see cref="StructureType" /> to build the output object from
        /// </param>
        /// <param name="beans">
        ///     The SDMX objects
        /// </param>
        /// <returns>
        ///     an <see cref="ISdmxObjects" /> object from the specified <paramref name="structures" />
        /// </returns>
        /// <exception cref="BuilderException">
        ///     - If anything goes wrong during the build process
        /// </exception>
        public ISdmxObjects Build(StructureType structures, ISdmxObjects beans)
        {
            var urns = new HashSet<Uri>();

            // CATEGORY SCHEMES
            this.ProcessCategorySchemes(structures.CategorySchemes, beans);

            // CODELISTS
            this.ProcessCodelists(structures.CodeLists, beans, urns);

            // CONCEPT SCHEMES
            this.ProcessConceptSchemes(structures.Concepts, beans, urns);

            // DATAFLOWS
            this.ProcessDataflows(structures.Dataflows, beans);

            // HIERARCHICAL CODELISTS
            this.ProcessHierarchicalCodelists(structures.HierarchicalCodelists, beans, urns);

            // KEY FAMILIES
            this.ProcessKeyFamilies(structures.KeyFamilies, beans, urns);

            // METADATA FLOWS
            this.ProcessMetadataFlows(structures.Metadataflows, beans);

            // METADATASTRUCTURE DEFINITIONS
            ProcessMetadataStructureDefinitions(structures.MetadataStructureDefinitions, beans, urns);

            // ORGANISATION SCHEMES
            this.ProcessOrganisationSchemes(structures.OrganisationSchemes, beans, urns);

            this.ProcessProcesses(structures.Processes, beans, urns);

            this.ProcessReportingTaxonomies(structures.ReportingTaxonomies, beans, urns);

            this.ProcessStructureSets(structures.StructureSets, beans, urns);

            return beans;
        }

        /// <summary>
        ///     Builds an <see cref="ISdmxObjects" /> object from the specified <paramref name="structures" />
        /// </summary>
        /// <param name="structures">
        ///     An <see cref="StructureType" /> to build the output object from
        /// </param>
        /// <param name="beans">
        ///     The SDMX objects
        /// </param>
        /// <returns>
        ///     an <see cref="ISdmxObjects" /> object from the specified <paramref name="structures" />
        /// </returns>
        /// <exception cref="BuilderException">
        ///     - If anything goes wrong during the build process
        /// </exception>
        private ISdmxObjects Build(QueryStructureResponseType structures, ISdmxObjects beans)
        {
            var urns = new HashSet<Uri>();

            // CATEGORY SCHEMES
            this.ProcessCategorySchemes(structures.CategorySchemes, beans);

            // CODELISTS
            this.ProcessCodelists(structures.CodeLists, beans, urns);

            // CONCEPT SCHEMES
            this.ProcessConceptSchemes(structures.Concepts, beans, urns);

            // DATAFLOWS
            this.ProcessDataflows(structures.Dataflows, beans);

            // HIERARCHICAL CODELISTS
            this.ProcessHierarchicalCodelists(structures.HierarchicalCodelists, beans, urns);

            // KEY FAMILIES
            this.ProcessKeyFamilies(structures.KeyFamilies, beans, urns);

            // METADATA FLOWS
            this.ProcessMetadataFlows(structures.Metadataflows, beans);

            // METADATASTRUCTURE DEFINITIONS
            ProcessMetadataStructureDefinitions(structures.MetadataStructureDefinitions, beans, urns);

            // ORGANISATION SCHEMES
            this.ProcessOrganisationSchemes(structures.OrganisationSchemes, beans, urns);

            this.ProcessProcesses(structures.Processes, beans, urns);

            this.ProcessReportingTaxonomies(structures.ReportingTaxonomies, beans, urns);

            this.ProcessStructureSets(structures.StructureSets, beans, urns);

            return beans;
        }
    }
}