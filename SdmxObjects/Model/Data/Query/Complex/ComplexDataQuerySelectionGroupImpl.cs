// -----------------------------------------------------------------------
// <copyright file="ComplexDataQuerySelectionGroupImpl.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    public class ComplexDataQuerySelectionGroupImpl : IComplexDataQuerySelectionGroup
    {
        private readonly IDictionary<string, IComplexDataQuerySelection> _complexSelectionForConcept =
            new Dictionary<string, IComplexDataQuerySelection>();

        private readonly ISet<IComplexDataQuerySelection> _complexSelections = new HashSet<IComplexDataQuerySelection>();

        private readonly ISdmxDate _dateFrom;

        private readonly OrderedOperator _dateFromOperator;

        private readonly ISdmxDate _dateTo;

        private readonly OrderedOperator _dateToOperator;

        private readonly ISet<IComplexComponentValue> _primaryMeasureValues = new HashSet<IComplexComponentValue>();

        public ComplexDataQuerySelectionGroupImpl(
            ISet<IComplexDataQuerySelection> complexSelections, 
            ISdmxDate dateFrom, 
            OrderedOperator dateFromOperator, 
            ISdmxDate dateTo, 
            OrderedOperator dateToOperator, 
            ISet<IComplexComponentValue> primaryMeasureValues)
        {
            // check if the operator to be applied on the time has not the 'NOT_EQUAL' value
            if (dateFromOperator.Equals(OrderedOperatorEnumType.NotEqual)
                || dateToOperator.Equals(OrderedOperatorEnumType.NotEqual))
            {
                throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);
            }

            if (complexSelections == null)
            {
                return;
            }

            this._dateFrom = dateFrom;
            this._dateFromOperator = dateFromOperator;
            this._dateTo = dateTo;
            this._dateToOperator = dateToOperator;
            this._complexSelections = complexSelections;
            this._primaryMeasureValues = primaryMeasureValues;

            // Add each of the Component Selections to the selection concept map. 
            foreach (IComplexDataQuerySelection compSel in _complexSelections)
            {
                if (_complexSelectionForConcept.ContainsKey(compSel.ComponentId))
                {
                    // TODO Does this require a exception, or can the code selections be merged?
                    throw new ArgumentException("Duplicate concept");
                }

                _complexSelectionForConcept.Add(compSel.ComponentId, compSel);
            }
        }

        public ISdmxDate DateFrom
        {
            get
            {
                return _dateFrom;
            }
        }

        public OrderedOperator DateFromOperator
        {
            get
            {
                return _dateFromOperator;
            }
        }

        public ISdmxDate DateTo
        {
            get
            {
                return _dateTo;
            }
        }

        public OrderedOperator DateToOperator
        {
            get
            {
                return _dateToOperator;
            }
        }

        public ISet<IComplexComponentValue> PrimaryMeasureValue
        {
            get
            {
                return _primaryMeasureValues;
            }
        }

        public ISet<IComplexDataQuerySelection> Selections
        {
            get
            {
                return _complexSelections;
            }
        }

        public void Dispose()
        {
        }

        public IComplexDataQuerySelection GetSelectionsForConcept(string componentId)
        {
            return _complexSelectionForConcept[componentId];
        }

        public bool HasSelectionForConcept(string componentId)
        {
            return _complexSelectionForConcept.ContainsKey(componentId);
        }
    }
}