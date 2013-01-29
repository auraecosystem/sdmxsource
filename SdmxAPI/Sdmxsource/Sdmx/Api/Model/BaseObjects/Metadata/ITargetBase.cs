// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ITargetBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Target contains a set of target reference values which when taken together,
//   identify the object or objects to which the reported metadata apply.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;

    #endregion

    /// <summary>
    ///     Target contains a set of target reference values which when taken together,
    ///     identify the object or objects to which the reported metadata apply.
    /// </summary>
    public interface ITargetBase : IObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the IReferenceValue that was used to build this Base object - Override from parent
        /// </summary>
        new ITarget BuiltFrom { get; }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the reference values.
        /// </summary>
        IList<IReferenceValueBase> ReferenceValues { get; }

        #endregion
    }
}