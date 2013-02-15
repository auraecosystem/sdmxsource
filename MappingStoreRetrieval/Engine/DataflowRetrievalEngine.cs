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
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;

    /// <summary>
    ///     The dataflow retrieval engine.
    /// </summary>
    internal class DataflowRetrievalEngine : ArtefactRetrieverEngine<IDataflowMutableObject>, IRetrievalEngine<IDataflowMutableObject>
    {
        #region Static Fields

        /// <summary>
        ///     The artefact SQL builder.
        /// </summary>
        private static readonly ArtefactSqlBuilder _artefactSqlBuilder = new ArtefactSqlBuilder();

        /// <summary>
        ///     The SQL query info.
        /// </summary>
        private static readonly SqlQueryInfo _sqlQueryInfo = _artefactSqlBuilder.Build(DataflowConstant.TableInfo);

        #endregion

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
            : base(mappingStoreDb)
        {
            this._allowedDataflows = allowedDataflows;
            this._artefactCommandBuilder = new DataflowCommandBuilder(mappingStoreDb, allowedDataflows, filter);
            var sqlQueryBuilder = new ReferencedSqlQueryBuilder(this.MappingStoreDb, null);
            this._keyFamilyRefQuery = sqlQueryBuilder.Build(DataflowConstant.KeyFamilyRefQueryFormat);
            this._keyFamilyRefCommandBuilder = new ItemCommandBuilder(this.MappingStoreDb);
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

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IMaintainableMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IMaintainableMutableObject}"/>.
        /// </returns>
        public ISet<IDataflowMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            var dataflowMutableObjects = new HashSet<IDataflowMutableObject>();
            var artefactSqlQuery = new ArtefactSqlQuery(_sqlQueryInfo, maintainableRef);
            var idAgencyToDataflow = new Dictionary<string, long>(StringComparer.Ordinal);
            var sysIdDataflow = new Dictionary<long, IDataflowMutableObject>();

            // do a security check. 
            if (!SecurityHelper.Contains(this._allowedDataflows, maintainableRef))
            {
                return dataflowMutableObjects;
            }

            foreach (KeyValuePair<long, IDataflowMutableObject> retrieveArtefact in this.RetrieveArtefacts(artefactSqlQuery))
            {
                long sysId = retrieveArtefact.Key;
                IDataflowMutableObject artefact = retrieveArtefact.Value;
                string key = artefact.Id + artefact.AgencyId;

                // NOTE it expects the SQL Query to have a ORDER BY ID, VERSION, AGENCY
                idAgencyToDataflow[key] = sysId;
                sysIdDataflow.Add(sysId, artefact);
            }

            // then populate the complete
            foreach (long sysId in idAgencyToDataflow.Values)
            {
                IDataflowMutableObject artefact = sysIdDataflow[sysId];
                switch (detail)
                {
                    case StructureQueryDetail.Full:
                    case StructureQueryDetail.ReferencedStubs:
                        artefact.DataStructureRef = this.GetKeyFamilyRef(sysId);
                        break;
                }

                if (artefact.Name.Count == 0)
                {
                    artefact.AddName("en", artefact.Id);
                }

                dataflowMutableObjects.Add(artefact);
            }

            return dataflowMutableObjects;
        }

        #endregion

        #region Methods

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