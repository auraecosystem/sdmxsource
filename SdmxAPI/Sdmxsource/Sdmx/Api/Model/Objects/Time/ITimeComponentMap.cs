// -----------------------------------------------------------------------
// <copyright file="ITimeComponentMapObject.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-24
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
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Time
{
    /// <summary>
    /// Defines the rules for mapping a Component whose value defines a point in time, but where the syntax of time does not match the SDMX specification, 
    /// the exact rules for how the source value is formatted are defined in sub interfaces, which include IEpochMapBean and ITimePatternMapBean
    /// </summary>
    public interface ITimeComponentMapObject : IAnnotableObject
    {

        /// <summary>
        /// The component id in the source DSD for the mapping, this defines which component will contain the time period that needs mapping
        /// </summary>
        /// <returns>Component ID from the source DSD. Not Null.</returns>
        string SourceComponent { get; }

        /// <summary>
        /// The component id in the target DSD for the mapping, this defines which component will contain the time period that needs to take the mapped value
        /// </summary>
        /// <returns>Component ID from the target DSD. Not Null.</returns>
        string TargetComponent { get; }

        /// <summary>
        /// Mutually exclusive with OutputFrequencyDimId
        /// 
        /// Returns the Frequency ID used to format the output time period, for example A would format the output time in YYYY format
        /// 
        /// The output frequency is expected to align with the frequencies found in TIME_FORMAT, however in situations where the output 
        /// frequency is not in this enumeration, the getRepresentationMapRef() method should return not null, and the linked map should contain the formatting
        /// rules for the identifier, e.g. A2 = YY
        /// </summary>
        /// <returns>the output frequency - or if null the output frequency is derived from another Dimension</returns>
        string OutputFrequencyId { get; }

        /// <summary>
        /// Mutually exclusive with OutputFrequencyId
        /// 
        /// Returns the Id of the Component whose value (for the series) defines how the output time period is formatted, for example a value of FREQ would
        /// cause a lookup to the value of the FREQ Dimension (in the mapped output) which may result in the value A which is then used to format time using the YYYY format
        /// 
        /// The output frequency is expected to align with the frequencies found in TIME_FORMAT, however in situations where the output 
        /// frequency is not in this enumeration, the getRepresentationMapRef() method should return not null, and the linked map should contain the formatting
        /// rules for the identifier, e.g. A2 = YY
        /// </summary>
        /// <returns>the output frequency - or if null the output frequency is derived from another Dimension</returns>
        string OutputFrequencyDimId { get; }

        /// <summary>
        /// In case the input frequency is lower then the output frequency, the mapping defaults to end of period, 
        /// but can be explicitly told to resolve to start, end, or mid period
        /// </summary>
        /// <returns>period position, if null, default end of period</returns>
        PERIOD_POSITION? PeriodResolution { get; }
    }
}
