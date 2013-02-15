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
    using System.Globalization;

    using Estat.Sri.MappingStoreRetrieval.Model;

    /// <summary>
    ///     The artefact SQL builder.
    /// </summary>
    internal class ArtefactSqlBuilder : ISqlQueryInfoBuilder<TableInfo>
    {
        #region Constants

        /// <summary>
        ///     The SQL query format.
        /// </summary>
        private const string SqlQueryFormat =
            "SELECT T.{0} as SYSID, A.ID,  A.AGENCY, A.VERSION, A.VALID_FROM, A.VALID_TO, A.IS_FINAL, LN.TEXT, LN.LANGUAGE, LN.TYPE FROM {1} T, ARTEFACT A  LEFT OUTER JOIN LOCALISED_STRING LN ON LN.ART_ID = A.ART_ID  WHERE (T.{0} = A.ART_ID) ";

        #endregion

        #region Fields

        /// <summary>
        /// The _order by.
        /// </summary>
        private readonly string _orderBy;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ArtefactSqlBuilder"/> class.
        /// </summary>
        public ArtefactSqlBuilder()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArtefactSqlBuilder"/> class.
        /// </summary>
        /// <param name="orderBy">
        /// The order by.
        /// </param>
        public ArtefactSqlBuilder(string orderBy)
        {
            this._orderBy = orderBy;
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
            string queryFormat = string.Format(CultureInfo.InvariantCulture, SqlQueryFormat, tableInfo.PrimaryKey, tableInfo.Table);
            var queryInfo = new SqlQueryInfo { QueryFormat = queryFormat, OrderBy = this._orderBy };
            return queryInfo;
        }

        #endregion
    }
}