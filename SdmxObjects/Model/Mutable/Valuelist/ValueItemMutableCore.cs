// -----------------------------------------------------------------------
// <copyright file="ValueItemMutableCore.cs" company="EUROSTAT">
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
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    public class ValueItemMutableCore : AnnotableMutableCore, IValueItemMutableObject
    {

        private static readonly long serialVersionUID = 1L;
        private string _id;
        private IList<ITextTypeWrapperMutableObject> _names;
        private IList<ITextTypeWrapperMutableObject> _descriptions;
     
        public ValueItemMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ValueItem))
        {
        }

        public ValueItemMutableCore(IValueItemObject sdmxObject)
                : base(sdmxObject)
        {
            _id = sdmxObject.Id;
            _names = (IList<ITextTypeWrapperMutableObject>)sdmxObject.Names;
            _descriptions = (IList<ITextTypeWrapperMutableObject>)sdmxObject.Descriptions;
        }

        public IList<ITextTypeWrapperMutableObject> Names
        {
            set
            {
                if (value != null)
                {
                    _names = new List<ITextTypeWrapperMutableObject>();
                    foreach (TextTypeWrapperImpl currentTextType in value.Cast<ITextTypeWrapper>())
                    {
                        _names.Add(new TextTypeWrapperMutableCore(currentTextType));
                    }
                }
            }
            get
            {
                return _names;
            }
        }

        public IList<ITextTypeWrapperMutableObject> Descriptions
        {
            set
            {
                if (value != null)
                {
                    _descriptions = new List<ITextTypeWrapperMutableObject>();
                    foreach (ITextTypeWrapper currentTextType in value.Cast<ITextTypeWrapper>())
                    {
                        _descriptions.Add(new TextTypeWrapperMutableCore(currentTextType));
                    }
                }
            }
            get
            {
                return _descriptions;
            }
        }

        /// <summary>
        ///  Sets or Gets the Id
        /// </summary>
        public string Id
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        ///  Add Name
        /// </summary>
        /// <param name="locale"></param>
        /// <param name="value"></param>
        public void AddName(string locale, string value)
        {
            if (_names == null)
            {
                this._names = new List<ITextTypeWrapperMutableObject>();
            }
            this._names.Add(new TextTypeWrapperMutableCore(locale, value));
        }

        /// <summary>
        ///  Add Description
        /// </summary>
        /// <param name="locale"></param>
        /// <param name="value"></param>
        public void AddDescription(string locale, string value)
        {
            if (_descriptions == null)
            {
                _descriptions = new List<ITextTypeWrapperMutableObject>();
            }
            _descriptions.Add(new TextTypeWrapperMutableCore(locale, value));
        }

    }

}