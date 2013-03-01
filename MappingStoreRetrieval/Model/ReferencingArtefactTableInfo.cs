// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReferencingArtefactTableIno.cs" company="Eurostat">
//   Date Created : 2013-02-26
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The referencing artefact table info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// The referencing artefact table info.
    /// </summary>
    internal class ReferencingArtefactTableInfo : TableInfo
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReferencingArtefactTableInfo"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="info"/> is null
        /// </exception>
        public ReferencingArtefactTableInfo(TableInfo info)
        {
            if (info == null)
            {
                throw new ArgumentNullException("info");
            }

            this.Table = info.Table;
            this.PrimaryKey = info.PrimaryKey;
        }

        #region Public Properties

        /// <summary>
        /// Gets or sets the referencing column.
        /// </summary>
        public string ReferencingColumn { get; set; }

        /// <summary>
        /// Gets or sets the referencing table.
        /// </summary>
        public ItemTableInfo ReferencingTable { get; set; }

        /// <summary>
        /// Gets or sets additional inner joins between tables.
        /// </summary>
        public string InnerJoins { get; set; }

        #endregion
    }
}