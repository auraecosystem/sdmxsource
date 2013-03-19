// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICategorisationRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Responsible for retrieving categorisations for particular structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;

    #endregion

    /// <summary>
    ///     Responsible for retrieving categorisations for particular structures
    /// </summary>
    public interface ICategorisationRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets categorisations for a given identifiable
        /// </summary>
        /// <param name="identifiable">Identifiable Object
        /// </param>
        /// <returns>
        /// The <see cref="ISet{ICategorisationObject}"/> .
        /// </returns>
        ISet<ICategorisationObject> GetCategorisations(IIdentifiableObject identifiable);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        ISet<ICategorisationObject> GetCategorisationsForCategory(ICategoryObject category);

        /// <summary>
        /// Gets the categorisation base objects for a given identifiable
        /// </summary>
        /// <param name="identifiable">Identifiable Object </param>
        /// <returns>
        /// The <see cref="ISet{ICategorisationObjectBase}"/> .
        /// </returns>
        ISet<ICategorisationObjectBase> GetCategorisationBaseObjectForCategory(IIdentifiableObject identifiable);

        /// <summary>
        /// Gets the categorisation base objects for a given category, optionally a filter of allowable categorised
        ///     structure types can be returned
        /// </summary>
        /// <param name="category">
        /// The category.
        /// </param>
        /// <param name="includeTypes">
        /// The include Types.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{ICategorisationObjectBase}"/> .
        /// </returns>
        ISet<ICategorisationObjectBase> GetCategorisationBaseObjectForCategory(ICategoryObject category, params SdmxStructureType[] includeTypes);



        #endregion
    }
}