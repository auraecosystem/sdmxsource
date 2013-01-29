// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IKeyValues.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX IKeyValues as defined in a SDMX ContentConstraint
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX IKeyValues as defined in a SDMX ContentConstraint
    /// </summary>
    public interface IKeyValues : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the identifier of the dimension that the values are for
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets the time range that is being constrained, this is mutually exclusive with the getValues()
        /// </summary>
        /// <value> </value>
        ITimeRange TimeRange { get; }

        /// <summary>
        ///     Gets a copy of the list of the allowed / disallowed values in the constraint.
        ///     <p />
        ///     This is mutually exclusive with the getTimeRange() method, and will return an empty list if getTimeRange() returns a non-null value
        /// </summary>
        /// <value> </value>
        IList<string> Values { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Where the values are coded, and the codes have child codes, if a value if to be cascaded, then include all the child
        ///     codes in the constraint for inclusion / exclusion
        /// </summary>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        /// <returns>
        /// true if the value is set to be cascaded
        /// </returns>
        bool IsCascadeValue(string value_ren);

        #endregion
    }
}