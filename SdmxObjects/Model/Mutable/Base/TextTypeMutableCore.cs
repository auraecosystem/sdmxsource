// -----------------------------------------------------------------------
// <copyright file="TextTypeMutableCore.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Mutable.Base
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    public class TextTypeMutableCore : MutableCore, ITextTypeMutableObject
    {
        private IList<ITextTypeWrapperMutableObject> text;
        private ISet<string> locales = new HashSet<string>();

        public TextTypeMutableCore() : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TextTypeContainer))
        {
        }

        //NOTE SDMXSOURCE_SDMXCORE CHANGE: parent not used
        public TextTypeMutableCore(ITextTypeObject createdFrom, IMutableObject parent) : base(createdFrom)
        {
            this.text = new List<ITextTypeWrapperMutableObject>();
            foreach (ITextTypeWrapper ttWrapper in createdFrom.Text)
            {
                this.text.Add(new TextTypeWrapperMutableCore(ttWrapper.Locale, ttWrapper.Value));
            }
        }
      
        public IList<ITextTypeWrapperMutableObject> Text => this.text;
       
        public void SetText(IList<ITextTypeWrapperMutableObject> text)
        {
            this.text = text;
            locales = new HashSet<string>();
            if (text != null)
            {
                foreach (ITextTypeWrapperMutableObject tt in text)
                {
                    locales.Add(tt.Locale);
                }
            }
        }

        public void AddText(ITextTypeWrapperMutableObject text)
        {
            if (this.text == null)
            {
                this.text = new List<ITextTypeWrapperMutableObject>();
            }
            if (locales.Contains(text.Locale))
            {
                foreach (ITextTypeWrapperMutableObject tt in this.text)
                {
                    if (tt.Locale.Equals(text.Locale))
                    {
                        tt.Value = text.Value;
                    }
                }
            }
            locales.Add(text.Locale);
            this.text.Add(text);
        }
    }
}