// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexDataQuerySelectionGroup.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A DataQuerySelectionGroup contains a set of DataQuerySelections which are implicitly ANDED together. 
//   Each DataQuerySelection contains a concept along with one or more selection values.
//   </p> 
//   For example a DataQuerySelection could be FREQ (=A), (=B) which would equate to FREQ = A OR B.  <br>
//   or could be FREQ (>A), (<M) which would equate to FREQ > A AND FREQ <M.  
//   </p>
//   When there are more than one DataQuerySelections they are ANDED together. For example the DataQuerySelections:
//   <pre>
//   DataQuerySelection FREQ=A,B
//   DataQuerySelection COUNTRY=UK
//   </pre>
//   Equate to:
//   <pre>(FREQ = A OR B) AND (COUNTRY = UK)
//   </pre>
//   @author fch
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;

    #endregion

    /// <summary>
    /// A DataQuerySelectionGroup contains a set of DataQuerySelections which are implicitly ANDED together. 
    /// Each DataQuerySelection contains a concept along with one or more selection values.
    /// </p> 
    /// For example a DataQuerySelection could be FREQ (=A), (=B) which would equate to FREQ = A OR B.  <br>
    /// or could be FREQ (>A), (<M) which would equate to FREQ > A AND FREQ <M.  
    ///  </p>
    ///  When there are more than one DataQuerySelections they are ANDED together. For example the DataQuerySelections:
    ///  <pre>
    ///  DataQuerySelection FREQ=A,B
    ///  DataQuerySelection COUNTRY=UK
    ///  </pre>
    ///  Equate to:
    ///  <pre>(FREQ = A OR B) AND (COUNTRY = UK)
    ///  </pre>
    /// </summary>
    public interface IComplexDataQuerySelectionGroup : IDisposable
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the selection(s) for the given component id (dimension or attribute) or returns null if no selection exists for the component id.
        /// </summary>
        /// <param name="componentId">
        /// The component id
        /// </param>
        /// <returns>
        /// The selection(s)
        /// </returns>
        IComplexDataQuerySelection GetSelectionsForConcept(string componentId);

        /// <summary>
        /// Returns true if selections exist for this dimension Id.
        /// </summary>
        /// <param name="componentId">
        /// The dimension id
        /// </param>
        /// <returns>
        /// The boolean
        /// </returns>
        bool HasSelectionForConcept(string componentId);

        /// <summary>
        /// Returns the set of selections for this group. These DataQuerySelections are implicitly ANDED together. 
        /// </summary>
        /// <returns>
        /// The set of selections
        /// </returns>
        ISet<IComplexDataQuerySelection> GetSelections();

        /// <summary>
        /// Returns the "date from" in this selection group.
        /// </summary>
        /// <returns>
        /// The "date from"
        /// </returns>
        ISdmxDate GetDateFrom();

        /// <summary>
        /// Returns the operator for the dateFrom
        /// The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        /// <returns>
        /// The operator
        /// </returns>
        OrderedOperator GetDateFromOperator();

        /// <summary>
        /// Returns the "date to" in this selection group.
        /// </summary>
        /// <returns>
        /// The "date to"
        /// </returns>
        ISdmxDate GetDateTo();

        /// <summary>
        /// Returns the operator for the dateTo
        /// The operator cannot take the 'NOT_EQUAL' value
        /// </summary>
        /// <returns>
        /// The operator
        /// </returns>
        OrderedOperator GetDateToOperator();

        /// <summary>
        /// Returns the component value (s) for a primary measure value.
        /// </summary>
        /// <returns>
        /// The component value (s)
        /// </returns>
        ISet<IComplexComponentValue> GetPrimaryMeasureValue();

        #endregion
    }
}
