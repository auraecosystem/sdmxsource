// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConceptSchemeRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-11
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
    using System.Data;
    using System.Data.Common;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ConceptScheme;

    /// <summary>
    ///     The concept scheme retrieval engine.
    /// </summary>
    internal class ConceptSchemeRetrievalEngine : ItemSchemeRetrieverEngine<IConceptSchemeMutableObject, IConceptMutableObject>, IRetrievalEngine<IConceptSchemeMutableObject>
    {
        #region Fields

        /// <summary>
        /// The artefact SQL builder.
        /// </summary>
        private static readonly ArtefactSqlBuilder _artefactSqlBuilder = new ArtefactSqlBuilder();

        /// <summary>
        /// The SQL query info.
        /// </summary>
        private static readonly SqlQueryInfo _sqlQueryInfo = _artefactSqlBuilder.Build(ConceptSchemeConstant.TableInfo);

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
        /// Initializes a new instance of the <see cref="ConceptSchemeRetrievalEngine"/> class. 
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null
        /// </exception>
        public ConceptSchemeRetrievalEngine(Database mappingStoreDb)
            : base(mappingStoreDb)
        {
            this._itemSqlQueryBuilder = new ItemSqlQueryBuilder(mappingStoreDb, ConceptSchemeConstant.ItemOrderBy);
            this._itemSqlQueryInfo = this._itemSqlQueryBuilder.Build(ConceptSchemeConstant.ItemTableInfo);
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IConceptSchemeMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IConceptSchemeMutableObject}"/>.
        /// </returns>
        public ISet<IConceptSchemeMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            return this.GetMutableObjects(new ArtefactSqlQuery(_sqlQueryInfo, maintainableRef), detail);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Create a new instance of <see cref="IConceptSchemeMutableObject" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="IConceptSchemeMutableObject" />.
        /// </returns>
        protected override IConceptSchemeMutableObject CreateArtefact()
        {
            return new ConceptSchemeMutableCore();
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
        protected override void FillItems(IConceptSchemeMutableObject itemScheme, long parentSysId)
        {
            var itemQuery = new ItemSqlQuery(this._itemSqlQueryInfo, parentSysId);

            using (DbCommand command = this.ItemCommandBuilder.Build(itemQuery))
            {
                using (IDataReader dataReader = this.MappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    long lastSysId = long.MinValue;
                    IConceptMutableObject item = null;
                    while (dataReader.Read())
                    {
                        long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        if (item == null || sysId != lastSysId)
                        {
                            lastSysId = sysId;
                            item = new ConceptMutableCore();
                            PopulateItem(item, dataReader, idIdx);
                            itemScheme.AddItem(item);
                        }

                        ReadLocalisedString(item, typeIdx, txtIdx, langIdx, dataReader);
                    }
                }
            }
        }

        #endregion
    }
}