// -----------------------------------------------------------------------
// <copyright file="StructureUsageType.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of Org.Sdmx.Resources.SdmxMl.Schemas.V21.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with Org.Sdmx.Resources.SdmxMl.Schemas.V21.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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