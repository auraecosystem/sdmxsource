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
        private const string _timePeriodAttribute = "TIME_PERIOD";

        /// <summary>
        /// Initializes a new instance of the class <see cref="RESTComponentFilterParserV2"/>
        /// </summary>
        public RESTComponentFilterParserV2()
        {
        }

        /// <summary>
        /// Can parse a query parameter to a <see cref="ComponentFilter"/>.
        /// </summary>
        /// <param name="componentName">The name of the component.</param>
        /// <param name="queryValue">The query parameter value for the component.</param>
        /// <returns></returns>
        /// <exception cref="SdmxSemmanticException">When <paramref name="queryValue"/> not in correct format.</exception>
        public ComponentFilter Parse(string componentName, string queryValue)
        {
            if (string.IsNullOrEmpty(componentName))
            {
                throw new ArgumentNullException(nameof(componentName));
            }

            if (string.IsNullOrEmpty(queryValue))
            {
                throw new ArgumentNullException(nameof(queryValue));
            }

            string input = queryValue;
            var componentFilter = new RootComponentFilter(componentName);
            int? logicalOperator = null;
            RESTQueryOperator queryOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Equals);

            if (_matchComparisonOperator.IsMatch(input))
            {
                if (!_matchComparisonOperatorAtBeginning.IsMatch(input))
                {
                    throw new SdmxSemmanticException("comparison operator must start at the beginning of the string");
                }
                foreach (Match match in _operatorParts.Matches(input))
                {
                    if (match.Index > 0)
                    {
                        char logicalOperatorValue = input[match.Index - 1];
                        switch (logicalOperatorValue)
                        {
                            case ',':
                                logicalOperator = 1;
                                break;
                            case '+':
                            case ' ':
                                logicalOperator = 0;
                                break;
                            default:
                                throw new SdmxSemmanticException($"Invalid logical operator '{logicalOperatorValue}'. Accepted values are ',' & '+'.");
                        }
                    }
                    string[] complexValue = match.Value.Split(':');
                    queryOperator = RESTQueryOperator.GetFromOperatorType(complexValue[0]);
                    if (queryOperator == null)
                    {
                        string allowedOperatorTypes = string.Join(", ", RESTQueryOperator.Values.Select(v => v.OperatorType));
                        throw new SdmxSemmanticException(
                            "Unknown query operator '" + complexValue[0]
                            + $"' allowed operators are [{allowedOperatorTypes}]");
                    }
                    string values = complexValue[1];
                    var newFilter = componentFilter.AddFilter(queryOperator, logicalOperator);
                    ParseValues(newFilter, values);
                }
            }
            else
            {
                var newFilter = componentFilter.AddFilter(queryOperator, logicalOperator);
                ParseValues(newFilter, input);
            }

            return componentFilter;
        }

        private void ParseValues(InnerComponentFilter filter, string input)
        {
            foreach (var value in input.Split(','))
            {
                var multipleValues = _splitByAnd.Split(value);
                if (multipleValues.Length > 1)
                {
                    filter.AddMultipleValues(multipleValues.ToList());
                }
                else
                {
                    filter.AddValue(multipleValues[0]);
                }
            }
        }
    }
}
