// -----------------------------------------------------------------------
// <copyright file="ValueListMutableCore.cs" company="EUROSTAT">
//   Date Created : 2024-04-23
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Valuelist;
    public class ValueListMutableCore : MaintainableMutableCore<IValueListObject>, IValueListMutableObject
    {
        private static readonly long serialVersionUID = 1L;
        private IList<IValueItemMutableObject> _valueItems;
        private bool _partial;

        /// <summary> 
        /// Constructor from immutable instance 
        /// </summary>
        /// <param name=" sdmxObject"> 
        /// </param> 
        public ValueListMutableCore(IValueListObject sdmxObject) : base(sdmxObject)
        {
            this._partial = sdmxObject.IsPartial;
            this._valueItems = new List<IValueItemMutableObject>();
            foreach (IValueItemObject valueItem in sdmxObject.Items)
            {
                _valueItems.Add(new ValueItemMutableCore(valueItem));
            }
        }

        /// <summary> 
        /// Default constructor 
        /// </summary> 
        public ValueListMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ValueList))
        {
        }

        public bool Partial
        {
            set => _partial = value;
            get => _partial;
        }

        public IList<IValueItemMutableObject> Items
        {
            get => _valueItems;
            set => _valueItems = value;
        }

        public override IValueListObject ImmutableInstance => new ValueListObjectCore(this);

        public void AddItem(IValueItemMutableObject item)
        {
            if (_valueItems == null)
            {
                _valueItems = new List<IValueItemMutableObject>();
            }
            _valueItems.Add(item);
        }
    }
}