// -----------------------------------------------------------------------
// <copyright file="ITimeComponentMapMutableObject.cs" company="EUROSTAT">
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
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time
{
    /// <summary>
    /// Defines the rules for mapping a Component whose value defines a point in time, but where the syntax of time does not match the SDMX specification, 
    /// the exact rules for how the source value is formatted are defined in sub interfaces, which include <see cref="IEpochMapMutableObject"/> and <see cref="ITimePatternMapMutableBean"/>.
    /// </summary>
    public interface ITimeComponentMapMutableObject : IAnnotableMutableObject
    {
        /// <summary>
        /// Gets or sets the source component, whose combined values are used to derive the output value(s) for the target components.
        /// </summary>
        /// <returns>The Component ID from the source DSD</returns>
        string SourceComponent { get; set; }

        /// <summary>
        /// Gets or sets the target component the source component maps to.
        /// </summary>
        /// <returns>The Component ID to the target DSD</returns>
        string TargetComponent { get; set; }

        /// <summary>
        /// Returns the Frequency ID used to format the output time period.
        /// </summary>
        /// <remarks>
        /// Mutually exclusive with <see cref="OutputFrequencyDimId"/>.
        /// The output frequency is expected to align with the frequencies found in <see cref="TimeFormat"/>,
        /// however, in situations where the output frequency is not in this enumeration, the <see cref="RepresentationMapRef"/> method should return not null,
        /// and the linked map should contain the formatting rules for the identifier, e.g. A2 = YY.
        /// </remarks>
        /// <returns>The output frequency, or null if the output frequency is derived from another Dimension</returns>
        string OutputFrequencyId { get; set; }

        /// <summary>
        /// Returns the Id of the Component whose value (for the series) defines how the output time period is formatted.
        /// </summary>
        /// <remarks>
        /// Mutually exclusive with <see cref="OutputFrequencyId"/>.
        /// The output frequency is expected to align with the frequencies found in <see cref="TimeFormat"/>,
        /// however, in situations where the output frequency is not in this enumeration, the <see cref="RepresentationMapRef"/> method should return not null,
        /// and the linked map should contain the formatting rules for the identifier, e.g. A2 = YY.
        /// </remarks>
        /// <returns>The output frequency, or null if the output frequency is derived from another Dimension</returns>
        string OutputFrequencyDimId { get; set; }

        /// <summary>
        /// Gets or sets the period position.
        /// </summary>
        /// <remarks>
        /// In case the input frequency is lower than the output frequency, the mapping defaults to end of period,
        /// but can be explicitly told to resolve to start, end, or mid period.
        /// </remarks>
        /// <returns>The period position, if null, defaults to end of period</returns>
        PERIOD_POSITION? PeriodResolution { get; set; }
    }

}
