// -----------------------------------------------------------------------
// <copyright file="AgencySchemeXmlBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The agency scheme xml bean builder.
    /// </summary>
    public class AgencySchemeXmlBuilder : ItemSchemeAssembler, IBuilder<AgencySchemeType, IAgencyScheme>
    {
        /// <summary>
        ///     The organisation xml assembler.
        /// </summary>
        private readonly OrganisationXmlAssembler organisationXmlAssembler = new OrganisationXmlAssembler();

                                                  // TODO: In java the field is not instantieted

        /// <summary>
        ///     Builds and returns the
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="AgencySchemeType" />.
        /// </returns>
        public virtual AgencySchemeType Build(IAgencyScheme buildFrom)
        {
            var returnType = new AgencySchemeType();
            this.AssembleItemScheme(returnType, buildFrom);
            if (buildFrom.Items != null)
            {
                foreach (IAgency currentBean in buildFrom.Items)
                {
                    var agencyType = new Agency();
                    returnType.Item.Add(agencyType);
                    organisationXmlAssembler.Assemble(agencyType, currentBean);
                    this.AssembleNameable(agencyType.Content, currentBean);
                }
            }

            return returnType;
        }
    }
}