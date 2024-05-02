// -----------------------------------------------------------------------
// <copyright file="ValueItemObjectCore.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Valuelist
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Diff;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Util;

    public class ValueItemObjectCore : AnnotableCore, IValueItemObject
    {
        private static readonly long serialVersionUID = 1L;
        private string _id;
        private IList<ITextTypeWrapper> _name = new List<ITextTypeWrapper>();
        private IList<ITextTypeWrapper> _description = new List<ITextTypeWrapper>();
        private int _position;

        public ValueItemObjectCore(IValueItemMutableObject sdmxObject, IValueListObject parent, int poistion)
                : base(sdmxObject, parent)
        {
            this._id = sdmxObject.Id;
            this._position = poistion;
            if (sdmxObject.Names != null)
            {
                foreach (ITextTypeWrapperMutableObject mutable in sdmxObject.Names)
                {
                    if (ObjectUtil.ValidString(mutable.Value))
                    {
                        _name.Add(new TextTypeWrapperImpl(mutable.Locale, mutable.Value, this));
                    }
                }
            }
            if (sdmxObject.Descriptions != null)
            {
                foreach (ITextTypeWrapperMutableObject mutable in sdmxObject.Descriptions)
                {
                    if (ObjectUtil.ValidString(mutable.Value))
                    {
                        _description.Add(new TextTypeWrapperImpl(mutable.Locale, mutable.Value, this));
                    }
                }
            }
            Validate();
        }

        public string ParentCode => null;

        public int Position => _position;

        public string Id => _id;

        public IList<ITextTypeWrapper> Names => GetNames();

        public IList<ITextTypeWrapper> Descriptions => GetDescriptions();

        public string Name
        {
            get
            {
                ITextTypeWrapper ttw = TextTypeUtil.GetDefaultLocale(_name);
                return ttw?.Value;
            }
        }

        public string Description
        {
            get
            {
                ITextTypeWrapper ttw = TextTypeUtil.GetDefaultLocale(_description);
                return ttw?.Value;
            }
        }

        public string Key => _id;

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (_id == null)
            {
                string errorMsg = "Value Item missing id";
                throw new SdmxSemmanticException(errorMsg);
            }
            if (!ObjectUtil.ValidCollection(_name))
            {
                throw new SdmxSemmanticException("Value Item missing name");
            }
            this._name = new ReadOnlyCollection<ITextTypeWrapper>(_name);
            this._description = new ReadOnlyCollection<ITextTypeWrapper>(_description);

        }

        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject is IValueItemObject)
            {
                //If the user has choosen not to include readonly properties, then ignore the name and description
                IValueItemObject that = (IValueItemObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(_id, that.Id, "Id", diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(_name, that.Names, includeFinalProperties, "Name", diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(_description, that.Descriptions, includeFinalProperties, "Description", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(sdmxObject, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        public string GetName(string locale)
        {
            foreach (TextTypeWrapperImpl name in this._name)
            {
                if (name.Locale.Equals(locale))
                {
                    return name.Value;
                }
            }
            return null;
        }

        public IList<ITextTypeWrapper> GetDescriptions()
        {
            return GetDescriptions(false);
        }

        public IList<ITextTypeWrapper> GetNames()
        {
            return GetNames(false);
        }

        public IList<ITextTypeWrapper> GetNames(bool disableLocaleFilter)
        {
            IList<ITextTypeWrapper> copy = new List<ITextTypeWrapper>(_name);
            if (disableLocaleFilter)
            {
                return copy;
            }

            return TextTypeUtil.OptionalFilterOnTextType((List<ITextTypeWrapper>)copy);
        }

        public IList<ITextTypeWrapper> GetDescriptions(bool disableLocaleFilter)
        {
            IList<ITextTypeWrapper> copy = new List<ITextTypeWrapper>(_description);
            if (disableLocaleFilter)
            {
                return copy;
            }
            return TextTypeUtil.OptionalFilterOnTextType((List<ITextTypeWrapper>)copy);
        }
    }
}