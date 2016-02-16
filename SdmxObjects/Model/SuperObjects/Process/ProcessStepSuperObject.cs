/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process
{
    /// <summary>
    /// ProcessStepSuperObject
    /// </summary>
    public class ProcessStepSuperObject : NameableSuperBeanImpl, IProcessStepSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessStepSuperObject"/> class.
        /// </summary>
        /// <param name="processStep">The process step.</param>
        /// <param name="inputs">The inputs.</param>
        /// <param name="outputs">The outputs.</param>
        /// <param name="computation">The computation.</param>
        /// <param name="transitions">The transitions.</param>
        /// <param name="processSteps">The process steps.</param>
        public ProcessStepSuperObject(IProcessStepObject processStep,
            List<IInputOutputSuperObject> inputs,
            List<IInputOutputSuperObject> outputs,
            IComputationObject computation,
            List<ITransition> transitions,
            List<IProcessStepSuperObject> processSteps) : base(processStep)
        {
            BuiltFrom = processStep;
            Input = inputs;
            Output = outputs;
            Computation = computation;
            Transitions = transitions;
            ProcessSteps = processSteps;
        }

        public override ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom.MaintainableParent);

                AddToSet(returnSet, Input.ToList());
                AddToSet(returnSet, Output.ToList());
                AddToSet(returnSet, ProcessSteps.ToList());
                return returnSet;
            }
        }

        public IComputationObject Computation { get; private set; }
        public IList<IInputOutputSuperObject> Input { get; private set; }
        public IList<IInputOutputSuperObject> Output { get; private set; }
        public IProcessStepObject BuiltFrom { get; private set; }
        public IList<IProcessStepSuperObject> ProcessSteps { get; private set; }
        public IList<ITransition> Transitions { get; private set; }
    }
}