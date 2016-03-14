// -----------------------------------------------------------------------
// <copyright file="SdmxStructureFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;

    /// <summary>
    /// SdmxStructureFormat class
    /// </summary>
    public class SdmxStructureFormat : IStructureFormat
    {
        /// <summary>
        /// The _structure format
        /// </summary>
        private readonly StructureOutputFormat _structureFormat;

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureFormat"/> class.
        /// </summary>
        /// <param name="structureFormat">The structure format.</param>
        /// <exception cref="ArgumentException">STRUCTURE_OUTPUT_FORMAT can not be null</exception>
        public SdmxStructureFormat(StructureOutputFormat structureFormat)
        {
            if (structureFormat == null)
            {
                throw new ArgumentException("STRUCTURE_OUTPUT_FORMAT can not be null");
            }

            this._structureFormat = structureFormat;
        }

        /// <summary>
        /// Gets a string representation of the format, that can be used for auditing and debugging purposes.
        /// <p />
        /// This is expected to return a not null response.
        /// </summary>
        public string FormatAsString
        {
            get
            {
                return this.ToString();
            }
        }

        /// <summary>
        /// Gets the SDMX Structure Output Type that this interface is describing.
        /// If this is not describing an SDMX message then this will return null and the implementation class will be expected
        /// to expose additional methods
        /// to describe the output format
        /// </summary>
        public StructureOutputFormat SdmxOutputFormat
        {
            get
            {
                return this._structureFormat;
            }
        }

        /// <summary>
        /// Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return this._structureFormat.EnumType.ToString();
        }
    }
}