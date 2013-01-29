// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IProcessStepObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The ProcessStepObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;

    #endregion

    /// <summary>
    ///     The ProcessStepObjectBase interface.
    /// </summary>
    public interface IProcessStepObjectBase : INameableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the computation.
        /// </summary>
        IComputationObject Computation { get; }

        /// <summary>
        ///     Gets the input.
        /// </summary>
        IList<IInputOutputObjectBase> Input { get; }

        /// <summary>
        ///     Gets the output.
        /// </summary>
        IList<IInputOutputObjectBase> Output { get; }

        /// <summary>
        ///     Gets the process step.
        /// </summary>
        IProcessStepObject ProcessStep { get; }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        IList<IProcessStepObjectBase> ProcessSteps { get; }

        /// <summary>
        ///     Gets the transitions.
        /// </summary>
        IList<ITransition> Transitions { get; }

        #endregion
    }
}