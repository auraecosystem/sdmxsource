// -----------------------------------------------------------------------
// <copyright file="TimePatternMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Time
{
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;

    // A specialisation of TimeComponentMapMutableBean used to describe a string representation of time,
    // and how this maps to SDMX Time Periods.
    // Describes the patterns for each supported time representation e.g. 2002 31 12 could be expressed as YYYY DD MM.
    public class TimePatternMapMutableCore : TimeComponentMapMutableCore, ITimePatternMapMutableObject
    {
        public string Pattern { get; set; } // The time pattern
        public string Locale { get; set; } // The locale

        public TimePatternMapMutableCore() { }

        public TimePatternMapMutableCore(ITimePatternMapObject bean, IStructureMapV3Mutable parent) : base(bean, parent)
        {
            // Initialize properties from the provided bean
            Pattern = bean.Pattern;
            Locale = bean.Locale;
        }
    }
}
