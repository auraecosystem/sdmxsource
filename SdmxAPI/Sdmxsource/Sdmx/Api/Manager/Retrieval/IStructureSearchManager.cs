// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureSearchManager.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Provides methods to perform complex searches for structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    ///     Provides methods to perform complex searches for structures
    /// </summary>
    public interface IStructureSearchManager
    {
        #region Public Methods and Operators


       /* /// <summary>
        /// Gets a list of Categorisations that cross reference the given identifiable structure
        /// </summary>
        /// <param name="maintainable">
        /// The maintainable.
        /// </param>
        /// <returns>
        /// The <see cref="IList{ICategorisationObject}"/> .
        /// </returns>
        IList<ICategorisationObject> GetCrossReferencingCategorisations(IMaintainableObject maintainable);*/

        /// <summary>
        /// Gets a set of maintainables that match the given query parameters
        /// </summary>
        /// <param name="structureQuery">
        /// The structure Query.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/> .
        /// </returns>
        ISdmxObjects GetMaintainables(IRestStructureQuery structureQuery);

        ///// <summary>
        ///// Retrieves all structures that match the given query parameters in the list of query objects.  The list
        /////     must contain at least one StructureQueryObject.
        ///// </summary>
        ///// <param name="queries">List of queries
        ///// </param>
        ///// <param name="resolveReferences">
        ///// - if set to true then any cross referenced structures will also be available in the SdmxObjects container
        ///// </param>
        ///// <returns>
        ///// The <see cref="ISdmxObjects"/> .
        ///// </returns>
        //ISdmxObjects RetrieveStructures(IList<IStructureReference> queries, bool resolveReferences);

        #endregion
    }
}