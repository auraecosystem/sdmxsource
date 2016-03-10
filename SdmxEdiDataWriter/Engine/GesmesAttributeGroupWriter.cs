// -----------------------------------------------------------------------
// <copyright file="GesmesAttributeGroupWriter.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxEdiDataWriter.Engine
{
    using System.IO;
    using System.Text;

    using Estat.Sri.SdmxEdiDataWriter.Model;

    /// <summary>
    ///     A binary writer for <see cref="GesmesAttributeGroup" />
    /// </summary>
    internal class GesmesAttributeGroupWriter : BinaryWriter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="GesmesAttributeGroupWriter" /> class.
        /// </summary>
        /// <param name="output">
        ///     The output.
        /// </param>
        public GesmesAttributeGroupWriter(Stream output)
            : base(output, Encoding.UTF8)
        {
        }

        /// <summary>
        ///     Write the specified <paramref name="gesmesAttributeGroup" /> to output
        /// </summary>
        /// <param name="gesmesAttributeGroup">
        ///     The GESMES attribute group that contains a single ARR and all of it's attributes
        /// </param>
        public void Write(GesmesAttributeGroup gesmesAttributeGroup)
        {
            int length = gesmesAttributeGroup.DimensionValues.Length;
            this.Write(length);
            for (int i = 0; i < length; i++)
            {
                this.Write(gesmesAttributeGroup.DimensionValues[i]);
            }

            this.Write(gesmesAttributeGroup.AttributeValues.Count);
            for (int i = 0; i < gesmesAttributeGroup.AttributeValues.Count; i++)
            {
                this.Write(gesmesAttributeGroup.AttributeValues[i].Key);
                this.Write(gesmesAttributeGroup.AttributeValues[i].Value ?? string.Empty);
            }
        }
    }
}