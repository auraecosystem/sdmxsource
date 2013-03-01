// -----------------------------------------------------------------------
// <copyright file="JoinInfo.cs" company="Eurostat">
//   Date Created : 2013-02-26
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Model
{
    using System.Collections.Generic;

    internal class JoinInfo
    {
        private readonly IList<OnPair> _constraints;

        public string Table { get; private set; }

        public IList<OnPair> Constraints
        {
            get
            {
                return this._constraints;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public JoinInfo(string table, params OnPair[] constraints)
        {
            this._constraints = constraints ?? new OnPair[0];
            this.Table = table;
        }
    }
}