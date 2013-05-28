// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureSearchManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Provides methods to perform complex searches for structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    ///     Provides methods to perform complex searches for structures
    /// </summary>
    public interface IStructureSearchManager
    {
        #region Public Methods and Operators


        /// <summary>
        /// Gets the latest version of the maintainable for the given maintainable input
        /// </summary>
        /// <param name="maintainableObject"></param>
        /// <returns></returns>
        IMaintainableObject GetLatest(IMaintainableObject maintainableObject);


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

        /// <summary>
        /// Retrieves all structures that match the given query parameters in the list of query objects.  The list
        ///     must contain at least one StructureQueryObject.
        /// </summary>
        /// <param name="queries">List of queries
        /// </param>
        /// <param name="resolveReferences">
        /// - if set to true then any cross referenced structures will also be available in the SdmxObjects container
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/> .
        /// </returns>
        ISdmxObjects RetrieveStructures(IList<IStructureReference> queries, bool resolveReferences);

        #endregion
    }
}