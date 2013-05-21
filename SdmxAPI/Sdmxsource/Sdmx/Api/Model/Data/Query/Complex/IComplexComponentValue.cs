// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexComponentValue.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
// It models the dimension or attribute or primary measure or time value for which data is requested.<br>
// The value of the component is accompanied by the operator to apply to the string value.
// @author fch
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// It models the dimension or attribute or primary measure or time value for which data is requested.<br>
    /// The value of the component is accompanied by the operator to apply to the string value. 
    /// </summary>
    public interface IComplexComponentValue
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the value of the dimension or attribute
        /// </summary>
        string Value
        {
            get;
        }

        /// <summary>
        /// Returns the operator to apply. Does not concern a dimension or time value
        /// </summary>
        TextSearch TextSearchOperator
        {
            get;
        }

        /// <summary>
        /// Returns the operator to apply.
        /// </summary>
        OrderedOperator OrderedOperator
        {
            get;
        }

        #endregion
    }
}
