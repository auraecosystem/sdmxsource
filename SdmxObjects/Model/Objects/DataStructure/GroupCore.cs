// -----------------------------------------------------------------------
// <copyright file="GroupCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The group core.
    /// </summary>
    [Serializable]
    public class GroupCore : IdentifiableCore, IGroup
    {
        /// <summary>
        ///     The attachment constraint ref.
        /// </summary>
        private readonly ICrossReference attachmentConstraintRef;

        /// <summary>
        ///     The dimension ref.
        /// </summary>
        private readonly IList<string> dimensionRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public GroupCore(IGroupMutableObject itemMutableObject, ISdmxStructure parent)
            : base(itemMutableObject, parent)
        {
            this.dimensionRef = new List<string>();
            if (itemMutableObject.AttachmentConstraintRef != null)
            {
                this.attachmentConstraintRef = new CrossReferenceImpl(this, itemMutableObject.AttachmentConstraintRef);
            }

            if (itemMutableObject.DimensionRef != null)
            {
                this.dimensionRef = new List<string>(itemMutableObject.DimensionRef);
            }

            this.ValidateGroupAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupCore" /> class.
        /// </summary>
        /// <param name="group">
        ///     The group.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public GroupCore(GroupType group, ISdmxStructure parent)
            : base(group, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Group), parent)
        {
            this.dimensionRef = new List<string>();
            if (group.AttachmentConstraint != null)
            {
                this.attachmentConstraintRef = RefUtil.CreateReference(this, group.AttachmentConstraint);
            }

            if (group.GroupDimension != null)
            {
                this.dimensionRef = new List<string>();
                foreach (GroupDimension each in group.GroupDimension)
                {
                    this.dimensionRef.Add(RefUtil.CreateLocalIdReference(each.DimensionReference));
                }
            }

            this.ValidateGroupAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupCore" /> class.
        /// </summary>
        /// <param name="group">
        ///     The group.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public GroupCore(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.GroupType group, ISdmxStructure parent)
            : base(
                group, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Group), 
                group.id, 
                null, 
                group.Annotations, 
                parent)
        {
            this.dimensionRef = new List<string>();

            /*
             * We do NOT support Attachment Constraint References in Version 2 since they are essentially useless.
             */
            if (group.DimensionRef != null)
            {
                this.dimensionRef = new List<string>(group.DimensionRef);
            }

            this.ValidateGroupAttributes();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="GroupCore" /> class.
        /// </summary>
        /// <param name="group">
        ///     The group.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public GroupCore(Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.GroupType group, ISdmxStructure parent)
            : base(
                group, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Group), 
                group.id, 
                null, 
                group.Annotations, 
                parent)
        {
            this.dimensionRef = new List<string>();
            if (group.DimensionRef != null)
            {
                this.dimensionRef = new List<string>(group.DimensionRef);
            }

            this.ValidateGroupAttributes();
        }

        /// <summary>
        ///     Gets the attachment constraint ref.
        /// </summary>
        public virtual ICrossReference AttachmentConstraintRef
        {
            get
            {
                return this.attachmentConstraintRef;
            }
        }

        /// <summary>
        ///     Gets the dimension ref.
        /// </summary>
        public virtual IList<string> DimensionRefs
        {
            get
            {
                return new List<string>(this.dimensionRef);
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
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
                var that = (IGroup)sdmxObject;
                if (!ObjectUtil.EquivalentCollection(this.dimensionRef, that.DimensionRefs))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.attachmentConstraintRef, that.AttachmentConstraintRef))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The validate group attributes.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal void ValidateGroupAttributes()
        {
            if (this.attachmentConstraintRef == null && (this.dimensionRef == null || this.dimensionRef.Count == 0))
            {
                throw new SdmxSemmanticException(
                    ExceptionCode.ObjectMissingRequiredElement, 
                    "Group", 
                    "DimensionRefs/AttachmentConstraintRef");
            }

            if (this.attachmentConstraintRef != null && this.dimensionRef.Count > 0)
            {
                throw new SdmxSemmanticException(
                    ExceptionCode.ObjectMutuallyExclusive, 
                    "DimensionRefs", 
                    "AttachmentConstraintRef", 
                    "Group");
            }
        }

        ////////////BUILD FROM MUTABLE OBJECTS              //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}