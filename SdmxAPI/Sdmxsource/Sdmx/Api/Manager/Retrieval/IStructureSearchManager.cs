// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureSearchManager.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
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