// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IProcessStepObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Represents an SDMX Process Step
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Process Step
    /// </summary>
    public interface IProcessStepObject : INameableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the computation.
        /// </summary>
        IComputationObject Computation { get; }

        /// <summary>
        ///     Gets the inputs of this Process Step as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no inputs exist
        /// </summary>
        /// <value> </value>
        IList<IInputOutputObject> Input { get; }

        /// <summary>
        ///     Gets the outputs of this process step as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no outputs exist
        /// </summary>
        /// <value> </value>
        IList<IInputOutputObject> Output { get; }

        /// <summary>
        ///     Gets the child Process Steps as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no child process steps exist
        /// </summary>
        /// <value> </value>
        IList<IProcessStepObject> ProcessSteps { get; }

        /// <summary>
        ///     Gets TransitionObjects as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no ITransition exist
        /// </summary>
        /// <value> </value>
        IList<ITransition> Transitions { get; }

        #endregion
    }
}