// -----------------------------------------------------------------------
// <copyright file="ConceptRepresentation.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure
{
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;

    /// <summary>
    ///     <para>
    ///         ConceptRepresentation defines the core representation that are allowed for a concept. The text format allowed
    ///         for a concept is that which is allowed for any non-target object component.
    ///     </para>
    /// </summary>
    public partial class ConceptRepresentation
    {
        /// <summary>
        /// <para>
        /// Gets or sets Enumeration references an item scheme that enumerates the allowable values for this representation.
        /// </para>
        /// <para>
        /// Occurrence: required
        /// </para>
        /// <para>
        /// Setter: Appends
        /// </para>
        /// <para>
        /// Regular expression: (TextFormat | (Enumeration, EnumerationFormat?))
        /// </para>
        /// </summary>
        public new CodelistReferenceType Enumeration
        {
            get
            {
                XElement x =
                    this.GetElement(
                        XName.Get("Enumeration", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"));
                return (CodelistReferenceType)x;
            }

            set
            {
                this.SetElement(
                    XName.Get("Enumeration", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"), 
                    value);
            }
        }
    }
}