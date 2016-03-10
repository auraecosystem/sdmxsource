// -----------------------------------------------------------------------
// <copyright file="ICategorisationRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;

    #endregion

    /// <summary>
    ///     Responsible for retrieving categorisations for particular structures
    /// </summary>
    public interface ICategorisationRetrievalManager
    {
        /// <summary>
        ///     Gets categorisations for a given identifiable
        /// </summary>
        /// <param name="identifiable">
        ///     Identifiable Object
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{ICategorisationObject}" /> .
        /// </returns>
        ISet<ICategorisationObject> GetCategorisations(IIdentifiableObject identifiable);

        /// <summary>
        ///     Gets the categorisations for category.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <returns>all categorisations for the given category</returns>
        ISet<ICategorisationObject> GetCategorisationsForCategory(ICategoryObject category);

        /// <summary>
        ///     Gets the categorizations for category scheme.
        /// </summary>
        /// <param name="scheme">The scheme.</param>
        /// <returns>all categorizations for the given category scheme</returns>
        ISet<ICategorisationObject> GetCategorisationsForCategoryScheme(ICategorySchemeObject scheme);

        /// <summary>
        ///     Gets the categorisation base objects for a given identifiable
        /// </summary>
        /// <param name="identifiable">Identifiable Object </param>
        /// <returns>
        ///     The <see cref="ISet{ICategorisationSuperObject}" /> .
        /// </returns>
        ISet<ICategorisationSuperObject> GetCategorisationSuperObjectForCategory(IIdentifiableObject identifiable);

        /// <summary>
        ///     Gets the categorisation base objects for a given category, optionally a filter of allowable categorised
        ///     structure types can be returned
        /// </summary>
        /// <param name="category">
        ///     The category.
        /// </param>
        /// <param name="includeTypes">
        ///     The include Types.
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{ICategorisationSuperObject}" /> .
        /// </returns>
        ISet<ICategorisationSuperObject> GetCategorisationSuperObjectForCategory(
            ICategoryObject category, 
            params SdmxStructureType[] includeTypes);
    }
}