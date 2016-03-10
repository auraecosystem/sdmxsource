// -----------------------------------------------------------------------
// <copyright file="StructureUsageType.cs" company="EUROSTAT">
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
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The structure usage type.
    /// </summary>
    public partial class StructureUsageType
    {
        /// <summary>
        ///     Gets the Structure
        ///     <para>
        ///         Structure references the structure (data structure or metadata structure definition) which the structure usage
        ///         is based upon. Implementations will have to refine the type to use a concrete structure reference (i.e. either
        ///         a data structure or metadata structure definition reference).
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of the return value
        /// </typeparam>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetStructure<T>() where T : StructureReferenceBaseType
        {
            XElement x =
                this.GetElement(XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"));
            return XTypedServices.ToXTypedElement<T>(x, LinqToXsdTypeManager.Instance);
        }

        /// <summary>
        ///     Sets the Structure
        ///     <para>
        ///         Structure references the structure (data structure or metadata structure definition) which the structure usage
        ///         is based upon. Implementations will have to refine the type to use a concrete structure reference (i.e. either
        ///         a data structure or metadata structure definition reference).
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of <paramref name="value" />
        /// </typeparam>
        /// <param name="value">
        ///     The value.
        /// </param>
        public void SetStructure<T>(T value) where T : StructureReferenceBaseType
        {
            this.SetElement(
                XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"), 
                value);
        }
    }
}