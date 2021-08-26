// -----------------------------------------------------------------------
// <copyright file="RootComponentFilter.cs" company="EUROSTAT">
//   Date Created : 2021-08-18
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// Implements/extends the <see cref="ComponentFilter"/> to represent the root class for the filters of a component.
    /// </summary>
    internal class RootComponentFilter : ComponentFilter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RootComponentFilter"/> class.
        /// </summary>
        /// <param name="componentName">The name of the component.</param>
        public RootComponentFilter(string componentName)
        {
            if (string.IsNullOrEmpty(componentName))
            {
                throw new ArgumentNullException(nameof(componentName));
            }
            ComponentName = componentName;
        }

        private int _index;

        /// <inheritdoc />
        public override IComponentFilterIterator StartIterator()
        {
            _index = 0;
            return new ComponentFilterIterator(this);
        }

        /// <inheritdoc />
        public override ComponentFilter Next()
        {
            if (_index < InnerFilters.Count)
            {
                return InnerFilters[_index++];
            }
            return null;
        }

        /// <summary>
        /// Adds a filter element for the component.
        /// </summary>
        /// <param name="queryOperator">The comparison operator.</param>
        /// <param name="logicalOperator">The logical operator.</param>
        /// <returns></returns>
        public InnerComponentFilter AddFilter(RESTQueryOperator queryOperator, int? logicalOperator)
        {
            var newFilter = new InnerComponentFilter(ComponentName, queryOperator, logicalOperator, this);
            InnerFilters.Add(newFilter);
            return newFilter;
        }

        /// <inheritdoc />
        public override List<string> GetTimeRangeValues()
        {
            if (!IsTimeRange)
            {
                throw new InvalidOperationException(nameof(GetTimeRangeValues) + " can only be used on a time range component");
            }
            var results = new List<string>();

            try
            {
                var startPeriodFilter = InnerFilters.FirstOrDefault(f =>
                    f.OperatorType.EnumType == RESTQueryOperatorEnumType.GreaterThan ||
                    f.OperatorType.EnumType == RESTQueryOperatorEnumType.GreaterThanOrEqualTo ||
                    f.OperatorType.EnumType == RESTQueryOperatorEnumType.Equals);
                if (startPeriodFilter != null)
                {
                    string startPeriodValue = startPeriodFilter.Values.SingleOrDefault();
                    results.Add(startPeriodValue);
                }
            }
            catch(Exception)
            {
                throw new SdmxSemmanticException("Time range can only have one value for start period.");
            }

            try
            {
                var endPeriodFilter = InnerFilters.FirstOrDefault(f =>
                    f.OperatorType.EnumType == RESTQueryOperatorEnumType.LessThan ||
                    f.OperatorType.EnumType == RESTQueryOperatorEnumType.LessThanOrEqualTo);
                if (endPeriodFilter != null)
                {
                    string endPeriodValue = endPeriodFilter.Values.SingleOrDefault();
                    results.Add(endPeriodValue);
                }
            }
            catch (Exception)
            {
                throw new SdmxSemmanticException("Time range can only have one value for end period.");
            }

            return results;
        }
    }
}
