// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IKeyValuesMutable.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The KeyValuesMutable interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The KeyValuesMutable interface.
    /// </summary>
    public interface IKeyValuesMutable : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the cascade.
        /// </summary>
        IList<string> Cascade { get; }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string Id { get; set; }

        /// <summary>
        ///     Gets the key values.
        /// </summary>
        IList<string> KeyValues { get; }

        /// <summary>
        ///     Gets or sets the time range.
        /// </summary>
        ITimeRangeMutableObject TimeRange { get; set; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add cascade.
        /// </summary>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        void AddCascade(string value_ren);

        /// <summary>
        /// The add value.
        /// </summary>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        void AddValue(string value_ren);

        /// <summary>
        /// The is cascade value.
        /// </summary>
        /// <param name="value_ren">
        /// The value_ren.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        bool IsCascadeValue(string value_ren);

        #endregion
    }
}