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
    using System.Linq;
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
        /// <param name="logicalOperator">The logical operator</param>
        /// <param name="parent">The parent item.</param>
        /// <param name="values">The values that correspond to single value attributes</param>
        /// <param name="multipleValues">The values that correspond to multiple values attributes</param>
        private InnerComponentFilter(
            string componentName, 
            RESTQueryOperator queryOperator, 
            int? logicalOperator, 
            ComponentFilter parent,
            List<string> values,
            IEnumerable<List<string>> multipleValues)
        {
            ComponentName = componentName;
            OperatorType = queryOperator;
            LogicalOperator = logicalOperator;
            Parent = parent;
            Values.AddRange(values ?? new List<string>());
            MultipleValues.AddRange(multipleValues);
        }

        /// <inheritdoc />
        public override ComponentFilter Next()
        {
            return Parent.Next();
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
        public override bool IsTimeRange => Parent.IsTimeRange;

        internal class Builder
        {
            /// <summary>
            /// The <see cref="ComponentFilter.ComponentName"/>
            /// </summary>
            private string _componentName;

            /// <summary>
            /// The <see cref="ComponentFilter.OperatorType"/>
            /// </summary>
            private RESTQueryOperator _operatorType;

            /// <summary>
            /// The <see cref="ComponentFilter.LogicalOperator"/>
            /// </summary>
            private int? _logicalOperator;

            /// <summary>
            /// The <see cref="ComponentFilter.Parent"/>
            /// </summary>
            private ComponentFilter _parent;
            
            /// <summary>
            /// The <see cref="ComponentFilter.Values"/>
            /// </summary>
            private readonly List<string> _values = new List<string>();

            /// <summary>
            /// The <see cref="ComponentFilter.MultipleValues"/>
            /// </summary>
            private readonly List<List<string>> _multipleValues = new List<List<string>>();

            internal static Builder NewInstance()
            {
                return new Builder();
            }
            
            private Builder(){}

            internal Builder SetName(string componentName)
            {
                _componentName = componentName;
                return this;
            }
            
            internal Builder SetOperators(RESTQueryOperator queryOperator, int? logicalOperator)
            {
                _operatorType = queryOperator;
                _logicalOperator = logicalOperator;
                return this;
            }

            internal Builder SetParent(ComponentFilter parent)
            {
                _parent = parent;
                return this;
            }

            internal Builder AddValue(string value)
            {
                _values.Add(value);
                return this;
            }

            internal Builder AddMultipleValue(List<string> value)
            {
                _multipleValues.Add(value);
                return this;
            }

            internal InnerComponentFilter Build()
            {
                if (string.IsNullOrEmpty(_componentName))
                {
                    throw new ArgumentNullException(nameof(_componentName));
                }
                if (_operatorType == null || _operatorType == RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.Null))
                {
                    throw new ArgumentNullException(nameof(_operatorType));
                }
                if (_parent == null)
                {
                    throw new ArgumentNullException(nameof(_parent));
                }
                if ((_values == null || !_values.Any()) &&
                    (_multipleValues == null || !_multipleValues.Any()))
                {
                    throw new ArgumentNullException(nameof(InnerComponentFilter) + " must have at least one value.");
                }
                
                return new InnerComponentFilter(_componentName, _operatorType, _logicalOperator, _parent, _values, _multipleValues);
            }
        }
    }
}
