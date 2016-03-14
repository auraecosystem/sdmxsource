// -----------------------------------------------------------------------
// <copyright file="IComplexStructureQueryMetadata.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Contains information about a Complex Structure Query.  The information includes the response detail,
    ///     and which referenced artefacts should be referenced in the response
    /// </summary>
    public interface IComplexStructureQueryMetadata
    {
        /// <summary>
        ///     Gets a value indicating whether the attribute processConstraints is set to true. Triggers potential creation of
        ///     partial structures.
        /// </summary>
        /// <value><c>true</c> if the attribute processConstraints is set to true. otherwise, <c>false</c>.</value>
        bool IsProcessConstraints { get; }

        /// <summary>
        ///     Gets reference specific structures
        ///     If STRUCTURE_REFERENCE_DETAIL == SPECIFIC, this method will return the specific structures for getting references,
        ///     returns null otherwise
        /// </summary>
        IList<SdmxStructureType> ReferenceSpecificStructures { get; }

        /// <summary>
        ///     Gets the query details for the resolved references, can not be null
        /// </summary>
        ComplexMaintainableQueryDetail ReferencesQueryDetail { get; }

        /// <summary>
        ///     Gets the query detail for this structure query, can not be null
        /// </summary>
        ComplexStructureQueryDetail StructureQueryDetail { get; }

        /// <summary>
        ///     Gets the reference detail for this structure query, can not be null
        /// </summary>
        StructureReferenceDetail StructureReferenceDetail { get; }

        /// <summary>
        ///     Return true if the matched artefact should be returned in the query result besides the referenced artefacts.
        /// </summary>
        /// <returns>
        ///     The return value
        /// </returns>
        bool IsReturnedMatchedArtefact();
    }
}