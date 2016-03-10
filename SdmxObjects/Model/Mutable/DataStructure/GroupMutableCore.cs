// -----------------------------------------------------------------------
// <copyright file="GroupMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The group mutable core.
    /// </summary>
    [Serializable]
    public class GroupMutableCore : IdentifiableMutableCore, IGroupMutableObject
    {
        /// <summary>
        ///     The _dimension ref.
        /// </summary>
        private readonly IList<string> _dimensionRef;

        /// <summary>
        ///     The _attachment constraint ref.
        /// </summary>
        private IStructureReference _attachmentConstraintRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupMutableCore" /> class.
        /// </summary>
        public GroupMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Group))
        {
            this._dimensionRef = new List<string>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public GroupMutableCore(IGroup objTarget)
            : base(objTarget)
        {
            if (objTarget.AttachmentConstraintRef != null)
            {
                this._attachmentConstraintRef = objTarget.AttachmentConstraintRef;
            }

            this._dimensionRef = objTarget.DimensionRefs;
        }

        /// <summary>
        ///     Gets or sets the attachment constraint ref.
        /// </summary>
        public IStructureReference AttachmentConstraintRef
        {
            get
            {
                return this._attachmentConstraintRef;
            }

            set
            {
                this._attachmentConstraintRef = value;
            }
        }

        /// <summary>
        ///     Gets the dimension ref.
        /// </summary>
        public IList<string> DimensionRef
        {
            get
            {
                return this._dimensionRef;
            }
        }
    }
}