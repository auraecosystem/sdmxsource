// -----------------------------------------------------------------------
// <copyright file="ComponentType.cs" company="EUROSTAT">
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

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The component type.
    /// </summary>
    public partial class ComponentType
    {
        /// <summary>
        ///     The reference element name
        /// </summary>
        private static readonly XName _referenceName = XName.Get(
            "LocalRepresentation", 
            "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure");

        /// <summary>
        ///     <para>
        ///         Gets the LocalRepresentation references item schemes that may be used to create the representation of a
        ///         component. The type of this must be refined such that a concrete item scheme reference is used.
        ///     </para>
        ///     <para>
        ///         Occurrence: optional
        ///     </para>
        ///     <para>
        ///         Regular expression: (Annotations?, ConceptIdentity?, LocalRepresentation?)
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of the return value
        /// </typeparam>
        /// <returns>
        ///     The <see cref="T" />.
        /// </returns>
        public T GetTypedLocalRepresentation<T>() where T : RepresentationType
        {
            XElement x = this.GetElement(_referenceName);
            return XTypedServices.ToXTypedElement<T>(x, LinqToXsdTypeManager.Instance);
        }

        /// <summary>
        ///     <para>
        ///         Sets the LocalRepresentation references item schemes that may be used to create the representation of a
        ///         component. The type of this must be refined such that a concrete item scheme reference is used.
        ///     </para>
        ///     <para>
        ///         Occurrence: optional
        ///     </para>
        ///     <para>
        ///         Regular expression: (Annotations?, ConceptIdentity?, LocalRepresentation?)
        ///     </para>
        /// </summary>
        /// <typeparam name="T">
        ///     The type of <paramref name="value" />
        /// </typeparam>
        /// <param name="value">
        ///     The value.
        /// </param>
        public void SetTypedLocalRepresentation<T>(T value) where T : RepresentationType
        {
            this.SetElement(_referenceName, value);
        }
    }
}