// -----------------------------------------------------------------------
// <copyright file="DataInformation.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Model
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion

    /// <summary>
    ///     The Data Information model.
    /// </summary>
    [Serializable]
    public class DataInformation
    {
        /// <summary>
        ///     The _groups
        /// </summary>
        private readonly int _groups;

        /// <summary>
        ///     The _keys
        /// </summary>
        private readonly int _keys;

        /// <summary>
        ///     The _observations
        /// </summary>
        private readonly int _observations;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataInformation" /> class.
        /// </summary>
        /// <param name="dre">
        ///     The data reader engine
        /// </param>
        public DataInformation(IDataReaderEngine dre)
        {
            if (dre == null)
            {
                throw new ArgumentException("No DataReaderEngine specified.");
            }

            dre.Reset();
            ISet<string> keySet = new HashSet<string>();
            ISet<string> groupSet = new HashSet<string>();

            while (dre.MoveNextKeyable())
            {
                IKeyable currentKey = dre.CurrentKey;

                if (currentKey.Series)
                {
                    keySet.Add(currentKey.ShortCode);
                }
                else
                {
                    groupSet.Add(currentKey.ShortCode);
                }

                while (dre.MoveNextObservation())
                {
                    this._observations++;
                }
            }

            this._keys = keySet.Count;
            this._groups = groupSet.Count;
        }

        /// <summary>
        ///     Gets the number of groups
        /// </summary>
        public int Groups
        {
            get
            {
                return this._groups;
            }
        }

        /// <summary>
        ///     Gets the number of observations
        /// </summary>
        public int NumberOfObservations
        {
            get
            {
                return this._observations;
            }
        }

        /// <summary>
        ///     Gets the number of series keys
        /// </summary>
        public int NumberOfSeriesKeys
        {
            get
            {
                return this._keys;
            }
        }
    }
}