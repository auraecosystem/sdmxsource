// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CategorySchemeRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-12
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The concept scheme retrieval engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme;

    /// <summary>
    ///     The concept scheme retrieval engine.
    /// </summary>
    internal class CategorySchemeRetrievalEngine : HierarchicalItemSchemeRetrievalEngine<ICategorySchemeMutableObject, ICategoryMutableObject>, IRetrievalEngine<ICategorySchemeMutableObject>
    {
        #region Static Fields

        /// <summary>
        ///     The artefact SQL builder.
        /// </summary>
        private static readonly ArtefactSqlBuilder _artefactSqlBuilder = new ArtefactSqlBuilder();

        /// <summary>
        ///     The SQL query info.
        /// </summary>
        private static readonly SqlQueryInfo _sqlQueryInfo = _artefactSqlBuilder.Build(CategorySchemeConstant.TableInfo);

        #endregion

        #region Fields

        /// <summary>
        ///     The _item <see cref="SqlQueryInfo" /> builder.
        /// </summary>
        private readonly ItemSqlQueryBuilder _itemSqlQueryBuilder;

        /// <summary>
        ///     The _item SQL query info.
        /// </summary>
        private readonly SqlQueryInfo _itemSqlQueryInfo;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorySchemeRetrievalEngine"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null
        /// </exception>
        public CategorySchemeRetrievalEngine(Database mappingStoreDb)
            : base(mappingStoreDb)
        {
            this._itemSqlQueryBuilder = new ItemSqlQueryBuilder(mappingStoreDb, CategorySchemeConstant.ItemOrderBy);
            this._itemSqlQueryInfo = this._itemSqlQueryBuilder.Build(CategorySchemeConstant.ItemTableInfo);
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="ICategorySchemeMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{ICategorySchemeMutableObject}"/>.
        /// </returns>
        public ISet<ICategorySchemeMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            return this.GetMutableObjects(new ArtefactSqlQuery(_sqlQueryInfo, maintainableRef), detail);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Create a new instance of <see cref="ICategorySchemeMutableObject" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="ICategorySchemeMutableObject" />.
        /// </returns>
        protected override ICategorySchemeMutableObject CreateArtefact()
        {
            return new CategorySchemeMutableCore();
        }

        /// <summary>
        ///     Create an item.
        /// </summary>
        /// <returns>
        ///     The <see cref="ICategoryMutableObject" />.
        /// </returns>
        protected override ICategoryMutableObject CreateItem()
        {
            return new CategoryMutableCore();
        }

        /// <summary>
        /// When this method is overridden it is used to retrieve Items of a ItemScheme and populate the output List
        /// </summary>
        /// <param name="itemScheme">
        /// The <see cref="IItemSchemeMutableObject{T}"/> to fill with <see cref="IItemMutableObject"/>
        /// </param>
        /// <param name="parentSysId">
        /// The primary key of the Item Scheme from Mapping Store table ARTEFACT.ART_ID field
        /// </param>
        protected override void FillItems(ICategorySchemeMutableObject itemScheme, long parentSysId)
        {
            var itemQuery = new ItemSqlQuery(this._itemSqlQueryInfo, parentSysId);
            this.FillItemWithParent(itemScheme, parentSysId, itemQuery);
        }

        /// <summary>
        /// Handle item child method. Override to handle parent relationships
        /// </summary>
        /// <param name="itemSchemeBean">
        /// The item scheme bean.
        /// </param>
        /// <param name="allItems">
        /// The all items.
        /// </param>
        /// <param name="childItems">
        /// The child items.
        /// </param>
        /// <param name="childSysId">
        /// The child sys id.
        /// </param>
        /// <param name="category">
        /// The child.
        /// </param>
        protected override void HandleItemChild(
            ICategorySchemeMutableObject itemSchemeBean, IDictionary<long, ICategoryMutableObject> allItems, IDictionary<long, long> childItems, long childSysId, ICategoryMutableObject category)
        {
            long parentItemId;
            if (category.Name.Count == 0)
            {
                category.AddName("en", category.Id);
            }

            if (childItems.TryGetValue(childSysId, out parentItemId))
            {
                // has parent
                ICategoryMutableObject parent = allItems[parentItemId];

                parent.AddItem(category);

                //// TODO Common API has no ParentId
                //// category.ParentId = parent.Id;
            }
            else
            {
                // add only root elements
                itemSchemeBean.AddItem(category);
            }

            //// TODO handle this at CategorisationRetrievalEngine
            //// this.PopulateDataflowRef(sysId, category.DataflowRef);
        }

        #endregion
    }
}