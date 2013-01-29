// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstraintDataKeySetMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstraintDataKeySetMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ConstraintDataKeySetMutableObject interface.
    /// </summary>
    public interface IConstraintDataKeySetMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the constrained data keys.
        /// </summary>
        IList<IConstrainedDataKeyMutableObject> ConstrainedDataKeys { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add constrained data key.
        /// </summary>
        /// <param name="key">
        /// The key.
        /// </param>
        void AddConstrainedDataKey(IConstrainedDataKeyMutableObject key);

        #endregion
    }
}