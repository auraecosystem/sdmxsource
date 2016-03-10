// -----------------------------------------------------------------------
// <copyright file="IComplexDataQuerySelectionGroup.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;

    #endregion

    /// <summary>
    ///     A DataQuerySelectionGroup contains a set of DataQuerySelections which are implicitly ANDED together.
    ///     Each DataQuerySelection contains a concept along with one or more selection values.
    ///     For example a DataQuerySelection could be FREQ (=A), (=B) which would equate to FREQ = A OR B.
    ///             When there are more than one DataQuerySelections they are ANDED together. For example the
    ///             DataQuerySelections:
    ///                 DataQuerySelection FREQ=A,B
    ///                 DataQuerySelection COUNTRY=UK
    ///             Equate to:
    ///                 (FREQ = A OR B) AND (COUNTRY = UK)
    /// </summary>
    public interface IComplexDataQuerySelectionGroup : IDisposable
    {
        /// <summary>
        ///     Gets the "date from" in this selection group.
        /// </summary>
        ISdmxDate DateFrom { get; }

        /// <summary>
        ///     Gets the operator for the dateFrom
        ///     The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        OrderedOperator DateFromOperator { get; }

        /// <summary>
        ///     Gets the "date to" in this selection group.
        /// </summary>
        ISdmxDate DateTo { get; }

        /// <summary>
        ///     Gets the operator for the dateTo
        ///     The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        OrderedOperator DateToOperator { get; }

        /// <summary>
        ///     Gets the component value (s) for a primary measure value.
        /// </summary>
        ISet<IComplexComponentValue> PrimaryMeasureValue { get; }

        /// <summary>
        ///     Gets the set of selections for this group. These DataQuerySelections are implicitly ANDED together.
        /// </summary>
        ISet<IComplexDataQuerySelection> Selections { get; }

        /// <summary>
        ///     Returns the selection(s) for the given component id (dimension or attribute) or returns null if no selection exists
        ///     for the component id.
        /// </summary>
        /// <param name="componentId">
        ///     The component id
        /// </param>
        /// <returns>
        ///     The selection(s)
        /// </returns>
        IComplexDataQuerySelection GetSelectionsForConcept(string componentId);

        /// <summary>
        ///     Returns true if selections exist for this dimension Id.
        /// </summary>
        /// <param name="componentId">
        ///     The dimension id
        /// </param>
        /// <returns>
        ///     The boolean
        /// </returns>
        bool HasSelectionForConcept(string componentId);
    }
}