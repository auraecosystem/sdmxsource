// -----------------------------------------------------------------------
// <copyright file="SdmxDataQueryFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;

    #endregion

    /// <summary>
    /// SdmxDataQueryFormat class
    /// </summary>
    /// <typeparam name="T">
    ///     The type of the output
    /// </typeparam>
    public class SdmxDataQueryFormat<T> : IDataQueryFormat<T>
    {
        /// <summary>
        /// The _version
        /// </summary>
        private readonly SdmxSchema _version;

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxDataQueryFormat{T}"/> class.
        /// </summary>
        /// <param name="version">The version</param>
        /// <exception cref="ArgumentNullException">the version exception</exception>
        public SdmxDataQueryFormat(SdmxSchema version)
        {
            this._version = version;

            if (version == null)
            {
                throw new ArgumentNullException("version");
            }
        }

        /// <summary>
        ///     Gets the version
        /// </summary>
        public SdmxSchema Version
        {
            get
            {
                return this._version;
            }
        }

        /// <summary>
        ///     Get the version string
        /// </summary>
        /// <returns>
        ///     The version string
        /// </returns>
        public override string ToString()
        {
            return this._version.ToString();
        }
    }
}