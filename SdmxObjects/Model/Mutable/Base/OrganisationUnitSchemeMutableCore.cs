// -----------------------------------------------------------------------
// <copyright file="OrganisationUnitSchemeMutableCore.cs" company="EUROSTAT">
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
    ///     The organisation unit scheme mutable core.
    /// </summary>
    [Serializable]
    public class OrganisationUnitSchemeMutableCore :
        ItemSchemeMutableCore<IOrganisationUnitMutableObject, IOrganisationUnit, IOrganisationUnitSchemeObject>, 
        IOrganisationUnitSchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitSchemeMutableCore" /> class.
        /// </summary>
        /// <param name="organisationUnitSchemeObject">
        ///     The organisationUnitSchemeObject.
        /// </param>
        public OrganisationUnitSchemeMutableCore(IOrganisationUnitSchemeObject organisationUnitSchemeObject)
            : base(organisationUnitSchemeObject)
        {
            foreach (IOrganisationUnit organisationUnit in organisationUnitSchemeObject.Items)
            {
                this.AddItem(new OrganisationUnitMutableCore(organisationUnit));

                // organisationUnits.add(new OrganisationUnitMutableCore(organisationUnit));
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitSchemeMutableCore" /> class.
        /// </summary>
        public OrganisationUnitSchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme))
        {
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IOrganisationUnitSchemeObject ImmutableInstance
        {
            get
            {
                return new OrganisationUnitSchemeObjectCore(this);
            }
        }

        /// <summary>
        /// Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>
        /// The created item
        /// </returns>
        public override IOrganisationUnitMutableObject CreateItem(string id, string name)
        {
            IOrganisationUnitMutableObject orgUnit = new OrganisationUnitMutableCore();
            orgUnit.Id = id;
            orgUnit.AddName("en", name);
            AddItem(orgUnit);
            return orgUnit;
        }
    }
}