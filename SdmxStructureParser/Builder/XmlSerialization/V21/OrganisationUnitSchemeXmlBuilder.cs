// -----------------------------------------------------------------------
// <copyright file="OrganisationUnitSchemeXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    using OrganisationUnit = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.OrganisationUnit;

    /// <summary>
    ///     The organisation unit scheme xml bean builder.
    /// </summary>
    public class OrganisationUnitSchemeXmlBuilder : ItemSchemeAssembler, 
                                                    IBuilder<OrganisationUnitSchemeType, IOrganisationUnitSchemeObject>
    {
        private readonly OrganisationXmlAssembler _organisationXmlAssembler = new OrganisationXmlAssembler();

        /// <summary>
        ///     Build a <see cref="OrganisationUnitSchemeType" /> from <paramref name="buildFrom" /> and return it
        /// </summary>
        /// <param name="buildFrom">
        ///     The <see cref="IOrganisationUnitSchemeObject" />
        /// </param>
        /// <returns>
        ///     The <see cref="OrganisationUnitSchemeType" />.
        /// </returns>
        public virtual OrganisationUnitSchemeType Build(IOrganisationUnitSchemeObject buildFrom)
        {
            var returnType = new OrganisationUnitSchemeType();
            this.AssembleItemScheme(returnType, buildFrom);
            if (buildFrom.Items != null)
            {
                /* foreach */
                foreach (IOrganisationUnit item in buildFrom.Items)
                {
                    var organisationUnitType = new OrganisationUnit();
                    returnType.Organisation.Add(organisationUnitType);
                    _organisationXmlAssembler.Assemble(organisationUnitType, item);
                    this.AssembleNameable(organisationUnitType.Content, item);
                    if (item.HasParentUnit)
                    {
                        LocalItemReferenceType parent = new LocalAgencyReferenceType();
                        parent.Ref = new LocalOrganisationUnitRefType();
                        parent.Ref.id = item.ParentUnit;
                        organisationUnitType.SetTypedParent(parent);
                    }
                }
            }

            return returnType;
        }
    }
}