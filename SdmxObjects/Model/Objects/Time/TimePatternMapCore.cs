// -----------------------------------------------------------------------
// <copyright file="TimePatternMapCore.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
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
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
using Org.Sdmxsource.Util.Object;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Time
{
    public class TimePatternMapCore : TimeComponentMapCore, ITimePatternMapObject
    {
        private string pattern;
        private string locale;

        public TimePatternMapCore(ITimePatternMapMutableObject bean, IStructureMapV3Object parent) : base(bean, parent)
        {
            pattern = bean.Pattern;
            locale = bean.Locale;
            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                               /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (pattern != null)
            {
                pattern = pattern.Trim();
            }
            if (string.IsNullOrEmpty(pattern))
            {
                throw new SdmxSemmanticException("Time Pattern Map requires Pattern");
            }
            if (locale == null)
            {
                locale = StringUtil.ManualIntern("en");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                              /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public override bool DeepEquals(ISdmxObject bean, bool includeFinalProperties, IDiffReport diff)
        {
            if (bean == null)
            {
                return false;
            }
            if (bean.StructureType == this.StructureType)
            {
                ITimePatternMapObject that = (ITimePatternMapObject)bean;
                bool returnVal = true;
                if (!Equivalent(pattern, that.Pattern, "Pattern", diff))
                {
                    returnVal = false;
                }
                if (!Equivalent(locale, that.Locale, "Locale", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        public string Pattern => pattern;

        public string Locale => locale;
    }


}
