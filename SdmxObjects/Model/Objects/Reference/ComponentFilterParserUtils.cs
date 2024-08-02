// -----------------------------------------------------------------------
// <copyright file="ComponentFilterParserUtils.cs" company="EUROSTAT">
//   Date Created : 2024-07-22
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
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common;
    using Org.Sdmxsource.Util;

    public  class ComponentFilterParserUtils
    {

        /// <summary> 
        /// This applies to all component filters, it uses named groups 
        /// log : the logical operator (,) , (+) or null 
        /// op : the value operator, two-letter code + :, or null 
        /// value : the value, it can contain any value except + or , 
        /// </summary>     
        private readonly Regex _regex = new Regex("(?<log>[,+ ])?(?<op>\\w{2}:)?(?<value>[^,+ ]+)", RegexOptions.Compiled);

        public IList<ICommonTimePeriodFilter> ParseTime(string input)
        {
            IList<ICommonTimePeriodFilter> results = new List<ICommonTimePeriodFilter>();
            MatchCollection filterMatchers = _regex.Matches(input);
            CommonTimePeriodBuilder builder = null;
            foreach (Match filterMatch in filterMatchers)
            {
                LogicalOperator logicalOperator = GetLogicalOperator(filterMatch);
                RESTQueryOperator restQueryOperator = GetRestQueryOperator(filterMatch);
                string value = filterMatch.Groups["value"].Value;


                if (builder == null
                    || logicalOperator == LogicalOperator.None
                    || restQueryOperator.EnumType == RESTQueryOperatorEnumType.Equals
                    || logicalOperator == LogicalOperator.Or)
                {
                    if (builder != null)
                    {
                        results.Add(builder.Build());
                    }
                    builder = CommonTimePeriodFilter.Create(logicalOperator);
                }

                builder.WithPeriod(value, restQueryOperator);
            }

            if (builder != null)
            {
                results.Add(builder.Build());
            }

            return results;
        }
      
        private static RESTQueryOperator GetRestQueryOperator(Match filterMatcher)
        {
            RESTQueryOperator restQueryOperator = null;
            string operatorStr = filterMatcher.Groups["op"].Value;
            if (!ObjectUtil.ValidString(operatorStr))
            {
                restQueryOperator = RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Equals);
            }
            else
            {
                restQueryOperator = RESTQueryOperator.GetFromOperatorType(operatorStr.Substring(0, operatorStr.Length - 1));
            }
            return restQueryOperator;
        }

        private static LogicalOperator GetLogicalOperator(Match filterMatcher)
        {
            LogicalOperator logicalOperator;
            string logicalOperatorStr = filterMatcher.Groups["log"].Value;
            if (string.IsNullOrEmpty(logicalOperatorStr))
            {
                logicalOperator = LogicalOperator.None;
            }
            else
            {
                switch (logicalOperatorStr)
                {
                    case ",":
                        logicalOperator = LogicalOperator.Or;
                        break;
                    case " ": // TODO to verify this
                    case "+":
                        logicalOperator = LogicalOperator.And;
                        break;
                    default:
                        throw new ArgumentException("The logical operator somehow appeared " + logicalOperatorStr);
                }
            }
            return logicalOperator;
        }
    }

}