// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IProcessStepMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ProcessStepMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ProcessStepMutableObject interface.
    /// </summary>
    public interface IProcessStepMutableObject : INameableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the computation.
        /// </summary>
        IComputationMutableObject Computation { get; set; }

        /// <summary>
        ///     Gets the input.
        /// </summary>
        IList<IInputOutputMutableObject> Input { get; }

        /// <summary>
        ///     Gets the output.
        /// </summary>
        IList<IInputOutputMutableObject> Output { get; }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        IList<IProcessStepMutableObject> ProcessSteps { get; }

        /// <summary>
        ///     Gets the transitions.
        /// </summary>
        IList<ITransitionMutableObject> Transitions { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add process step.
        /// </summary>
        /// <param name="processStep">
        /// The process step.
        /// </param>
        void AddProcessStep(IProcessStepMutableObject processStep);

        /// <summary>
        /// The add transition.
        /// </summary>
        /// <param name="transition">
        /// The transition.
        /// </param>
        void AddTransition(ITransitionMutableObject transition);

        #endregion
    }
}