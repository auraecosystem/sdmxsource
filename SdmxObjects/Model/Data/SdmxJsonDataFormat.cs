// -----------------------------------------------------------------------
// <copyright file="SdmxDataFormatCore.cs" company="EUROSTAT">
//   Date Created : 2013-03-14
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    /// <summary>
    ///     The SDMX json data format.
    /// </summary>
    public class SdmxJsonDataFormat : SdmxDataFormatCore
    {
        /// <summary>
        /// 
        /// </summary>
        private readonly ISdmxSuperObjectRetrievalManager _sdmxSuperObjectRetrievalManager;

        /// <summary>
        /// 
        /// </summary>
        private Encoding _encoding;

        /// <summary>
        /// 
        /// </summary>
        private IList<CultureInfo> _preferedLanguages;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDataFormatCore" /> class.
        /// </summary>
        /// <param name="sdmxSuperObjectRetrievalManager"></param>
        /// <param name="dataType">Type of the data.</param>
        /// <param name="encoding">Encoding of the data.</param>
        /// <param name="preferedLanguages">A list of <c>CultureInfo</c>.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException">Encoding can not be null for SdmxJsonDataFormat.</exception>
        /// <exception cref="ArgumentException">Languages can not be null for SdmxJsonDataFormat.</exception>
        public SdmxJsonDataFormat(ISdmxSuperObjectRetrievalManager sdmxSuperObjectRetrievalManager, DataType dataType, Encoding encoding, IList<CultureInfo> preferedLanguages)
            : base(dataType)
        {
            if (sdmxSuperObjectRetrievalManager == null)
            {
                throw new ArgumentNullException("sdmxSuperObjectRetrievalManager");
            }

            if (encoding == null)
            {
                throw new ArgumentNullException("encoding");
            }

            if (preferedLanguages == null)
            {
                throw new ArgumentNullException("preferedLanguages");
            }

            if (preferedLanguages.Count == 0)
            {
                throw new ArgumentException("The preferedLanguage list should contain at least the default language!", "preferedLanguages");
            }

            this._sdmxSuperObjectRetrievalManager = sdmxSuperObjectRetrievalManager;
            this._encoding = encoding;
            this._preferedLanguages = preferedLanguages;
        }

        /// <summary>
        /// 
        /// </summary>
        public ISdmxSuperObjectRetrievalManager SdmxSuperObjectRetrievalManager
        {
            get
            {
                return this._sdmxSuperObjectRetrievalManager;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                return this._encoding;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<CultureInfo> Languages
        {
            get
            {
                return this._preferedLanguages;
            }
        }
    }
}