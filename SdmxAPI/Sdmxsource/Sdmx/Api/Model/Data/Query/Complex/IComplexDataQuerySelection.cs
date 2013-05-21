// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexDataQuerySelection.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
// It represents a single component (dimension or attribute), <br>
// with one or more code selections for it along with an operator.
// @author fch
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    /// It represents a single component (dimension or attribute), <br>
    /// with one or more code selections for it along with an operator. 
    /// </summary>
    public interface IComplexDataQuerySelection : IDisposable
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the component Id that the code selection(s) are for.  The component Id is either a referenece to a dimension
        /// or an attribute
        /// </summary>
        /// <returns>
        /// The component Id
        /// </returns>
        string GetComponentId();

        /// <summary>
        /// Returns the component value of the code that has been selected for the component.
        /// <p/>
        /// If more then one value exists then calling this method will result in a exception.
        /// Check that hasMultipleValues() returns false before calling this method
        /// </summary>
        /// <returns>
        /// The component value of the code
        /// </returns>
        IComplexComponentValue GetValue();

        /// <summary>
        /// Returns all the code values that have been selected for this component
        /// </summary>
        /// <returns>
        /// The code values
        /// </returns>
        ISet<IComplexComponentValue> GetValues();

        /// <summary>
        /// Returns true if more then one value exists for this component
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool HasMultipleValues();

        #endregion
    }
}
