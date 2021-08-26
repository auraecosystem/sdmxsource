// -----------------------------------------------------------------------
// <copyright file="InnerComponentFilter.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// Implements/extends the <see cref="ComponentFilter"/> to represent the class for a filter element of a component.
    /// </summary>
    internal class InnerComponentFilter : ComponentFilter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InnerComponentFilter"/> class.
        /// </summary>
        /// <param name="componentName">The name of the component.</param>
        /// <param name="queryOperator">The comparison operator</param>
        /// <param name="logicalOperator">The logiacl operator</param>
        /// <param name="parent">The parent item.</param>
        public InnerComponentFilter(string componentName, RESTQueryOperator queryOperator, int? logicalOperator, ComponentFilter parent)
        {
            if (string.IsNullOrEmpty(componentName))
            {
                throw new ArgumentNullException(nameof(componentName));
            }
            if (queryOperator == null || queryOperator == RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Null))
            {
                throw new ArgumentNullException(nameof(queryOperator));
            }
            if (parent == null)
            {
                throw new ArgumentNullException(nameof(parent));
            }

            ComponentName = componentName;
            OperatorType = queryOperator;
            LogicalOperator = logicalOperator;
            Parent = parent;
        }

        /// <inheritdoc />
        public override ComponentFilter Next()
        {
            return Parent.Next();
        }

        /// <summary>
        /// Add a single value.
        /// </summary>
        /// <param name="value"></param>
        public void AddValue(string value)
        {
            Values.Add(value);
        }

        /// <summary>
        /// Adds a multiple value.
        /// </summary>
        /// <param name="values"></param>
        public void AddMultipleValues(List<string> values)
        {
            MultipleValues.Add(values);
        }

        /// <inheritdoc />
        public override List<string> GetTimeRangeValues()
        {
            return Parent.GetTimeRangeValues();
        }

        public override IComponentFilterIterator StartIterator()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public override bool IsTimeRange
        {
            get
            {
                return Parent.IsTimeRange;
            }
        }
    }
}
