// -----------------------------------------------------------------------
// <copyright file="ICrossReferenceMutableRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The CrossReferenceRetrievalMutableManager is used to retrieve mutable structures that cross reference or are cross
    ///     referenced by the
    ///     given structures.
    /// </summary>
    public interface ICrossReferenceMutableRetrievalManager
    {
        /// <summary>
        ///     Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        ///     - What Do I Reference?
        /// </param>
        /// <param name="returnStub">
        ///     The return Stub.
        /// </param>
        /// <param name="structures">
        ///     an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The <see cref="IList{IMaintainableMutableObject}" />.
        /// </returns>
        IList<IMaintainableMutableObject> GetCrossReferencedStructures(
            IStructureReference structureReference, 
            bool returnStub, 
            params SdmxStructureType[] structures);

        /// <summary>
        ///     Returns a list of MaintainableObject that are cross referenced by the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        ///     the identifiable bean to retrieve the references for - What Do I Reference?
        /// </param>
        /// <param name="returnStub">
        ///     The return Stub.
        /// </param>
        /// <param name="structures">
        ///     an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The <see cref="IList{IMaintainableMutableObject}" />.
        /// </returns>
        IList<IMaintainableMutableObject> GetCrossReferencedStructures(
            IIdentifiableMutableObject identifiable, 
            bool returnStub, 
            params SdmxStructureType[] structures);

        /// <summary>
        ///     Returns a tree structure representing the <paramref name="maintainableObject" /> and all the structures that cross
        ///     reference it, and the structures that reference them, and so on.
        /// </summary>
        /// <param name="maintainableObject">
        ///     The maintainable object to build the tree for.
        /// </param>
        /// <returns>
        ///     The <see cref="ICrossReferencingTree" />.
        /// </returns>
        IMutableCrossReferencingTree GetCrossReferenceTree(IMaintainableMutableObject maintainableObject);

        /// <summary>
        ///     Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        ///     Who References Me?
        /// </param>
        /// <param name="returnStub">
        ///     The return Stub.
        /// </param>
        /// <param name="structures">
        ///     an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The <see cref="IList{IMaintainableMutableObject}" />.
        /// </returns>
        IList<IMaintainableMutableObject> GetCrossReferencingStructures(
            IStructureReference structureReference, 
            bool returnStub, 
            params SdmxStructureType[] structures);

        /// <summary>
        ///     Returns a list of MaintainableObject that cross reference the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        ///     the identifiable bean to retrieve the references for - Who References Me?
        /// </param>
        /// <param name="returnStub">
        ///     The return Stub.
        /// </param>
        /// <param name="structures">
        ///     an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        ///     The <see cref="IList{IMaintainableMutableObject}" />.
        /// </returns>
        IList<IMaintainableMutableObject> GetCrossReferencingStructures(
            IIdentifiableMutableObject identifiable, 
            bool returnStub, 
            params SdmxStructureType[] structures);
    }
}