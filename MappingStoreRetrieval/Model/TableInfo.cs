// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TableInfo.cs" company="Eurostat">
//   Date Created : 2013-02-09
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The table info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Model
{
    /// <summary>
    /// The table info.
    /// </summary>
    internal class TableInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the primary key.
        /// </summary>
        public string PrimaryKey { get; set; }

        /// <summary>
        /// Gets or sets the table.
        /// </summary>
        public string Table { get; set; }

        #endregion
    }
}