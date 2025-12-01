// -----------------------------------------------------------------------
// <copyright file="ProcessStepExtMutableCore.cs" company="EUROSTAT">
//   Date Created : 2025-11-25
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The process ext step mutable core.
    /// </summary>
    [Serializable]
    public class ProcessStepExtMutableCore : NameableMutableCore, IProcessStepExtMutableObject
    {
        /// <summary>
        ///    The step's name
        /// </summary>
        private readonly string _name;

        /// <summary>
        ///     The process ext steps.
        /// </summary>
        private readonly IList<IProcessStepExtMutableObject> _processStepsExt;

        /// <summary>
        ///    The input
        /// </summary>
        private readonly IList<IInputOutputExtMutableObject> _input;

        /// <summary>
        ///    The output
        /// </summary>
        private readonly IList<IInputOutputExtMutableObject> _output;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessStepExtMutableCore" /> class.
        /// </summary>
        public ProcessStepExtMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProcessExt))
        {
            _processStepsExt = new List<IProcessStepExtMutableObject>();
            _input = new List<IInputOutputExtMutableObject>();
            _output = new List<IInputOutputExtMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessStepExtMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public ProcessStepExtMutableCore(IProcessStepExtObject objTarget)
            : base(objTarget)
        {            
            _processStepsExt = new List<IProcessStepExtMutableObject>();    
            _input = new List<IInputOutputExtMutableObject>();
            _output = new List<IInputOutputExtMutableObject>();
            if (objTarget.Input != null)
            {
                foreach (IInputOutputExtObject currentIo in objTarget.Input)
                {
                    this._input.Add(new InputOutputExtMutableCore(currentIo));
                }
            }

            if (objTarget.Output != null)
            {
                foreach (IInputOutputExtObject currentIo0 in objTarget.Output)
                {
                    this._output.Add(new InputOutputExtMutableCore(currentIo0));
                }
            }
            if (objTarget is IProcessStepExtObject processExtStepObject)
            {
                // Convert process ext steps
                foreach (var step in processExtStepObject.ProcessStepsExt)
                {
                    this._processStepsExt.Add(new ProcessStepExtMutableCore(step));
                }
            }
            else
            {
                // Convert regular process steps to ext steps
                foreach (var step in objTarget.ProcessStepsExt)
                {
                    this._processStepsExt.Add(new ProcessStepExtMutableCore(step));
                }
            }

            if(objTarget.Computation != null)
            {
                this.Computation = new ComputationExtMutableCore(objTarget.Computation);
            }

            Name = objTarget.Name;
        }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        public IList<IProcessStepExtMutableObject> ProcessStepsExt => _processStepsExt;

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public IProcessStepExtObject ImmutableInstance => new Objects.ProcessExt.ProcessStepExtCore(null, this);
        
        /// <summary>
        ///   Get or Set the Computation
        /// </summary>
        public IComputationExtMutableObject Computation { get; set; }

        /// <summary>
        ///   Get or sets the Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///  Get the input
        /// </summary>
        public IList<IInputOutputExtMutableObject> Input => _input;

        /// <summary>
        ///  Get the output
        /// </summary>
        public IList<IInputOutputExtMutableObject> Output => _output;

        /// <summary>
        ///  The add processExt step.
        /// </summary>
        /// <param name="processStepExt"></param>
        public void AddProcessStep(IProcessStepExtMutableObject processStepExt)
        {
            _processStepsExt.Add(processStepExt);
        }

        /// <summary>
        ///   The add input
        /// </summary>
        /// <param name="input"></param>
        public void AddInput(IInputOutputExtMutableObject input) 
        {        
            _input.Add(input);  
        }

        /// <summary>
        ///   The add output
        /// </summary>
        /// <param name="output"></param>
        public void AddOutput(IInputOutputExtMutableObject output) 
        {         
            _output.Add(output);
        }
    }
}
