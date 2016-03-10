// -----------------------------------------------------------------------
// <copyright file="ItemSchemeMapType.cs" company="EUROSTAT">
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
    ///         ItemSchemeMapType is an abstract base type which forms the basis for mapping items between item schemes of the
    ///         same type.
    ///     </para>
    ///     <para>
    ///         Regular expression: (Annotations?, Name+, Description*, Source, Target, (ItemAssociation)+)
    ///     </para>
    /// </summary>
    public abstract partial class ItemSchemeMapType
    {
        /// <summary>
        ///     The _source
        /// </summary>
        private static readonly XName _source = XName.Get(
            "Source", 
            "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure");

        /// <summary>
        ///     The _target
        /// </summary>
        private static readonly XName _target = XName.Get(
            "Target", 
            "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure");

        /// <summary>
        ///     Gets the typed source.
        /// </summary>
        /// <typeparam name="T">The <see cref="ItemSchemeReferenceBaseType" /> based type.</typeparam>
        /// <returns>he <see cref="ItemSchemeReferenceBaseType" /> based instance.</returns>
        public T GetTypedSource<T>() where T : ItemSchemeReferenceBaseType
        {
            XElement x = this.GetElement(_source);
            return XTypedServices.ToXTypedElement<T>(x, LinqToXsdTypeManager.Instance);
        }

        /// <summary>
        ///     Gets the typed source.
        /// </summary>
        /// <typeparam name="T">The <see cref="ItemSchemeReferenceBaseType" /> based type.</typeparam>
        /// <returns>he <see cref="ItemSchemeReferenceBaseType" /> based instance.</returns>
        public T GetTypedTarget<T>() where T : ItemSchemeReferenceBaseType
        {
            XElement x = this.GetElement(_target);
            return XTypedServices.ToXTypedElement<T>(x, LinqToXsdTypeManager.Instance);
        }
    }
}