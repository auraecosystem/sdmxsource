// -----------------------------------------------------------------------
// <copyright file="RESTComponentFilterParserV2.cs" company="EUROSTAT">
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

using System.Collections.Generic;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// Parses the value of 'c' query parameter of the SDMX REST 2.0
    /// </summary>
    public class RESTComponentFilterParserV2 : IRestComponentFilterParser
    {
        private readonly Regex _matchComparisonOperator = new Regex(@"\w{2}(?=:)");
        private readonly Regex _matchComparisonOperatorAtBeginning = new Regex(@"\A\w{2}(?=:)");
        private readonly Regex _operatorParts = new Regex(@"\w{2}:.+?(?=([,+ ]\w{2}:)|$)");
        private readonly Regex _splitByAnd = new Regex(@"\+| ");

        private readonly RESTQueryOperator _defaultQueryOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Equals);

        /// <summary>
        /// Can parse a query parameter to a <see cref="ComponentFilter"/>.
        /// </summary>
        /// <param name="componentName">The name of the component.</param>
        /// <param name="queryValue">The query parameter value for the component.</param>
        /// <param name="isTimeRange">Indicates whether it is a time-range component.</param>
        /// <returns></returns>
        /// <exception cref="SdmxSemmanticException">When <paramref name="queryValue"/> not in correct format.</exception>
        public ComponentFilter Parse(string componentName, string queryValue, bool isTimeRange = false)
        {
            if (string.IsNullOrEmpty(componentName))
            {
                throw new ArgumentNullException(nameof(componentName));
            }

            if (string.IsNullOrEmpty(queryValue))
            {
                throw new ArgumentNullException(nameof(queryValue));
            }

            // initialize parameters
            var componentFilterBuilder = RootComponentFilter.Builder
                .NewInstance(componentName)
                .SetAsTimeRange(isTimeRange);

            // Check if query contains explicit operators
            if (_matchComparisonOperator.IsMatch(queryValue))
            {
                ParseWithOperators(componentName, queryValue, componentFilterBuilder);
            }
            else
            {
                // Simple case - no explicit operators
                ParseAndAddFilterValues(componentFilterBuilder, _defaultQueryOperator, 0, queryValue);
            }

            return componentFilterBuilder.Build();
        }

        private void ParseWithOperators(string componentName, string queryValue, RootComponentFilter.Builder builder)
        {
            if (!_matchComparisonOperatorAtBeginning.IsMatch(queryValue))
            {
                throw new SdmxSemmanticException("comparison operator must start at the beginning of the string");
            }

            // Split by commas first (OR operator)
            var orParts = queryValue.Split(',');

            for (int orIndex = 0; orIndex < orParts.Length; orIndex++)
            {
                string orPart = orParts[orIndex];
                int? logicalOperator = orIndex > 0 ? (int)LogicalOperator.Or : 0;

                // Check if this part contains AND operators
                if (_splitByAnd.IsMatch(orPart))
                {
                    var andParts = _splitByAnd.Split(orPart);

                    for (int andIndex = 0; andIndex < andParts.Length; andIndex++)
                    {
                        string andPart = andParts[andIndex];
                        int? andLogicalOperator = andIndex > 0 ? (int)LogicalOperator.And : logicalOperator;

                        // Check if this part has an operator
                        if (_matchComparisonOperator.IsMatch(andPart))
                        {
                            string[] operatorAndValue = andPart.Split(':');
                            if (operatorAndValue.Length == 2)
                            {
                                RESTQueryOperator queryOperator = RESTQueryOperator.GetFromOperatorType(operatorAndValue[0]);
                                if (queryOperator == null)
                                {
                                    string allowedOperatorTypes = string.Join(", ", RESTQueryOperator.Values.Select(v => v.OperatorType));
                                    throw new SdmxSemmanticException(
                                        "Unknown query operator '" + operatorAndValue[0]
                                        + $"' allowed operators are [{allowedOperatorTypes}]");
                                }

                                // Add the filter value
                                var values = new List<string> { operatorAndValue[1] };
                                builder.AddFilterValues(queryOperator, andLogicalOperator, values, new List<List<string>>());
                            }
                        }
                        else if (andIndex > 0) // This is a value after an AND operator
                        {
                            var values = new List<string> { andPart };
                            builder.AddFilterValues(_defaultQueryOperator, andLogicalOperator, values, new List<List<string>>());
                        }
                    }
                }
                else if (_matchComparisonOperator.IsMatch(orPart))
                {
                    // This is a simple operator expression
                    string[] operatorAndValue = orPart.Split(':');
                    if (operatorAndValue.Length == 2)
                    {
                        RESTQueryOperator queryOperator = RESTQueryOperator.GetFromOperatorType(operatorAndValue[0]);
                        if (queryOperator == null)
                        {
                            string allowedOperatorTypes = string.Join(", ", RESTQueryOperator.Values.Select(v => v.OperatorType));
                            throw new SdmxSemmanticException(
                                "Unknown query operator '" + operatorAndValue[0]
                                + $"' allowed operators are [{allowedOperatorTypes}]");
                        }

                        // Add the filter value
                        var values = new List<string> { operatorAndValue[1] };
                        builder.AddFilterValues(queryOperator, logicalOperator, values, new List<List<string>>());
                    }
                }
                else
                {
                    ParseAndAddFilterValues(builder, _defaultQueryOperator, logicalOperator, orPart);
                }
            }
        }

        private void ParseAndAddFilterValues(RootComponentFilter.Builder builder, RESTQueryOperator queryOperator, int? logicalOperator, string input)
        {
            var values = new List<string>();
            var multipleValues = new List<List<string>>();
            foreach (var value in input.Split(','))
            {
                var multipleValue = _splitByAnd.Split(value);
                if (multipleValue.Length > 1)
                {
                    multipleValues.Add(multipleValue.ToList());
                }
                else
                {
                    values.Add(multipleValue[0]);
                }
            }

            builder.AddFilterValues(queryOperator, logicalOperator, values, multipleValues);
        }
    }
}
