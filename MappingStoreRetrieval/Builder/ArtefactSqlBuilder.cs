// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ArtefactSqlBuilder.cs" company="Eurostat">
//   Date Created : 2013-02-09
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The artefact SQL builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Builder
{
    using System;
    using System.Globalization;

    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Model;

    /// <summary>
    ///     The artefact SQL builder.
    /// </summary>
    internal class ArtefactSqlBuilder : ISqlQueryInfoBuilder<TableInfo>
    {
        #region Constants

        /// <summary>
        ///     The SQL query format to retrieve artefacts.
        /// </summary>
        private const string SqlQueryFormat =
            "SELECT T.{0} as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE FROM {1} T, ARTEFACT A  LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID  WHERE (T.{0} = A.ART_ID) ";

        /// <summary>
        ///     The SQL query format to retrieve the latest versions of artefact.
        /// </summary>
        private const string SqlLatestQueryFormat =
            " SELECT T.{0} as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE FROM   {1} T   INNER JOIN ARTEFACT A ON T.{0} = A.ART_ID  INNER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID   where  (select count(*)  from artefact a2   inner join {1} t2 on a2.art_id = t2.{0}   WHERE a2.id=a.id and a2.agency=a.agency and a2.version > a.version) = 0 ";

        #endregion

        #region Fields

        /// <summary>
        /// The _order by.
        /// </summary>
        private readonly string _orderBy;

        /// <summary>
        /// The query format.
        /// </summary>
        private readonly string _queryFormat = SqlQueryFormat;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ArtefactSqlBuilder"/> class.
        /// </summary>
        /// <param name="orderBy">
        /// The order by.
        /// </param>
        /// <param name="versionQueryType">
        /// The version Query Type.
        /// </param>
        public ArtefactSqlBuilder(string orderBy = null, VersionQueryType versionQueryType = VersionQueryType.All)
        {
            this._orderBy = orderBy;
            switch (versionQueryType)
            {
                case VersionQueryType.All:
                    this._queryFormat = SqlQueryFormat;
                    break;
                case VersionQueryType.Latest:
                    this._queryFormat = SqlLatestQueryFormat;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("versionQueryType");
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Builds an <see cref="SqlQueryInfo"/> from the specified <paramref name="tableInfo"/>
        /// </summary>
        /// <param name="tableInfo">
        /// An Object to build the output object from
        /// </param>
        /// <returns>
        /// an <see cref="SqlQueryInfo"/> build from the specified <paramref name="tableInfo"/>
        /// </returns>
        public SqlQueryInfo Build(TableInfo tableInfo)
        {
            string queryFormat = string.Format(CultureInfo.InvariantCulture, this._queryFormat, tableInfo.PrimaryKey, tableInfo.Table);
            var queryInfo = new SqlQueryInfo { QueryFormat = queryFormat, OrderBy = this._orderBy, WhereStatus = WhereState.And };
            return queryInfo;
        }

        #endregion
    }
}