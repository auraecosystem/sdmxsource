// -----------------------------------------------------------------------
// <copyright file="AgencySchemeMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///     The agency scheme mutable core.
    /// </summary>
    [Serializable]
    public class AgencySchemeMutableCore : ItemSchemeMutableCore<IAgencyMutableObject, IAgency, IAgencyScheme>, 
                                           IAgencySchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencySchemeMutableCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        public AgencySchemeMutableCore(IAgencyScheme agencyScheme)
            : base(agencyScheme)
        {
            foreach (IAgency acy in agencyScheme.Items)
            {
                this.AddItem(new AgencyMutableCore(acy));
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencySchemeMutableCore" /> class.
        /// </summary>
        public AgencySchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AgencyScheme))
        {
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IAgencyScheme ImmutableInstance
        {
            get
            {
                return new AgencySchemeCore(this);
            }
        }

        public override IAgencyMutableObject CreateItem(string id, string name)
        {
            IAgencyMutableObject acy = new AgencyMutableCore();
            acy.Id = id;
            acy.AddName("en", name);
            this.AddItem(acy);
            return acy;
        }

        /*
         public override IAgencyScheme ImmutableInstance {
          get {
                return new AgencySchemeCore(this);
            }
        }


         IMaintainableObject IMaintainableObject.ImmutableInstance
        {
            get { return ImmutableInstance; }
        } ^^^ */
    }
}