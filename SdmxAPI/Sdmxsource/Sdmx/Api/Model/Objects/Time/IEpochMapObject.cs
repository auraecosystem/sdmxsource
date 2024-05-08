using System;
using System.Collections.Generic;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Time
{
    /// <summary>
    /// A specialisation of <see cref="ITimeComponentMapObject"/> used to describe a numerical representation of time, and how this maps to SDMX Time Periods.
    /// </summary>
    public interface IEpochMapObject : ITimeComponentMapObject
    {
        /// <summary>
        /// Gets the start period where the first interval starts, for example UNIX Time would return 1970.
        /// </summary>
        /// <returns>The start period</returns>
        ISdmxDate BasePeriod { get; }

        /// <summary>
        /// Gets the duration of each interval, for example UNIX time would return MILLISECONDS.
        /// </summary>
        /// <returns>The duration of each interval</returns>
        EPOCH EpochInterval { get; }
    }

}
