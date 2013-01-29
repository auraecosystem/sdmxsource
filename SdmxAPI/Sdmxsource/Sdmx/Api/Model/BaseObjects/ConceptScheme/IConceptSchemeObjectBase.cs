// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptSchemeObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A concept scheme contains a list of concepts
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Conceptscheme
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Conceptscheme;

    #endregion

    /// <summary>
    ///     A concept scheme contains a list of concepts
    /// </summary>
    public interface IConceptSchemeObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IConceptSchemeObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the concepts.
        /// </summary>
        ISet<IConceptObjectBase> Concepts { get; }

        #endregion
    }
}