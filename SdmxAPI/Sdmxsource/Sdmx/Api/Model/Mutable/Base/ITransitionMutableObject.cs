// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ITransitionMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The TransitionMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The TransitionMutableObject interface.
    /// </summary>
    public interface ITransitionMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the condition.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Conditions { get; set; }

        /// <summary>
        ///     Gets or sets the local id.
        /// </summary>
        string LocalId { get; set; }

        /// <summary>
        ///     Gets or sets the target step.
        /// </summary>
        string TargetStep { get; set; }

        #endregion
    }
}