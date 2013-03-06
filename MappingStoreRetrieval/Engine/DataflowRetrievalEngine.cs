// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataflowRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-12
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The dataflow retrieval engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Extensions;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;

    /// <summary>
    ///     The dataflow retrieval engine.
    /// </summary>
    internal class DataflowRetrievalEngine : ArtefactRetrieverEngine<IDataflowMutableObject>
    {
        #region Fields

        /// <summary>
        ///     The set of allowed dataflows
        /// </summary>
        private readonly ICollection<IMaintainableRefObject> _allowedDataflows;

        /// <summary>
        ///     The artefact command builder
        /// </summary>
        private readonly DataflowCommandBuilder _artefactCommandBuilder;

        /// <summary>
        ///     The _key family ref command builder.
        /// </summary>
        private readonly ItemCommandBuilder _keyFamilyRefCommandBuilder;

        /// <summary>
        ///     The _key family ref query.
        /// </summary>
        private readonly SqlQueryInfo _keyFamilyRefQuery;

        /// <summary>
        ///     The SQL query info for getting the latest version only.
        /// </summary>
        private readonly SqlQueryInfo _sqlQueryInfoLatest;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataflowRetrievalEngine"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        /// <param name="filter">
        /// The filter. (Optional defaults to <see cref="DataflowFilter.Production"/>
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null.
        /// </exception>
        public DataflowRetrievalEngine(Database mappingStoreDb, ICollection<IMaintainableRefObject> allowedDataflows, DataflowFilter filter = DataflowFilter.Production)
            : base(mappingStoreDb, DataflowConstant.TableInfo)
        {
            this._allowedDataflows = allowedDataflows;
            this._artefactCommandBuilder = new DataflowCommandBuilder(mappingStoreDb, allowedDataflows, filter);
            var sqlQueryBuilder = new ReferencedSqlQueryBuilder(this.MappingStoreDb, null);
            this._keyFamilyRefQuery = sqlQueryBuilder.Build(DataflowConstant.KeyFamilyRefQueryFormat);
            this._keyFamilyRefCommandBuilder = new ItemCommandBuilder(this.MappingStoreDb);
            var latestArtefactSqlBuilder = new ArtefactSqlBuilder(null, VersionQueryType.Latest, DataflowConstant.ProductionWhereLatestClause);
            this._sqlQueryInfoLatest = latestArtefactSqlBuilder.Build(DataflowConstant.TableInfo);
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Gets the command builder.
        /// </summary>
        protected override ArtefactCommandBuilder CommandBuilder
        {
            get
            {
                return this._artefactCommandBuilder;
            }
        }

        /// <summary>
        ///     Gets the SQL query info for latest versions
        /// </summary>
        protected override SqlQueryInfo SqlQueryInfoForLatest
        {
            get
            {
                return this._sqlQueryInfoLatest;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IDataflowMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IDataflowMutableObject}"/>.
        /// </returns>
        public override ISet<IDataflowMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            var dataflowMutableObjects = new HashSet<IDataflowMutableObject>();

            //// TODO default to return the latest versions because NSI Client needs it. <INSERT> MT ticket when SLI opens it.
            var artefactSqlQuery = new ArtefactSqlQuery(this.SqlQueryInfoForLatest, maintainableRef);

            // do a security check. 
            return !SecurityHelper.Contains(this._allowedDataflows, maintainableRef) ? dataflowMutableObjects : this.RetrieveArtefacts(artefactSqlQuery, detail);
        }

        /// <summary>
        /// Retrieve the <see cref="IDataflowMutableObject"/> with the latest version group by ID and AGENCY from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        ///     The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        ///     The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IDataflowMutableObject}"/>.
        /// </returns>
        public override IDataflowMutableObject RetrieveLatest(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            var mutableObjects = this.Retrieve(maintainableRef, detail);
            return mutableObjects.GetOneOrNothing();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns the referenced from inner joins to use with <see cref="ArtefactParentsSqlBuilder"/>
        /// </summary>
        /// <param name="structureEnumType">
        /// The structure  type.
        /// </param>
        /// <returns>
        /// The referenced from inner joins
        /// </returns>
        protected override string GetReferencedFromInnerJoins(SdmxStructureEnumType structureEnumType)
        {
            string innerJoin = null;
            switch (structureEnumType)
            {
                    case SdmxStructureEnumType.Dsd:
                    innerJoin = DsdConstant.ReferencedByDataflow;
                    break;
            }

            return innerJoin;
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
        /// The <see cref="IDataflowMutableObject"/>.
        /// </returns>
        protected override IDataflowMutableObject RetrieveDetails(IDataflowMutableObject artefact, long sysId)
        {
            artefact.DataStructureRef = this.GetKeyFamilyRef(sysId);
            return artefact;
        }

        /// <summary>
        ///     Create a new instance of <see cref="IDataflowMutableObject" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataflowMutableObject" />.
        /// </returns>
        protected override IDataflowMutableObject CreateArtefact()
        {
            return new DataflowMutableCore();
        }

        /// <summary>
        /// Get KeyFamilyRef for the given dataflow
        /// </summary>
        /// <param name="dataflowId">
        /// The dataflow primary key value in Mapping Store
        /// </param>
        /// <returns>
        /// A KeyFamilyRef object
        /// </returns>
        private IStructureReference GetKeyFamilyRef(long dataflowId)
        {
            var list = new List<IStructureReference>();

            using (DbCommand command = this._keyFamilyRefCommandBuilder.Build(new ItemSqlQuery(this._keyFamilyRefQuery, dataflowId)))
            {
                this.RetrieveRef(list, command, SdmxStructureEnumType.Dsd);
            }

            return list.Count > 0 ? list[0] : null;
        }

        #endregion
    }
}