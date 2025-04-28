// -----------------------------------------------------------------------
// <copyright file="EpochMapMutableCore.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;

    // A specialisation of TimeComponentMapMutableBean used to describe a numerical representation of time,
    // and how this maps to SDMX Time Periods.
    // For example, 1605719750 is 2020-11-18 if the Epoch is milliseconds and the base period is 1970 with output frequency as daily.
    public class EpochMapMutableCore : TimeComponentMapMutableCore, IEpochMapMutableObject
    {
        public string BasePeriod { get; set; } // The base period
        public EPOCH EpochInterval { get; set; } // The epoch interval

        public EpochMapMutableCore() { }

        public EpochMapMutableCore(IEpochMapObject bean, IStructureMapV3Mutable parent) : base(bean, parent)
        {
            // Initialize properties from the provided bean
            this.BasePeriod = bean.BasePeriod.DateInSdmxFormat;
            this.EpochInterval = bean.EpochInterval;
            this.SourceComponent = bean.SourceComponent;
            this.TargetComponent = bean.TargetComponent;
            this.OutputFrequencyId = bean.OutputFrequencyId;
            this.OutputFrequencyDimId = bean.OutputFrequencyDimId;
        }
    }

}
