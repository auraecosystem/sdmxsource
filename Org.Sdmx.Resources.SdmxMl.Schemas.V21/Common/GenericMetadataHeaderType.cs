// -----------------------------------------------------------------------
// <copyright file="GenericMetadataHeaderType.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;

    using Xml.Schema.Linq;

    /// <summary>
    /// The base header type class
    /// </summary>
    /// <seealso cref="Xml.Schema.Linq.XTypedElement" />
    public partial class BaseHeaderType
    {
        /// <summary>
        ///     The reference element name
        /// </summary>
        private static readonly XName _referenceName = XName.Get("Ref", string.Empty);

        /// <summary>
        /// <para>
        /// Set the Reference. Ref is used to provide a complete set of reference fields. Derived reference types will
        /// restrict the RefType so that the content of the Ref element requires exactly what is needed for a complete
        /// reference.
        /// </para>
        /// <para>
        /// Occurrence: required
        /// </para>
        /// <para>
        /// Setter: Appends
        /// </para>
        /// <para>
        /// Regular expression: ((@Ref, URN?)|URN)
        /// </para>
        /// </summary>
        /// <typeparam name="T">The type of <see cref="RefBaseType" /></typeparam>
        /// <returns>
        /// The <paramref name="value" />
        /// </returns>
        public IList<T> GetTypedRef<T>() where T : PayloadStructureType
        {
            return new XTypedList<T>(
                this, 
                LinqToXsdTypeManager.Instance, 
                XName.Get("Structure", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/message"));
        }
    }
}