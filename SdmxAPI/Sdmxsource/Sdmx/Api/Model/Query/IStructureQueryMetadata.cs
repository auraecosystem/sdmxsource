// -----------------------------------------------------------------------
// <copyright file="IStructureQueryMetadata.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{
    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     Contains information about a Structure Query.  The information includes the response detail,
    ///     and which referenced artefacts should be  referenced in the response
    /// </summary>
    public interface IStructureQueryMetadata
    {
        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the latest versions of the given artefacts
        /// </summary>
        bool IsReturnLatest { get; }

        /// <summary>
        ///     Gets the specific structure reference if STRUCTURE_REFERENCE_DETAIL == SPECIFIC, otherwise null
        /// </summary>
        SdmxStructureType SpecificStructureReference { get; }

        /// <summary>
        ///     Gets the query detail for this structure query, can not be null
        /// </summary>
        StructureQueryDetail StructureQueryDetail { get; }

        /// <summary>
        ///     Gets the reference detail for this structure query, can not be null
        /// </summary>
        StructureReferenceDetail StructureReferenceDetail { get; }
    }
}