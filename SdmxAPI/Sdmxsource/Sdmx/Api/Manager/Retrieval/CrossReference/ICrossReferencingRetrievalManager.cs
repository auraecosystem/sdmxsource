// -----------------------------------------------------------------------
// <copyright file="ICrossReferencingRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.CrossReference
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     the cross referencing retrieval manage
    /// </summary>
    public interface ICrossReferencingRetrievalManager
    {
        /// <summary>
        ///     Returns a set of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        ///     The structureReference Who References Me?
        /// </param>
        /// <param name="returnStub">
        ///     ReturnStub if true, then will return the stubs that reference the structure
        /// </param>
        /// <param name="structures">
        ///     Structures an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The MaintainableObjects
        /// </returns>
        ISet<IMaintainableObject> GetCrossReferencingStructures(
            IStructureReference structureReference, 
            bool returnStub, 
            params SdmxStructureType[] structures);

        /// <summary>
        ///     Returns a set of MaintainableObject that cross reference the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        ///     The identifiable bean to retrieve the references for - Who References Me?
        /// </param>
        /// <param name="returnStub">
        ///     ReturnStub if true, then will return the stubs that reference the structure
        /// </param>
        /// <param name="structures">
        ///     Structures an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The MaintainableObjects
        /// </returns>
        ISet<IMaintainableObject> GetCrossReferencingStructures(
            IIdentifiableObject identifiable, 
            bool returnStub, 
            params SdmxStructureType[] structures);
    }
}