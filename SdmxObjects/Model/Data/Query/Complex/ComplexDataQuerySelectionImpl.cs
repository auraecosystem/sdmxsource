// -----------------------------------------------------------------------
// <copyright file="ComplexDataQuerySelectionImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Util;

    public class ComplexDataQuerySelectionImpl : IComplexDataQuerySelection
    {
        private readonly string _componentId;

        private readonly ISet<IComplexComponentValue> _values = new HashSet<IComplexComponentValue>();

        public ComplexDataQuerySelectionImpl(string componentId, IList<IComplexComponentValue> value)
        {
            if (!ObjectUtil.ValidString(componentId))
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConcept);
            }

            this._componentId = componentId;

            if (value == null || value.Count == 0)
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConceptValue);
            }

            // check 
            foreach (IComplexComponentValue currentValue in value)
            {
                _values.Add(currentValue);
            }
        }

        public ComplexDataQuerySelectionImpl(string componentId, ISet<IComplexComponentValue> values)
        {
            if (!ObjectUtil.ValidString(componentId))
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConcept);
            }

            this._componentId = componentId;

            if (!ObjectUtil.ValidCollection(values))
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConceptValue);
            }

            this._values = new HashSet<IComplexComponentValue>(values);
        }

        public string ComponentId
        {
            get
            {
                return _componentId;
            }
        }

        public IComplexComponentValue Value
        {
            get
            {
                if (_values.Count > 1)
                {
                    throw new ArgumentException("More than one value exists for this selection");
                }

                return this._values.ToArray()[0];
            }
        }

        public ISet<IComplexComponentValue> Values
        {
            get
            {
                return _values;
            }
        }

        public void AddValue(IComplexComponentValue value)
        {
            this._values.Add(value);
        }

        public void Dispose()
        {
        }

        public override bool Equals(object obj)
        {
            var selection = obj as IComplexDataQuerySelection;
            return selection != null && this.ComponentId.Equals(selection.ComponentId)
                   && this.Values.SetEquals(selection.Values);
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public bool HasMultipleValues()
        {
            return _values.Count > 1;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Empty);
            sb.Append(_componentId);
            sb.Append(string.Empty);
            sb.Append(" : ");
            string concat = string.Empty;
            foreach (IComplexComponentValue currentValue in _values)
            {
                sb.Append(concat);
                sb.Append(currentValue.Value);
                concat = ",";
            }

            return sb.ToString();
        }
    }
}