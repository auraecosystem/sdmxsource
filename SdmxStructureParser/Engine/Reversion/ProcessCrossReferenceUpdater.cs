// -----------------------------------------------------------------------
// <copyright file="ProcessCrossReferenceUpdater.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class ProcessCrossReferenceUpdater : IProcessCrossReferenceUpdater
    {
        /// <summary>
        ///     The update references.
        /// </summary>
        /// <param name="maintianable">
        ///     The maintianable.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <param name="newVersionNumber">
        ///     The new version number.
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessObject" />.
        /// </returns>
        public IProcessObject UpdateReferences(
            IProcessObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            IProcessMutableObject processMutableBean = maintianable.MutableInstance;
            processMutableBean.Version = newVersionNumber;
            this.UpdateProcessSteps(processMutableBean.ProcessSteps, updateReferences);
            return processMutableBean.ImmutableInstance;
        }

        /// <summary>
        ///     The update input output.
        /// </summary>
        /// <param name="inputOutput">
        ///     The input output.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        private void UpdateInputOutput(
            IList<IInputOutputMutableObject> inputOutput, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            if (inputOutput != null)
            {
                foreach (IInputOutputMutableObject currentInputOutput in inputOutput)
                {
                    IStructureReference updateTo = updateReferences[currentInputOutput.StructureReference];
                    if (updateTo != null)
                    {
                        currentInputOutput.StructureReference = updateTo;
                    }
                }
            }
        }

        /// <summary>
        ///     The update process steps.
        /// </summary>
        /// <param name="processSteps">
        ///     The process steps.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        private void UpdateProcessSteps(
            IList<IProcessStepMutableObject> processSteps, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            if (processSteps != null)
            {
                foreach (IProcessStepMutableObject currentProcessStep in processSteps)
                {
                    this.UpdateProcessSteps(currentProcessStep.ProcessSteps, updateReferences);
                    this.UpdateInputOutput(currentProcessStep.Input, updateReferences);
                    this.UpdateInputOutput(currentProcessStep.Output, updateReferences);
                }
            }
        }
    }
}