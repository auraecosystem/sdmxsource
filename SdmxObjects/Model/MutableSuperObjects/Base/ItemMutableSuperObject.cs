// -----------------------------------------------------------------------
// <copyright file="ItemMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;

    /// <summary>
    /// ItemMutableSuperObject class
    /// </summary>
    /// <typeparam name="T">The generic type</typeparam>
    /// <typeparam name="TV">The TV type</typeparam>
    public abstract class ItemMutableSuperObject<T, TV> : NameableMutableSuperObject
        where T : IMaintainableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMutableSuperObject{T, TV}" /> class.
        /// </summary>
        /// <param name="itemScheme">The item scheme.</param>
        /// <param name="item">The item.</param>
        public ItemMutableSuperObject(
            T itemScheme, Sdmxsource.Sdmx.Api.Model.SuperObjects.Base.IItemSuperObject<TV> item)
            : base(item)
        {
            ItemScheme = itemScheme;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMutableSuperObject{T, TV}" /> class.
        /// </summary>
        public ItemMutableSuperObject()
        {
        }

        /// <summary>
        ///     Gets or sets the item scheme.
        /// </summary>
        /// <value>
        ///     The item scheme.
        /// </value>
        public T ItemScheme { get; set; }
    }
}