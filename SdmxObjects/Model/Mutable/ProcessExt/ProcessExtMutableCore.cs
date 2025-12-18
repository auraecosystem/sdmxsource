// -----------------------------------------------------------------------
// <copyright file="ProcessExtMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ProcessExt;

    /// <summary>
    ///     The process ext mutable core.
    /// </summary>
    public class ProcessExtMutableCore : MaintainableMutableCore<IProcessExtObject>, IProcessExtMutableObject
    {
        /// <summary>
        ///     The listen dictionary.
        /// </summary>
        private IDictionary<string, string> _listen;

        /// <summary>
        ///     The variables dictionary.
        /// </summary>
        private IDictionary<string, string> _variables;

        /// <summary>
        ///     The associations dictionary.
        /// </summary>
        private IList<IStructureReference> _associations;

        /// <summary>
        ///     The technical error step.
        /// </summary>
        private string _technicalErrorStep;

        /// <summary>
        ///     The process steps.
        /// </summary>
        private readonly IList<IProcessStepExtMutableObject> _processExtStpes;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtMutableCore" /> class.
        /// </summary>
        public ProcessExtMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProcessExt))
        {
            this._listen = new Dictionary<string, string>();
            this._variables = new Dictionary<string, string>();
            this._associations = new List<IStructureReference>();
            this._processExtStpes = new List<IProcessStepExtMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessExtMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public ProcessExtMutableCore(IProcessExtObject objTarget)
            : base(objTarget)
        {
            this._processExtStpes = new List<IProcessStepExtMutableObject>();
            this._listen = new Dictionary<string, string>(objTarget.Listen);
            this._variables = new Dictionary<string, string>(objTarget.Variables);
            this._associations = [.. objTarget.Associations];
            this._technicalErrorStep = objTarget.TechnicalErrorStep;

            if (objTarget.ProcessStepsExt != null)
            {
                foreach (IProcessStepExtObject processExtStepObject in objTarget.ProcessStepsExt)
                {
                    this.AddProcessExtStep(new ProcessStepExtMutableCore(processExtStepObject));
                }
            }         
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IProcessExtObject ImmutableInstance
        {
            get
            {
                return new ProcessExtCore(this, this._listen, this._variables, this._associations, this._technicalErrorStep);
            }
        }

        /// <summary>
        ///     Gets or sets the listen dictionary.
        /// </summary>
        public IDictionary<string, string> Listen
        {
            get
            {
                return this._listen;
            }
            set
            {
                this._listen = value ?? new Dictionary<string, string>();
            }
        }

        /// <summary>
        ///     Gets or sets the variables dictionary.
        /// </summary>
        public IDictionary<string, string> Variables
        {
            get
            {
                return this._variables;
            }
            set
            {
                this._variables = value ?? new Dictionary<string, string>();
            }
        }

        /// <summary>
        ///     Gets or sets the associations dictionary.
        /// </summary>
        public IList<IStructureReference> Associations
        {
            get
            {
                return this._associations;
            }
            set
            {
                this._associations = value ?? new List<IStructureReference>();
            }
        }

        /// <summary>
        ///     Gets or sets the technical error step.
        /// </summary>
        public string TechnicalErrorStep
        {
            get
            {
                return this._technicalErrorStep;
            }
            set
            {
                this._technicalErrorStep = value;
            }
        }

        /// <summary>
        ///    Gets the process extra steps
        /// </summary>
        public IList<IProcessStepExtMutableObject> ProcessStepsExt
        {
            get 
            {
                return this._processExtStpes;
            } 
        }

        /// <summary>
        ///     Gets the immutable instance as IProcessExtObject.
        /// </summary>
        IProcessExtObject IProcessExtMutableObject.ImmutableInstance
        {
            get
            {
                return this.ImmutableInstance;
            }
        }

        /// <summary>
        ///   The add process step.
        /// </summary>
        /// <param name="processExtStep"></param>
        public void AddProcessExtStep(IProcessStepExtMutableObject processExtStep)
        {
           this._processExtStpes.Add(processExtStep);
        }
    }
}
