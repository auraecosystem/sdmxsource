// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ITarget.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Target contains a set of target reference values which when taken together,
//   identify the object or objects to which the reported metadata apply.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Target contains a set of target reference values which when taken together,
    ///     identify the object or objects to which the reported metadata apply.
    /// </summary>
    public interface ITarget : ISdmxObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the reference values.
        /// </summary>
        IList<IReferenceValue> ReferenceValues { get; }

        #endregion
    }
}