// -----------------------------------------------------------------------
// <copyright file="TimeRangeXmlAssembler.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The time range xml assembler.
    /// </summary>
    public class TimeRangeXmlAssembler : IAssembler<TimeRangeValueType, ITimeRange>
    {
        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(TimeRangeValueType assembleInto, ITimeRange assembleFrom)
        {
            if (assembleFrom.Range)
            {
                SetDate(
                    assembleInto.StartPeriod = new TimePeriodRangeType(), 
                    assembleFrom.StartDate, 
                    assembleFrom.StartInclusive);
                SetDate(
                    assembleInto.EndPeriod = new TimePeriodRangeType(), 
                    assembleFrom.EndDate, 
                    assembleFrom.EndInclusive);
            }
            else
            {
                if (assembleFrom.StartDate != null)
                {
                    SetDate(
                        assembleInto.StartPeriod = new TimePeriodRangeType(), 
                        assembleFrom.StartDate, 
                        assembleFrom.StartInclusive);
                }
                else
                {
                    SetDate(
                        assembleInto.EndPeriod = new TimePeriodRangeType(), 
                        assembleFrom.EndDate, 
                        assembleFrom.EndInclusive);
                }
            }
        }

        /// <summary>
        ///     Sets the date.
        /// </summary>
        /// <param name="timePeriodRangeType">
        ///     The time Period Range Type.
        /// </param>
        /// <param name="sdmxDate">
        ///     The sdmxDate.
        /// </param>
        /// <param name="inclusive">
        ///     The inclusive.
        /// </param>
        private static void SetDate(TimePeriodRangeType timePeriodRangeType, ISdmxDate sdmxDate, bool inclusive)
        {
            timePeriodRangeType.isInclusive = inclusive;
            timePeriodRangeType.TypedValue = sdmxDate.DateInSdmxFormat;
        }
    }
}