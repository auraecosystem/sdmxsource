// -----------------------------------------------------------------------
// <copyright file="IProcessStepMutableObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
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

        /// <summary>
        ///     The add process step.
        /// </summary>
        /// <param name="processStep">
        ///     The process step.
        /// </param>
        void AddProcessStep(IProcessStepMutableObject processStep);

        /// <summary>
        ///     The add transition.
        /// </summary>
        /// <param name="transition">
        ///     The transition.
        /// </param>
        void AddTransition(ITransitionMutableObject transition);
    }
}