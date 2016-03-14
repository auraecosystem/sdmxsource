// -----------------------------------------------------------------------
// <copyright file="ItemMapCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The item map core.
    /// </summary>
    [Serializable]
    public class ItemMapCore : SdmxStructureCore, IItemMap
    {
        /// <summary>
        ///     The source id.
        /// </summary>
        private string sourceId;

        /// <summary>
        ///     The target id.
        /// </summary>
        private string targetId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMapCore" /> class.
        /// </summary>
        /// <param name="itemMapMutableObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public ItemMapCore(IItemMapMutableObject itemMapMutableObject, ISdmxStructure parent)
            : base(itemMapMutableObject, parent)
        {
            this.sourceId = itemMapMutableObject.SourceId;
            this.targetId = itemMapMutableObject.TargetId;
            this.Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMapCore" /> class.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="target">
        ///     The target.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public ItemMapCore(string id, string target, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ItemMap), parent)
        {
            this.sourceId = id;
            this.targetId = target;
            this.Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMapCore" /> class.
        /// </summary>
        /// <param name="alias">
        ///     The alias.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="target">
        ///     The target.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public ItemMapCore(string alias, string id, string target, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ItemMap), parent)
        {
            this.sourceId = id;
            this.targetId = target;
            this.Validate();
        }

        /// <summary>
        ///     Gets the source id.
        /// </summary>
        public virtual string SourceId
        {
            get
            {
                return this.sourceId;
            }
        }

        /// <summary>
        ///     Gets the target id.
        /// </summary>
        public virtual string TargetId
        {
            get
            {
                return this.targetId;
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
                var that = (IItemMap)sdmxObject;
                if (!ObjectUtil.Equivalent(this.sourceId, that.SourceId))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.targetId, that.TargetId))
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        protected internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(this.sourceId))
            {
                throw new SdmxSemmanticException(ExceptionCode.ObjectMissingRequiredElement, "ItemMap", "Source Id");
            }

            if (string.IsNullOrWhiteSpace(this.targetId))
            {
                throw new SdmxSemmanticException(ExceptionCode.ObjectMissingRequiredElement, "ItemMap", "Target Id");
            }

            this.sourceId = ValidationUtil.CleanAndValidateId(this.sourceId, true);
            this.targetId = ValidationUtil.CleanAndValidateId(this.targetId, true);
        }

        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}