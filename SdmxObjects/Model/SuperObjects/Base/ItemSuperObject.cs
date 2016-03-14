// -----------------------------------------------------------------------
// <copyright file="ItemSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    /// <summary>
    ///     ItemSuperObject class
    /// </summary>
    /// <typeparam name="T">The generic type</typeparam>
    public abstract class ItemSuperObject<T> : NameableSuperObject, IItemSuperObject<T>
        where T : IMaintainableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemSuperObject{T}" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        /// <param name="itemScheme">The item scheme.</param>
        public ItemSuperObject(IItemObject identifiable, T itemScheme)
            : base(identifiable)
        {
            ItemScheme = itemScheme;
        }

        /// <summary>
        /// Gets the Item Scheme that this item lives inside
        /// </summary>
        public T ItemScheme { get; private set; }
    }
}