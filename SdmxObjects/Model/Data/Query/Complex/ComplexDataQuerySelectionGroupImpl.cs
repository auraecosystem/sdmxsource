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

    /// <summary>
    /// The complex data query selection group class
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex.IComplexDataQuerySelectionGroup" />
    public class ComplexDataQuerySelectionGroupImpl : IComplexDataQuerySelectionGroup
    {
        /// <summary>
        /// The _complex selection for concept
        /// </summary>
        private readonly IDictionary<string, IComplexDataQuerySelection> _complexSelectionForConcept =
            new Dictionary<string, IComplexDataQuerySelection>();

        /// <summary>
        /// The _complex selections
        /// </summary>
        private readonly ISet<IComplexDataQuerySelection> _complexSelections = new HashSet<IComplexDataQuerySelection>();

        /// <summary>
        /// The _date from
        /// </summary>
        private readonly ISdmxDate _dateFrom;

        /// <summary>
        /// The _date from operator
        /// </summary>
        private readonly OrderedOperator _dateFromOperator;

        /// <summary>
        /// The _date to
        /// </summary>
        private readonly ISdmxDate _dateTo;

        /// <summary>
        /// The _date to operator
        /// </summary>
        private readonly OrderedOperator _dateToOperator;

        /// <summary>
        /// The _primary measure values
        /// </summary>
        private readonly ISet<IComplexComponentValue> _primaryMeasureValues = new HashSet<IComplexComponentValue>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ComplexDataQuerySelectionGroupImpl"/> class.
        /// </summary>
        /// <param name="complexSelections">The complex selections.</param>
        /// <param name="dateFrom">The date from.</param>
        /// <param name="dateFromOperator">The date from operator.</param>
        /// <param name="dateTo">The date to.</param>
        /// <param name="dateToOperator">The date to operator.</param>
        /// <param name="primaryMeasureValues">The primary measure values.</param>
        /// <exception cref="SdmxSemmanticException">The SDMX semantic exception</exception>
        /// <exception cref="ArgumentException">Duplicate concept</exception>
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
            foreach (IComplexDataQuerySelection compSel in this._complexSelections)
            {
                if (this._complexSelectionForConcept.ContainsKey(compSel.ComponentId))
                {
                    // TODO Does this require a exception, or can the code selections be merged?
                    throw new ArgumentException("Duplicate concept");
                }

                this._complexSelectionForConcept.Add(compSel.ComponentId, compSel);
            }
        }

        /// <summary>
        /// Gets the "date from" in this selection group.
        /// </summary>
        public ISdmxDate DateFrom
        {
            get
            {
                return this._dateFrom;
            }
        }

        /// <summary>
        /// Gets the operator for the dateFrom
        /// The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        public OrderedOperator DateFromOperator
        {
            get
            {
                return this._dateFromOperator;
            }
        }

        /// <summary>
        /// Gets the "date to" in this selection group.
        /// </summary>
        public ISdmxDate DateTo
        {
            get
            {
                return this._dateTo;
            }
        }

        /// <summary>
        /// Gets the operator for the dateTo
        /// The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        public OrderedOperator DateToOperator
        {
            get
            {
                return this._dateToOperator;
            }
        }

        /// <summary>
        /// Gets the component value (s) for a primary measure value.
        /// </summary>
        public ISet<IComplexComponentValue> PrimaryMeasureValue
        {
            get
            {
                return this._primaryMeasureValues;
            }
        }

        /// <summary>
        /// Gets the set of selections for this group. These DataQuerySelections are implicitly ANDED together.
        /// </summary>
        public ISet<IComplexDataQuerySelection> Selections
        {
            get
            {
                return this._complexSelections;
            }
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
        }

        /// <summary>
        /// Returns the selection(s) for the given component id (dimension or attribute) or returns null if no selection exists
        /// for the component id.
        /// </summary>
        /// <param name="componentId">The component id</param>
        /// <returns>
        /// The selection(s)
        /// </returns>
        public IComplexDataQuerySelection GetSelectionsForConcept(string componentId)
        {
            return this._complexSelectionForConcept[componentId];
        }

        /// <summary>
        /// Returns true if selections exist for this dimension Id.
        /// </summary>
        /// <param name="componentId">The dimension id</param>
        /// <returns>
        /// The boolean
        /// </returns>
        public bool HasSelectionForConcept(string componentId)
        {
            return this._complexSelectionForConcept.ContainsKey(componentId);
        }
    }
}