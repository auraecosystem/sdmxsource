// -----------------------------------------------------------------------
// <copyright file="SchemeMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The scheme map mutable core.
    /// </summary>
    [Serializable]
    public abstract class SchemeMapMutableCore : NameableMutableCore, ISchemeMapMutableObject
    {
        /// <summary>
        ///     The source ref.
        /// </summary>
        private IStructureReference sourceRef;

        /// <summary>
        ///     The target ref.
        /// </summary>
        private IStructureReference targetRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SchemeMapMutableCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        public SchemeMapMutableCore(SdmxStructureType structureType)
            : base(structureType)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SchemeMapMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public SchemeMapMutableCore(ISchemeMapObject objTarget)
            : base(objTarget)
        {
            if (objTarget.SourceRef != null)
            {
                this.sourceRef = objTarget.SourceRef.CreateMutableInstance();
            }

            if (objTarget.TargetRef != null)
            {
                this.targetRef = objTarget.TargetRef.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the source ref.
        /// </summary>
        public virtual IStructureReference SourceRef
        {
            get
            {
                return this.sourceRef;
            }

            set
            {
                this.sourceRef = value;
            }
        }

        /// <summary>
        ///     Gets or sets the target ref.
        /// </summary>
        public virtual IStructureReference TargetRef
        {
            get
            {
                return this.targetRef;
            }

            set
            {
                this.targetRef = value;
            }
        }
    }
}