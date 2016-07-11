// -----------------------------------------------------------------------
// <copyright file="SdmxStructureFormat.cs" company="EUROSTAT">
//   Date Created : 2013-03-20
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model
{
    using System;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Translator;
    /// <summary>
    ///     SdmxStructureFormat class
    /// </summary>
    public class SdmxStructureJsonFormat : SdmxStructureFormat
    {
        #region Internal fields
        /// <summary>
        ///     The _structure format
        /// </summary>
        private readonly StructureOutputFormat _structureFormat;
        /// <summary>
        /// 
        /// </summary>
        private readonly Encoding _encoding;

        /// <summary>
        /// 
        /// </summary>
        private readonly ITranslator _translator;

        /// <summary>
        /// 
        /// </summary>
        private readonly SdmxStructureEnumType _requestedStructureType;
        #endregion

        #region Constructors
        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureFormat" /> class.
        /// </summary>
        /// <param name="structureFormat">The structure format.</param>
        /// <param name="encoding">The structure format.</param>
        /// <param name="requestStructureType">The requested Structure Type.</param>
        /// <param name="translator">The structure format.</param>
        /// <exception cref="ArgumentException">STRUCTURE_OUTPUT_FORMAT can not be null</exception>
        public SdmxStructureJsonFormat(StructureOutputFormat structureFormat, SdmxStructureEnumType requestedStructureType, Encoding encoding, ITranslator translator)
            : base(structureFormat)
        {
            if (encoding == null)
                throw new ArgumentNullException("encoding");

            if (translator == null)
                throw new ArgumentNullException("translator");

            this._requestedStructureType = requestedStructureType;
            this._encoding = encoding;
            this._translator = translator;
        }
        #endregion


        #region Properties
        /// <summary>
        /// 
        /// </summary>
        public SdmxStructureEnumType RequestedStructureType
        {
            get
            {
                return this._requestedStructureType;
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
        public ITranslator Translator
        {
            get
            {
                return this._translator;
            }
        }
        #endregion

    }
}