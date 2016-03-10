// -----------------------------------------------------------------------
// <copyright file="GenericMetadataStructureType.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common
{
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;

    using Xml.Schema.Linq;

    /// <summary>
    /// the generic metadata structure type
    /// </summary>
    /// <seealso cref="Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.MetadataStructureType" />
    public partial class GenericMetadataStructureType
    {
        /// <summary>
        ///     Gets the type of the metadata structure reference.
        /// </summary>
        /// <value>
        ///     The type of the metadata structure reference.
        /// </value>
        public MetadataStructureReferenceType MetadataStructureReferenceType
        {
            get
            {
                var y = GetElement(XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/common"));
                return XTypedServices.ToXTypedElement<MetadataStructureReferenceType>(y, LinqToXsdTypeManager.Instance);
            }
        }
    }
}