// -----------------------------------------------------------------------
// <copyright file="OnPair.cs" company="Eurostat">
//   Date Created : 2013-02-26
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Model
{
    /// <summary>
    /// The join on pair.
    /// </summary>
    internal class OnPair
    {
        /// <summary>
        /// Gets the field.
        /// </summary>
        public string KeyField { get; private set; }


        public string JoinedKeyField { get; private set; }

        /// <summary>
        /// Gets the join info.
        /// </summary>
        public JoinInfo JoinInfo { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OnPair"/> class. 
        /// </summary>
        /// <param name="keyField">
        /// The field.
        /// </param>
        /// <param name="joinInfo">
        /// The join Info.
        /// </param>
        public OnPair(string keyField, string joinedKeyField, JoinInfo joinInfo)
        {
            this.KeyField = keyField;
            JoinedKeyField = joinedKeyField;
            this.JoinInfo = joinInfo;
        }
    }
}