// -----------------------------------------------------------------------
// <copyright file="Structure.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message
{
    using System.Xml;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The structure.
    /// </summary>
    public partial class Structure
    {
        /// <summary>
        ///     Gets or sets the footer.
        /// </summary>
        public Footer.Footer Footer
        {
            get
            {
                return this.ContentField.Footer;
            }

            set
            {
                this.ContentField.Footer = value;
            }
        }

        /// <summary>
        ///     Gets or sets the header.
        /// </summary>
        public StructureHeaderType Header
        {
            get
            {
                return this.ContentField.Header;
            }

            set
            {
                this.ContentField.Header = value;
            }
        }

        /// <summary>
        ///     Gets or sets the structures.
        /// </summary>
        public StructuresType Structures
        {
            get
            {
                return this.ContentField.Structures;
            }

            set
            {
                this.ContentField.Structures = value;
            }
        }

        /// <summary>
        ///     Load error message to a LINQ2XSD <see cref="Structure" /> object
        /// </summary>
        /// <param name="xmlFile">The input file</param>
        /// <returns>a LINQ2XSD <see cref="Structure" /> object</returns>
        public static Structure Load(XmlReader xmlFile)
        {
            return XTypedServices.Load<Structure, StructureType>(xmlFile, LinqToXsdTypeManager.Instance);
        }
    }
}