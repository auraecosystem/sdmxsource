// -----------------------------------------------------------------------
// <copyright file="ICrossReferenceUpdaterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    /// <typeparam name="T">
    ///     The Maintainable Object
    /// </typeparam>
    public interface ICrossReferenceUpdaterEngine<T>
        where T : IMaintainableObject
    {
        /// <summary>
        ///     Updates the maintainable (T) by altering any references that exist in the key of the updateReferences Map, to the
        ///     corresponding value in the Map, the version
        ///     of the maintainable is also changed to the newVersionNumber.
        /// </summary>
        /// <param name="maintianable">
        ///     The maintainable to alter
        /// </param>
        /// <param name="updateReferences">
        ///     The references from/to map
        /// </param>
        /// <param name="newVersionNumber">
        ///     The version number to give the new maintainable.
        /// </param>
        /// <returns>
        ///     The <see cref="T" /> newly created maintainable.
        /// </returns>
        T UpdateReferences(
            T maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber);
    }
}