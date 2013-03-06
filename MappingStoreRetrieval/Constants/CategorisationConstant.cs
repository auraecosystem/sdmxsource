// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CategorisationConstant.cs" company="Eurostat">
//   Date Created : 2013-02-14
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The categorisation constant.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Constants
{
    using Estat.Sri.MappingStoreRetrieval.Model;

    /// <summary>
    ///     The categorisation constant.
    /// </summary>
    internal static class CategorisationConstant
    {
        #region Constants

        /// <summary>
        ///     The default Categorisation agency
        /// </summary>
        public const string CategorisationAgency = "ESTAT";

        /// <summary>
        ///     The categorisation query format.
        /// </summary>
        public const string CategorisationQueryFormat =
            "SELECT cs.ART_ID as CSSYSID, T.ID AS DFID, T.AGENCY AS DFAGENCY, T.VERSION AS DFVER, ci.ID AS CATEGORYID, cs.ID AS CSID, cs.AGENCY AS CSAGENCY, cs.VERSION AS CSVER FROM ARTEFACT T INNER JOIN DATAFLOW_CATEGORY dc ON T.ART_ID=dc.DF_ID INNER JOIN CATEGORY c ON dc.CAT_ID = c.CAT_ID INNER JOIN ARTEFACT cs ON c.CAT_SCH_ID = cs.ART_ID INNER JOIN ITEM ci ON c.CAT_ID = ci.ITEM_ID INNER JOIN DATAFLOW df ON T.ART_ID = df.DF_ID WHERE df.PRODUCTION = 1 ";

        /// <summary>
        ///     The default Categorisation version
        /// </summary>
        public const string CategorisationVersion = "1.0";

        /// <summary>
        ///     The CategoryScheme specific table alias to used with <see cref="CategorisationQueryFormat" />
        /// </summary>
        public const string CategorySchemeTableAlias = "cs";

        /// <summary>
        ///     The Dataflow specific table alias  to used with <see cref="CategorisationQueryFormat" />
        /// </summary>
        public const string DataflowTableAlias = "T";

        /// <summary>
        ///     The  order by.
        /// </summary>
        public const string OrderBy = " ORDER BY dc.DC_ORDER ASC";

        #endregion

        #region Static Fields

        /// <summary>
        ///     The query info for categorisation
        /// </summary>
        private static readonly SqlQueryInfo _queryInfo = new SqlQueryInfo { OrderBy = OrderBy, QueryFormat = CategorisationQueryFormat };

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the query info.
        /// </summary>
        public static SqlQueryInfo QueryInfo
        {
            get
            {
                return _queryInfo;
            }
        }

        #endregion
    }
}