// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArtefactRetrieverEngine.cs" company="Eurostat">
//   Date Created : 2013-02-09
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The base artefact retriever engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    /// The base artefact retriever engine.
    /// </summary>
    /// <typeparam name="T">
    /// The <see cref="IMaintainableMutableObject"/> based type
    /// </typeparam>
    internal abstract class ArtefactRetrieverEngine<T> : BaseRetrievalEngine, IRetrievalEngine<T>
        where T : IMaintainableMutableObject
    {
        #region Fields

        /// <summary>
        ///     The artefact command builder
        /// </summary>
        private readonly ArtefactCommandBuilder _artefactCommandBuilder;

        /// <summary>
        ///     The artefact SQL builder.
        /// </summary>
        private readonly ArtefactSqlBuilder _artefactSqlBuilder;

        /// <summary>
        ///     The artefact SQL builder for latest dataflows.
        /// </summary>
        private readonly ArtefactSqlBuilder _latestArtefactSqlBuilder;

        /// <summary>
        ///     This field holds the Mapping Store Database object.
        /// </summary>
        private readonly Database _mappingStoreDb;

        /// <summary>
        ///     The SQL query info.
        /// </summary>
        private readonly SqlQueryInfo _sqlQueryInfo;

        /// <summary>
        ///     The SQL query info.
        /// </summary>
        private readonly SqlQueryInfo _sqlQueryInfoLatest;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ArtefactRetrieverEngine{T}"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <param name="tableInfo">
        /// The table Info.
        /// </param>
        /// <param name="orderBy">
        /// The order By.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null.
        /// </exception>
        protected ArtefactRetrieverEngine(Database mappingStoreDb, TableInfo tableInfo, string orderBy = null)
        {
            if (mappingStoreDb == null)
            {
                throw new ArgumentNullException("mappingStoreDb");
            }

            this._mappingStoreDb = mappingStoreDb;
            this._artefactCommandBuilder = new ArtefactCommandBuilder(this._mappingStoreDb);
            if (tableInfo != null)
            {
                this._latestArtefactSqlBuilder = new ArtefactSqlBuilder(orderBy, VersionQueryType.Latest);
                this._artefactSqlBuilder = new ArtefactSqlBuilder(orderBy);
                this._sqlQueryInfo = this._artefactSqlBuilder.Build(tableInfo);
                this._sqlQueryInfoLatest = this._latestArtefactSqlBuilder.Build(tableInfo);
            }
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Gets the artefact <see cref="SqlQueryInfo" /> builder.
        /// </summary>
        protected ArtefactSqlBuilder ArtefactSqlBuilder
        {
            get
            {
                return this._artefactSqlBuilder;
            }
        }

        /// <summary>
        ///     Gets the command builder.
        /// </summary>
        protected virtual ArtefactCommandBuilder CommandBuilder
        {
            get
            {
                return this._artefactCommandBuilder;
            }
        }

        /// <summary>
        ///     Gets the artefact <see cref="SqlQueryInfo" /> builder for latest artefacts.
        /// </summary>
        protected ArtefactSqlBuilder LatestArtefactSqlBuilder
        {
            get
            {
                return this._latestArtefactSqlBuilder;
            }
        }

        /// <summary>
        ///     Gets the Mapping Store Database object.
        /// </summary>
        protected Database MappingStoreDb
        {
            get
            {
                return this._mappingStoreDb;
            }
        }

        /// <summary>
        ///     Gets the SQL query info for all versions
        /// </summary>
        protected SqlQueryInfo SqlQueryInfoForAll
        {
            get
            {
                return this._sqlQueryInfo;
            }
        }

        /// <summary>
        ///     Gets the SQL query info for latest versions
        /// </summary>
        protected SqlQueryInfo SqlQueryInfoForLatest
        {
            get
            {
                return this._sqlQueryInfoLatest;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IMaintainableMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/>.
        /// </returns>
        public abstract ISet<T> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail);

        /// <summary>
        /// Retrieve the <see cref="IMaintainableMutableObject"/> with the latest version group by ID and AGENCY from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableMutableObject"/>.
        /// </returns>
        public abstract T RetrieveLatest(IMaintainableRefObject maintainableRef, StructureQueryDetail detail);

        #endregion

        #region Methods

        /// <summary>
        ///     Create a new instance of <see cref="T" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        protected abstract T CreateArtefact();

        /// <summary>
        /// Get one or nothing from <paramref name="mutableObjects"/>. If there are more than one throws an
        ///     <see cref="ArgumentException"/>
        /// </summary>
        /// <param name="mutableObjects">
        /// The mutable objects.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// <paramref name="mutableObjects"/> has more than one item
        /// </exception>
        protected T GetOneOrNothing(ISet<T> mutableObjects)
        {
            //// Note do not use SingleOrDefault
            switch (mutableObjects.Count)
            {
                case 0:
                    return default(T);
                case 1:
                    return mutableObjects.First();
                default:
                    throw new ArgumentException(ErrorMessages.MoreThanOneArtefact);
            }
        }

        /// <summary>
        /// Retrieve the common <see cref="IMaintainableMutableObject"/> information from Mapping Store ARTEFACT table. This method does not retrieve the Names and Description
        /// </summary>
        /// <param name="sqlQuery">
        /// The SQL Query for artefacts
        /// </param>
        /// <param name="detail">
        /// The structure query detail
        /// </param>
        /// <returns>
        /// A dictionary with key the primary key in Mapping Store
        /// </returns>
        protected ISet<T> RetrieveArtefacts(ArtefactSqlQuery sqlQuery, StructureQueryDetail detail)
        {
            ISet<T> artefacts = new HashSet<T>();
            using (DbCommand command = this.CommandBuilder.Build(sqlQuery))
            {
                using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
                {
                    int sysIdIdx = dataReader.GetOrdinal("SYSID");
                    int idIdx = dataReader.GetOrdinal("ID");
                    int versionIdx = dataReader.GetOrdinal("VERSION");
                    int agencyIdx = dataReader.GetOrdinal("AGENCY");
                    int validFromIdx = dataReader.GetOrdinal("VALID_FROM");
                    int validToIdx = dataReader.GetOrdinal("VALID_TO");
                    int isFinalIdx = dataReader.GetOrdinal("IS_FINAL");
                    int txtIdx = dataReader.GetOrdinal("TEXT");
                    int langIdx = dataReader.GetOrdinal("LANGUAGE");
                    int typeIdx = dataReader.GetOrdinal("TYPE");
                    long lastSysId = long.MinValue;
                    T artefact = default(T);
                    while (dataReader.Read())
                    {
                        long sysId = DataReaderHelper.GetInt64(dataReader, sysIdIdx);
                        if (EqualityComparer<T>.Default.Equals(artefact, default(T)) || sysId != lastSysId)
                        {
                            lastSysId = sysId;
                            artefact = this.CreateArtefact();
                            artefact.FinalStructure = DataReaderHelper.GetTristate(dataReader, isFinalIdx);
                            artefact.EndDate = DataReaderHelper.GetStringDate(dataReader, validToIdx);
                            artefact.StartDate = DataReaderHelper.GetStringDate(dataReader, validFromIdx);
                            artefact.Version = DataReaderHelper.GetString(dataReader, versionIdx);
                            artefact.AgencyId = DataReaderHelper.GetString(dataReader, agencyIdx);
                            artefact.Id = DataReaderHelper.GetString(dataReader, idIdx);
                            switch (detail)
                            {
                                case StructureQueryDetail.ReferencedStubs:
                                case StructureQueryDetail.Full:
                                    artefact = this.RetrieveDetails(artefact, sysId);
                                    break;
                                case StructureQueryDetail.AllStubs:
                                    artefact.ExternalReference = SdmxObjectUtil.CreateTertiary(true);
                                    artefact.Stub = true;
                                    break;
                            }

                            artefacts.Add(artefact);
                        }

                        ReadLocalisedString(artefact, typeIdx, txtIdx, langIdx, dataReader, detail);
                    }
                }
            }

            return artefacts;
        }

        /// <summary>
        /// Retrieve details for the specified <paramref name="artefact"/> with MAPPING STORE ARTEFACT.ART_ID equal to
        ///     <paramref name="sysId"/>
        /// </summary>
        /// <param name="artefact">
        /// The artefact.
        /// </param>
        /// <param name="sysId">
        /// The MAPPING STORE ARTEFACT.ART_ID value
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        protected abstract T RetrieveDetails(T artefact, long sysId);

        /// <summary>
        /// Generic method for retrieving <see cref="IStructureReference"/> based objects
        /// </summary>
        /// <param name="outList">
        /// The output list
        /// </param>
        /// <param name="command">
        /// The current <see cref="DbCommand"/>
        /// </param>
        /// <param name="structureType">
        /// The structure Type.
        /// </param>
        protected void RetrieveRef(ICollection<IStructureReference> outList, DbCommand command, SdmxStructureEnumType structureType)
        {
            using (IDataReader dataReader = this._mappingStoreDb.ExecuteReader(command))
            {
                int idField = dataReader.GetOrdinal("ID");
                int agencyField = dataReader.GetOrdinal("AGENCY");
                int versionField = dataReader.GetOrdinal("VERSION");
                while (dataReader.Read())
                {
                    var item = new StructureReferenceImpl(SdmxStructureType.GetFromEnum(structureType))
                                   {
                                       MaintainableId = DataReaderHelper.GetString(dataReader, idField), 
                                       Version = DataReaderHelper.GetString(dataReader, versionField), 
                                       AgencyId = DataReaderHelper.GetString(dataReader, agencyField)
                                   };
                    outList.Add(item);
                }
            }
        }

        #endregion
    }
}