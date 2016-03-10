// -----------------------------------------------------------------------
// <copyright file="AgencyCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    using OrganisationType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.OrganisationType;

    /// <summary>
    ///     The agency core.
    /// </summary>
    [Serializable]
    public class AgencyCore : OrganisationCore<IAgency>, IAgency
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyCore" /> class.
        /// </summary>
        /// <param name="agencyMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AgencyCore(IAgencyMutableObject agencyMutableObject, IAgencyScheme parent)
            : base(agencyMutableObject, parent)
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyCore" /> class.
        /// </summary>
        /// <param name="agency">
        ///     The agency.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AgencyCore(AgencyType agency, IAgencyScheme parent)
            : base(agency, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency), parent)
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyCore" /> class.
        /// </summary>
        /// <param name="organisationType">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AgencyCore(OrganisationType organisationType, IAgencyScheme parent)
            : base(
                organisationType, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency), 
                organisationType.CollectorContact, 
                organisationType.id, 
                organisationType.uri, 
                organisationType.Name, 
                organisationType.Description, 
                organisationType.Annotations, 
                parent)
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyCore" /> class.
        /// </summary>
        /// <param name="agencyType">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public AgencyCore(Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.AgencyType agencyType, IAgencyScheme parent)
            : base(
                agencyType, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Agency), 
                agencyType.CollectorContact, 
                agencyType.id, 
                agencyType.uri, 
                agencyType.Name, 
                null, 
                null, 
                parent)
        {
        }

        /// <summary>
        ///     Gets the full id.
        /// </summary>
        public virtual string FullId
        {
            get
            {
                var parent = this.MaintainableParent;
                if (parent.DefaultScheme)
                {
                    return this.Id;
                }

                return parent.AgencyId + "." + this.Id;
            }
        }

        public IAgencyScheme GetMaintainableParent
        {
            get
            {
                return (IAgencyScheme)base.MaintainableParent;
            }
        }

        /// <summary>
        /// </summary>
        public new IAgencyScheme MaintainableParent
        {
            get
            {
                return (IAgencyScheme)base.MaintainableParent;
            }
        }

        /// <summary>
        ///     Gets the urn.
        /// </summary>
        public override Uri Urn
        {
            get
            {
                return new Uri(this.StructureType.UrnPrefix + this.FullId);
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject != null && sdmxObject.StructureType.EnumType == SdmxStructureEnumType.Agency)
            {
                var that = (IAgency)sdmxObject;
                if (!ObjectUtil.Equivalent(this.FullId, that.FullId))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        protected internal override void ValidateId(bool startWithIntAllowed)
        {
            // Not allowed to start with an integer
            base.ValidateId(false);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        ////////////VALIDATION                                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}