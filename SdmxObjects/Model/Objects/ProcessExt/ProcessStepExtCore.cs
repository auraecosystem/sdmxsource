// -----------------------------------------------------------------------
// <copyright file="ProcessStepExtCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ProcessExt
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///     The process ext step core.
    /// </summary>
    [Serializable]
    public class ProcessStepExtCore : NameableCore, IProcessStepExtObject
    {
        
        /// <summary>
        ///     The computation.
        /// </summary>
        private readonly IComputationExtObject _computation;

        /// <summary>
        ///     The input.
        /// </summary>
        private readonly IList<IInputOutputExtObject> _input;

        /// <summary>
        ///     The output.
        /// </summary>
        private readonly IList<IInputOutputExtObject> _output;

        /// <summary>
        ///    The required
        /// </summary>
        private readonly IList<string> _required;
   
        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessStepExtCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="processExtStepMutableObject">
        ///     The process step mutable object.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public ProcessStepExtCore(IIdentifiableObject parent, IProcessStepExtMutableObject processExtStepMutableObject)
            : base(processExtStepMutableObject, parent)
        {
            this._input = new List<IInputOutputExtObject>();
            this._output = new List<IInputOutputExtObject>();          
            this._required = new List<string>();
            if (processExtStepMutableObject.Input != null)
            {
                foreach (IInputOutputExtMutableObject currentIo in processExtStepMutableObject.Input.OfType<IInputOutputExtMutableObject>())
                {
                    this._input.Add(new InputOutputExtCore(this, currentIo));
                }
            }

            if (processExtStepMutableObject.Output != null)
            {
                foreach (IInputOutputExtMutableObject currentIo0 in processExtStepMutableObject.Output.OfType<IInputOutputExtMutableObject>())
                {
                    this._output.Add(new InputOutputExtCore(this, currentIo0));
                }
            }

            if (processExtStepMutableObject.Required != null)
            {
                foreach (string required in processExtStepMutableObject.Required.OfType<string>())
                {
                    this._required.Add(required);
                }
            }

            if (processExtStepMutableObject.Computation != null)
            {
                this._computation = new ComputationExtCore(this, processExtStepMutableObject.Computation);
            }
           
            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        protected override void ValidateNameableAttributes()
        {
            // Do nothing yet, not yet fully built
        }

        protected internal override void ValidateIdentifiableAttributes()
        {
            // Do nothing yet, not yet fully built
        }

        /// <summary>
        ///     Gets the computation.
        /// </summary>
        public virtual IComputationExtObject Computation
        {
            get
            {
                return this._computation;
            }
        }

        /// <summary>
        ///     Gets the input.
        /// </summary>
        public virtual IList<IInputOutputExtObject> Input
        {
            get
            {
                return [.. this._input];
            }
        }

        /// <summary>
        ///     Gets the output.
        /// </summary>
        public virtual IList<IInputOutputExtObject> Output
        {
            get
            {
                return [.. this._output];
            }
        }

        /// <summary>
        ///    Gets the required
        /// </summary>
        public virtual IList<string> Required
        {
            get
            {
                return [.. this._required];
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IProcessStepExtObject)sdmxObject;
                if (!this.Equivalent(this._input, that.Input, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this._output, that.Output, includeFinalProperties))
                {
                    return false;
                }
              
                if (!this.Equivalent(this._computation, that.Computation, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsNameable(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     Get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(this._input, composites);
            this.AddToCompositeSet(this._output, composites);     
            this.AddToCompositeSet(this._computation, composites);
            return composites;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        private void Validate()
        {
            // NO VALIDATION REQUIRED
        }
    }
}
