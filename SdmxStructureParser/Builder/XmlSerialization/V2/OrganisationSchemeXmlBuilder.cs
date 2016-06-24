// -----------------------------------------------------------------------
// <copyright file="OrganisationSchemeXmlBuilder.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The organisation scheme xml bean builder.
    /// </summary>
    public class OrganisationSchemeXmlBuilder : AbstractBuilder, IBuilder<OrganisationSchemeType, IDataProviderScheme>, IBuilder<OrganisationSchemeType, IDataConsumerScheme>, IBuilder<OrganisationSchemeType, IAgencyScheme>, IBuilder<OrganisationSchemeType, IOrganisationUnitSchemeObject>
    {
        /// <summary>
        ///     The organisation role xml bean builder.
        /// </summary>
        private readonly IBuilder<OrganisationType, IOrganisation> _organisationRoleXmlBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationSchemeXmlBuilder" /> class.
        /// </summary>
        /// <param name="builderFactory">The builder factory.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="builderFactory" /> is null.</exception>
        /// <remarks>Used by <see cref="XmlBuilderFactoryV2"/></remarks>
        public OrganisationSchemeXmlBuilder(IBuilderFactory builderFactory)
        {
            if (builderFactory == null)
            {
                throw new ArgumentNullException("builderFactory");
            }

            this._organisationRoleXmlBuilder = builderFactory.GetBuilder<OrganisationType, IOrganisation>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationSchemeXmlBuilder" /> class.
        /// </summary>
        /// <param name="organisationRoleXmlBuilder">The organisation role XML builder.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="organisationRoleXmlBuilder"/> is null</exception>
        public OrganisationSchemeXmlBuilder(IBuilder<OrganisationType, IOrganisation> organisationRoleXmlBuilder)
        {
            if (organisationRoleXmlBuilder == null)
            {
                throw new ArgumentNullException("organisationRoleXmlBuilder");
            }

            this._organisationRoleXmlBuilder = organisationRoleXmlBuilder;
        }

        /// <summary>
        ///     Build <see cref="OrganisationSchemeType" /> from <paramref name="dataProviderSchemeBean" />.
        /// </summary>
        /// <param name="dataProviderSchemeBean">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="OrganisationSchemeType" /> from <paramref name="dataProviderSchemeBean" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="dataProviderSchemeBean"/> is <see langword="null" />.</exception>
        public OrganisationSchemeType Build(IDataProviderScheme dataProviderSchemeBean)
        {
            if (dataProviderSchemeBean == null)
            {
                throw new ArgumentNullException("dataProviderSchemeBean");
            }

            OrganisationSchemeType builtObj = this.GetOrganisationSchemeType(dataProviderSchemeBean);
            if (dataProviderSchemeBean.Items.Count > 0)
            {
                var type = new DataProvidersType();
                builtObj.DataProviders.Add(type);

                /* foreach */
                foreach (IDataProvider currentDc in dataProviderSchemeBean.Items)
                {
                    type.DataProvider.Add(this._organisationRoleXmlBuilder.Build(currentDc));
                }
            }

            return builtObj;
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="dataConsumerScheme">
        ///     The data consumer scheme.
        /// </param>
        /// <returns>
        ///     The <see cref="OrganisationSchemeType" /> .
        /// </returns>
        public OrganisationSchemeType Build(IDataConsumerScheme dataConsumerScheme)
        {
            OrganisationSchemeType builtObj = this.GetOrganisationSchemeType(dataConsumerScheme);
            if (dataConsumerScheme.Items.Count > 0)
            {
                var dataConsumersType = new DataConsumersType();
                builtObj.DataConsumers.Add(dataConsumersType);

                /* foreach */
                foreach (IDataConsumer currentDc in dataConsumerScheme.Items)
                {
                    dataConsumersType.DataConsumer.Add(this._organisationRoleXmlBuilder.Build(currentDc));
                }
            }

            return builtObj;
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="agencySchemeBean">
        ///     The agency scheme bean.
        /// </param>
        /// <returns>
        ///     The <see cref="OrganisationSchemeType" /> .
        /// </returns>
        public OrganisationSchemeType Build(IAgencyScheme agencySchemeBean)
        {
            OrganisationSchemeType builtObj = this.GetOrganisationSchemeType(agencySchemeBean);
            if (agencySchemeBean.Items.Count > 0)
            {
                var type = new AgenciesType();
                builtObj.Agencies.Add(type);

                /* foreach */
                foreach (IAgency currentBean in agencySchemeBean.Items)
                {
                    type.Agency.Add(this._organisationRoleXmlBuilder.Build(currentBean));
                }
            }

            return builtObj;
        }

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="currentBean">The organisation unit scheme object.</param>
        /// <returns>The <see cref="OrganisationSchemeType" /> .</returns>
        /// <exception cref="SdmxNotImplementedException">Not implemented.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="currentBean"/> is <see langword="null" />.</exception>
        public OrganisationSchemeType Build(IOrganisationUnitSchemeObject currentBean)
        {
            if (currentBean == null)
            {
                throw new ArgumentNullException("currentBean");
            }

            throw new SdmxNotImplementedException(ExceptionCode.Unsupported,  currentBean.StructureType.StructureType);
        }

        /// <summary>
        ///     Gets organisation scheme type.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="OrganisationSchemeType" /> .
        /// </returns>
        private OrganisationSchemeType GetOrganisationSchemeType(IMaintainableObject buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            var builtObj = new OrganisationSchemeType();

            string value = buildFrom.AgencyId;
            if (!string.IsNullOrWhiteSpace(value))
            {
                builtObj.agencyID = buildFrom.AgencyId;
            }

            string value1 = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(value1))
            {
                builtObj.id = buildFrom.Id;
            }

            if (buildFrom.Uri != null)
            {
                builtObj.uri = buildFrom.Uri;
            }
            else if (buildFrom.StructureUrl != null)
            {
                builtObj.uri = buildFrom.StructureUrl;
            }
            else if (buildFrom.ServiceUrl != null)
            {
                builtObj.uri = buildFrom.StructureUrl;
            }

            if (ObjectUtil.ValidString(buildFrom.Urn))
            {
                builtObj.urn = buildFrom.Urn;
            }

            string value2 = buildFrom.Version;
            if (!string.IsNullOrWhiteSpace(value2))
            {
                builtObj.version = buildFrom.Version;
            }

            if (buildFrom.StartDate != null)
            {
                builtObj.validFrom = buildFrom.StartDate.Date;
            }

            if (buildFrom.EndDate != null)
            {
                builtObj.validTo = buildFrom.EndDate.Date;
            }

            IList<ITextTypeWrapper> names = buildFrom.Names;
            if (ObjectUtil.ValidCollection(names))
            {
                builtObj.Name = this.GetTextType(names);
            }

            IList<ITextTypeWrapper> descriptions = buildFrom.Descriptions;
            if (ObjectUtil.ValidCollection(descriptions))
            {
                builtObj.Description = this.GetTextType(descriptions);
            }

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            if (buildFrom.IsExternalReference.IsSet())
            {
                builtObj.isExternalReference = buildFrom.IsExternalReference.IsTrue;
            }

            if (buildFrom.IsFinal.IsSet())
            {
                builtObj.isFinal = buildFrom.IsFinal.IsTrue;
            }

            return builtObj;
        }
    }
}