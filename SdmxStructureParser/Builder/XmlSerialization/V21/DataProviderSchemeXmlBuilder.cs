// -----------------------------------------------------------------------
// <copyright file="DataProviderSchemeXmlBuilder.cs" company="EUROSTAT">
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
    ///     The data provider scheme xml bean builder.
    /// </summary>
    public class DataProviderSchemeXmlBuilder : ItemSchemeAssembler, 
                                                IBuilder<DataProviderSchemeType, IDataProviderScheme>
    {
        /// <summary>
        ///     The organisation XML assembler
        /// </summary>
        private readonly OrganisationXmlAssembler _organisationXmlAssembler;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeXmlBuilder" /> class.
        /// </summary>
        public DataProviderSchemeXmlBuilder()
            : this(null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeXmlBuilder" /> class.
        /// </summary>
        /// <param name="organisationXmlAssembler">The organisation XML assembler.</param>
        public DataProviderSchemeXmlBuilder(OrganisationXmlAssembler organisationXmlAssembler)
        {
            this._organisationXmlAssembler = organisationXmlAssembler ?? new OrganisationXmlAssembler();
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="DataProviderSchemeType" />.
        /// </returns>
        public virtual DataProviderSchemeType Build(IDataProviderScheme buildFrom)
        {
            var returnType = new DataProviderSchemeType();

            if (buildFrom.Partial)
            {
                returnType.isPartial = true;
            }

            this.AssembleItemScheme(returnType, buildFrom);
            if (buildFrom.Items != null)
            {
                /* foreach */
                foreach (IDataProvider item in buildFrom.Items)
                {
                    var dataProviderType = new DataProvider();
                    returnType.Item.Add(dataProviderType);
                    _organisationXmlAssembler.Assemble(dataProviderType, item);
                    this.AssembleNameable(dataProviderType.Content, item);
                }
            }

            return returnType;
        }
    }
}