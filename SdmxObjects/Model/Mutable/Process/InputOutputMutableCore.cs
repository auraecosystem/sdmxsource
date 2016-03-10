// -----------------------------------------------------------------------
// <copyright file="InputOutputMutableCore.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The input output mutable core.
    /// </summary>
    [Serializable]
    public class InputOutputMutableCore : AnnotableMutableCore, IInputOutputMutableObject
    {
        /// <summary>
        ///     The _local id.
        /// </summary>
        private string _localId;

        /// <summary>
        ///     The _structure reference.
        /// </summary>
        private IStructureReference _structureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputMutableCore" /> class.
        /// </summary>
        public InputOutputMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.InputOutput))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputMutableCore" /> class.
        /// </summary>
        /// <param name="inputOutputObject">
        ///     The inputOutputObject.
        /// </param>
        public InputOutputMutableCore(IInputOutputObject inputOutputObject)
            : base(inputOutputObject)
        {
            this._localId = inputOutputObject.LocalId;
            if (inputOutputObject.StructureReference != null)
            {
                this._structureReference = inputOutputObject.StructureReference.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the local id.
        /// </summary>
        public virtual string LocalId
        {
            get
            {
                return this._localId;
            }

            set
            {
                this._localId = value;
            }
        }

        /// <summary>
        ///     Gets or sets the structure reference.
        /// </summary>
        public virtual IStructureReference StructureReference
        {
            get
            {
                return this._structureReference;
            }

            set
            {
                this._structureReference = value;
            }
        }
    }
}