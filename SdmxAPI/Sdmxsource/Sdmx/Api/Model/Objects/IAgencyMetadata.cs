// -----------------------------------------------------------------------
// <copyright file="IAgencyMetadata.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     The AgencyMetadata interface.
    /// </summary>
    public interface IAgencyMetadata
    {
        /// <summary>
        ///     Gets the agency id.
        /// </summary>
        string AgencyId { get; }

        /// <summary>
        ///     Gets the number agency schemes.
        /// </summary>
        int NumberAgencySchemes { get; }

        /// <summary>
        ///     Gets the number attachment constraint.
        /// </summary>
        int NumberAttachmentConstraint { get; }

        /// <summary>
        ///     Gets the number categorisations.
        /// </summary>
        int NumberCategorisations { get; }

        /// <summary>
        ///     Gets the number category schemes.
        /// </summary>
        int NumberCategorySchemes { get; }

        /// <summary>
        ///     Gets the number codelists.
        /// </summary>
        int NumberCodelists { get; }

        /// <summary>
        ///     Gets the number concept schemes.
        /// </summary>
        int NumberConceptSchemes { get; }

        /// <summary>
        ///     Gets the number content constraint Object.
        /// </summary>
        int NumberContentConstraintObject { get; }

        /// <summary>
        ///     Gets the number data consumer schemes.
        /// </summary>
        int NumberDataConsumerSchemes { get; }

        /// <summary>
        ///     Gets the number dataflows.
        /// </summary>
        int NumberDataflows { get; }

        /// <summary>
        ///     Gets the number data provider schemes.
        /// </summary>
        int NumberDataProviderSchemes { get; }

        /// <summary>
        ///     Gets the number data structures.
        /// </summary>
        int NumberDataStructures { get; }

        /// <summary>
        ///     Gets the number hierarchical codelists.
        /// </summary>
        int NumberHierarchicalCodelists { get; }

        /// <summary>
        ///     Gets the number maintainable.
        /// </summary>
        int NumberMaintainables { get; }

        /// <summary>
        ///     Gets the number metadataflows.
        /// </summary>
        int NumberMetadataflows { get; }

        /// <summary>
        ///     Gets the number metadata structure definitions.
        /// </summary>
        int NumberMetadataStructureDefinitions { get; }

        /// <summary>
        ///     Gets the number organisation unit schemes.
        /// </summary>
        int NumberOrganisationUnitSchemes { get; }

        /// <summary>
        ///     Gets the number processes.
        /// </summary>
        int NumberProcesses { get; }

        /// <summary>
        ///     Gets the number provisions.
        /// </summary>
        int NumberProvisions { get; }

        /// <summary>
        ///     Gets the number reporting taxonomies.
        /// </summary>
        int NumberReportingTaxonomies { get; }

        /// <summary>
        ///     Gets the number structure sets.
        /// </summary>
        int NumberStructureSets { get; }

        /// <summary>
        ///     The get number of maintainable.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        int GetNumberOfMaintainables(SdmxStructureEnumType structureType);
    }
}