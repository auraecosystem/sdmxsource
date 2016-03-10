// -----------------------------------------------------------------------
// <copyright file="ItemAssociation.cs" company="EUROSTAT">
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
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;

    /// <summary>
    /// The Item association class
    /// </summary>
    /// <seealso cref="Xml.Schema.Linq.XTypedElement" />
    public abstract partial class ItemAssociation
    {
        /// <summary>
        ///     Gets the typed source.
        /// </summary>
        /// <typeparam name="T">The <see cref="ItemSchemeReferenceBaseType" /> based type.</typeparam>
        /// <returns>he <see cref="ItemSchemeReferenceBaseType" /> based instance.</returns>
        public T GetTypedSource<T>() where T : LocalItemReferenceType
        {
            return this.ContentField.GetTypedSource<T>();
        }

        /// <summary>
        ///     Gets the typed source.
        /// </summary>
        /// <typeparam name="T">The <see cref="ItemSchemeReferenceBaseType" /> based type.</typeparam>
        /// <returns>he <see cref="ItemSchemeReferenceBaseType" /> based instance.</returns>
        public T GetTypedTarget<T>() where T : LocalItemReferenceType
        {
            return this.ContentField.GetTypedTarget<T>();
        }
    }
}