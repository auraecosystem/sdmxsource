// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ITransition.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represented a transition between process steps
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represented a transition between process steps
    /// </summary>
    public interface ITransition : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the condition.
        /// </summary>
        IList<ITextTypeWrapper> Condition { get; }

        /// <summary>
        ///     Gets the local id.
        /// </summary>
        string LocalId { get; }

        /// <summary>
        ///     Gets the target step.
        /// </summary>
        IProcessStepObject TargetStep { get; }

        #endregion
    }
}