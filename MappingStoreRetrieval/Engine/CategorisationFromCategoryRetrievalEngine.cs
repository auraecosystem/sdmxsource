// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CategorisationFromCategoryRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-14
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The categorisation from category retrieval engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;

    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// The categorisation from category retrieval engine.
    /// </summary>
    internal class CategorisationFromCategoryRetrievalEngine : CategorisationRetrievalEngine
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorisationFromCategoryRetrievalEngine"/> class. 
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null.
        /// </exception>
        public CategorisationFromCategoryRetrievalEngine(Database mappingStoreDb, ICollection<IMaintainableRefObject> allowedDataflows = null)
            : base(mappingStoreDb, CategorisationConstant.CategorySchemeTableAlias, allowedDataflows)
        {
        }

        #endregion

    }
}