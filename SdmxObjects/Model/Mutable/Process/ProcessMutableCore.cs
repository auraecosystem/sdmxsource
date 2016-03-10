// -----------------------------------------------------------------------
// <copyright file="ProcessMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Process
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Process;

    /// <summary>
    ///     The process mutable core.
    /// </summary>
    [Serializable]
    public class ProcessMutableCore : MaintainableMutableCore<IProcessObject>, IProcessMutableObject
    {
        /// <summary>
        ///     The process steps.
        /// </summary>
        private readonly IList<IProcessStepMutableObject> _processSteps;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessMutableCore" /> class.
        /// </summary>
        public ProcessMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Process))
        {
            this._processSteps = new List<IProcessStepMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public ProcessMutableCore(IProcessObject objTarget)
            : base(objTarget)
        {
            this._processSteps = new List<IProcessStepMutableObject>();

            // make into mutable objTarget list
            if (objTarget.ProcessSteps != null)
            {
                foreach (IProcessStepObject processStepObject in objTarget.ProcessSteps)
                {
                    this.AddProcessStep(new ProcessStepMutableCore(processStepObject));
                }
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IProcessObject ImmutableInstance
        {
            get
            {
                return new ProcessObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        public IList<IProcessStepMutableObject> ProcessSteps
        {
            get
            {
                return this._processSteps;
            }
        }

        /// <summary>
        ///     The add process step.
        /// </summary>
        /// <param name="processStep">
        ///     The process step.
        /// </param>
        public void AddProcessStep(IProcessStepMutableObject processStep)
        {
            this._processSteps.Add(processStep);
        }
    }
}