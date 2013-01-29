// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConstraintDataKeySet.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ConstraintDataKeySet interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ConstraintDataKeySet interface.
    /// </summary>
    public interface IConstraintDataKeySet : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the constrained data keys.
        /// </summary>
        IList<IConstrainedDataKey> ConstrainedDataKeys { get; }

        #endregion
    }
}