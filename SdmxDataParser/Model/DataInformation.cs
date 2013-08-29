// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataInformation.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

using System.Linq;
using System.Text;

using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Model.Data;

namespace Estat.Sri.SdmxDataParser.Model
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// TODO
    /// </summary>
    [Serializable]
    public class DataInformation
    {
        #region Fields

        private int _groups = 0;
	    private int _keys = 0;
	    private int _observations = 0;

        #endregion


        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataInformation"/> class.
        /// </summary>
        /// <param name="dre">
        /// The data reader engine
        /// </param>
        public DataInformation(IDataReaderEngine dre)
        {
		    if (dre == null) {
                throw new ArgumentException("No DataReaderEngine specified.");
		    }
		
		    dre.Reset();
		    ISet<string> keySet = new HashSet<string>();
		    ISet<string> groupSet = new HashSet<string>();
		
		    while(dre.MoveNextKeyable()) 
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

			    while(dre.MoveNextObservation()) {
				    this._observations++;
			    }
		    }

            this._keys = keySet.Count;
            this._groups = groupSet.Count;
	    }

        #endregion


        #region Public Properties
        
        /// <summary>
        /// Return the number of serie's keys
        /// </summary>
        public int NumberOfSeriesKeys 
        {
            get
            {
                return this._keys;
            }
	    }

        /// <summary>
        /// Return the number of groups
        /// </summary>
	    public int Groups
        {
            get
            {
                return this._groups;
            }
	    }

        /// <summary>
        /// Return the number of observations
        /// </summary>
	    public int NumberOfObservations 
        {
            get
            {
                return this._observations;
            }
        }

        #endregion

    }
}
