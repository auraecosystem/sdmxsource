// -----------------------------------------------------------------------
// <copyright file="CommonTimePeriodBuilder.cs" company="EUROSTAT">
//   Date Created : 2024-07-04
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    public class CommonTimePeriodBuilder
    {
        private readonly LogicalOperator logicalOperator;
        private string startPeriod;
        private string endPeriod;
        private RESTQueryOperator startPeriodOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.GreaterThanOrEqualTo);
        private RESTQueryOperator endPeriodOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.LessThanOrEqualTo);

        public CommonTimePeriodBuilder(LogicalOperator logicalOperator)
        {
            this.logicalOperator = logicalOperator == null ? LogicalOperator.None : logicalOperator;
        }

        public CommonTimePeriodBuilder EqualsTo(string period)
        {
            this.startPeriodOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Equals);
            this.startPeriod = period ?? throw new ArgumentNullException(nameof(period));
            this.endPeriod = null;
            this.endPeriodOperator = null;
            return this;
        }
        public CommonTimePeriodBuilder StartsAt(string period)
        {
            this.startPeriod = period;
            return this;
        }
        public CommonTimePeriodBuilder EndsAt(string period)
        {
            this.endPeriod = period;
            return this;
        }

        public CommonTimePeriodBuilder WithPeriod(string period, RESTQueryOperator restQueryOperator)
        {
            if (ValidateOperator(restQueryOperator, false))
            {
                this.startPeriod = period;
                this.startPeriodOperator = RESTQueryOperator.GetFromEnum(restQueryOperator);
            }
            else if (ValidateOperator(restQueryOperator, true))
            {
                this.endPeriod = period;
                this.endPeriodOperator = RESTQueryOperator.GetFromEnum(restQueryOperator);
            }
            else
            {
                throw new SdmxSemmanticException(string.Format("Unsupported operator for either start or end period %s", restQueryOperator));
            }

            return this;
        }

        public CommonTimePeriodBuilder WithEndPeriodOperator(RESTQueryOperator restQueryOperator)
        {
            if (restQueryOperator is null)
            {
                throw new ArgumentNullException(nameof(restQueryOperator));
            }

            if (ValidateOperator(restQueryOperator, true))
            {
                this.endPeriodOperator = restQueryOperator;
            }
            else
            {
                throw new SdmxSemmanticException(string.Format("Unsupported operator for end period: {0}", restQueryOperator));
            }
            return this;
        }

        public CommonTimePeriodBuilder WithStartPeriodOperator(RESTQueryOperator restQueryOperator)
        {
            if (ValidateOperator(restQueryOperator, false))
            {
                this.startPeriodOperator = restQueryOperator;
            }
            else
            {
                throw new SdmxSemmanticException(string.Format("Unsupported operator for end period %s", restQueryOperator));
            }
            return this;
        }

        public CommonTimePeriodFilter Build()
        {
            bool hasStartPeriod = ObjectUtil.ValidString(startPeriod);
            bool hasEndPeriod = ObjectUtil.ValidString(endPeriod);

            if (!hasEndPeriod && !hasStartPeriod)
            {
                throw new SdmxSemmanticException("Unsupported combination. Must have at least one period");
            }

            if (!hasEndPeriod)
            {
                this.endPeriodOperator = null;
            }
            if (!hasStartPeriod)
            {
                this.startPeriodOperator = null;
            }

            if (startPeriodOperator == RESTQueryOperatorEnumType.Equals)
            {
                if (hasEndPeriod)
                {
                    throw new SdmxSemmanticException("Unsupported combination. Equals operator cannot be used with an end period");
                }
                return new CommonTimePeriodFilter(logicalOperator, SdmxDateCore.AsExactPeriod(startPeriod), null);
            }
            ISdmxDate startSdmxDate = GetSdmxDateOrNull(startPeriod, true, startPeriodOperator);
            ISdmxDate endSdmxDate = GetSdmxDateOrNull(endPeriod, false, endPeriodOperator);

            return new CommonTimePeriodFilter(logicalOperator, startSdmxDate, endSdmxDate);
        }

        private ISdmxDate GetSdmxDateOrNull(string period, bool isStartPeriod, RESTQueryOperator periodOperator)
        {
            if (ObjectUtil.ValidString(period))
            {
                RangeType rangeType = GetRangeType(periodOperator);
                return new SdmxDateCore(period, isStartPeriod, rangeType);
            }
            return null;
        }

        private RangeType GetRangeType(RESTQueryOperator periodOperator)
        {
            switch (periodOperator.EnumType)
            {
                case RESTQueryOperatorEnumType.GreaterThan:
                case RESTQueryOperatorEnumType.LessThan:
                    return RangeType.Exclusive;
                case RESTQueryOperatorEnumType.Equals:
                    return RangeType.Exact;
                case RESTQueryOperatorEnumType.GreaterThanOrEqualTo:
                case RESTQueryOperatorEnumType.LessThanOrEqualTo:
                default:
                    return RangeType.Inclusive;
            }
        }

        private bool ValidateOperator(RESTQueryOperator restQueryOperator, bool isEndPeriod)
        {
            if (restQueryOperator == null)
            {
                return false;
            }
            switch (restQueryOperator.EnumType)
            {
                case RESTQueryOperatorEnumType.Equals:
                case RESTQueryOperatorEnumType.GreaterThan:
                case RESTQueryOperatorEnumType.GreaterThanOrEqualTo:
                    return !isEndPeriod;
                case RESTQueryOperatorEnumType.LessThan:
                case RESTQueryOperatorEnumType.LessThanOrEqualTo:
                    return isEndPeriod;
                case RESTQueryOperatorEnumType.NotEqualTo:
                // According to the table in https://sdmx.org/wp-content/uploads/SDMX_3-0-0_SECTION_6_FINAL-1_0.pdf
                // 4.2.13 Time in Query Messages, page 25
                default:
                    return false;
            }
        }

        public CommonTimePeriodBuilder StartsAt(ISdmxDate period)
        {
            if (period != null)
            {
                this.startPeriod = period.DateInSdmxFormat;
            }

            return this;
        }

        public CommonTimePeriodBuilder EndsAt(ISdmxDate period)
        {
            if (period != null)
            {
                this.endPeriod = period.DateInSdmxFormat;
            }

            return this;
        }
    }
}