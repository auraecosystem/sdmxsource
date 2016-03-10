// -----------------------------------------------------------------------
// <copyright file="RepresentationType.cs" company="EUROSTAT">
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
    ///     <para>
    ///         RepresentationType is an abstract type that defines a representation. Because the type of item schemes that are
    ///         allowed as the an enumeration vary based on the object in which this is defined, this type is abstract to force
    ///         that The enumeration reference be restricted to the proper type of item scheme reference.
    ///     </para>
    ///     <para>
    ///         Regular expression: (TextFormat | (Enumeration, EnumerationFormat?))
    ///     </para>
    /// </summary>
    public abstract partial class RepresentationType
    {
        /// <summary>
        ///     The reference element name
        /// </summary>
        private static readonly XName _referenceName = XName.Get(
            "Enumeration", 
            "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure");

        /// <summary>
        ///     Gets the codelist enumeration.
        /// </summary>
        public CodelistReferenceType CodelistEnumeration
        {
            get
            {
                return this.GetTypedEnumeration<CodelistReferenceType>();
            }
        }

        /// <summary>
        ///     Gets the concept scheme enumeration.
        /// </summary>
        public ConceptSchemeReferenceType ConceptSchemeEnumeration
        {
            get
            {
                return this.GetTypedEnumeration<ConceptSchemeReferenceType>();
            }
        }

        /// <summary>
        ///     Add new <see cref="TextFormatType" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="TextFormatType" />.
        /// </returns>
        public virtual TextFormatType AddNewTextFormatType()
        {
            var basicComponentTextFormatType = new BasicComponentTextFormatType();
            this.TextFormat = basicComponentTextFormatType;
            return basicComponentTextFormatType;
        }

        /// <summary>
        ///     <para>
        ///         Enumeration references an item scheme that enumerates the allowable values for this representation.
        ///     </para>
        ///     <para>
        ///         Occurrence: required
        ///     </para>
        ///     <para>
        ///         Setter: Appends
        ///     </para>
        ///     <para>
        ///         Regular expression: (TextFormat | (Enumeration, EnumerationFormat?))
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of the return value
        /// </typeparam>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetTypedEnumeration<T>() where T : ItemSchemeReferenceBaseType
        {
            XElement x = this.GetElement(_referenceName);
            return XTypedServices.ToXTypedElement<T>(x, LinqToXsdTypeManager.Instance);
        }

        /// <summary>
        ///     <para>
        ///         Enumeration references an item scheme that enumerates the allowable values for this representation.
        ///     </para>
        ///     <para>
        ///         Occurrence: required
        ///     </para>
        ///     <para>
        ///         Setter: Appends
        ///     </para>
        ///     <para>
        ///         Regular expression: (TextFormat | (Enumeration, EnumerationFormat?))
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of value
        /// </typeparam>
        /// <param name="value">
        ///     The value.
        /// </param>
        public void SetTypedEnumeration<T>(T value) where T : ItemSchemeReferenceBaseType
        {
            this.SetElement(_referenceName, value);
        }
    }
}