
// -----------------------------------------------------------------------
// <copyright file="CommonTimePeriodFilter.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;

    public class CommonTimePeriodFilter : ICommonTimePeriodFilter
    {
        private readonly LogicalOperator logicalOperator;
        private readonly ISdmxDate value;
        private readonly ISdmxDate endPeriod;

        public CommonTimePeriodFilter(LogicalOperator logicalOperator, ISdmxDate startOrEqualPeriod, ISdmxDate endPeriod)
        {
            this.logicalOperator = logicalOperator;
            this.value = startOrEqualPeriod;
            this.endPeriod = endPeriod;
            Validate();
        }

        private void Validate()
        {
            if (this.value == null && this.endPeriod == null)
            {
                throw new SdmxSemmanticException("At least a start/equals or end period must be provided");
            }
        }

        public LogicalOperator LogicalOperator => logicalOperator;
        public ISdmxDate EndPeriod => endPeriod;
        public ISdmxDate StartOrEqualPeriod => value;


        public ICommonTimePeriodFilter With(LogicalOperator logicalOperator)
        {
            return new CommonTimePeriodFilter(logicalOperator, this.value, this.endPeriod);
        }

        public static CommonTimePeriodBuilder Create(LogicalOperator logicalOperator)
        {
            return new CommonTimePeriodBuilder(logicalOperator);
        }      
    }

}