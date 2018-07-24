// -----------------------------------------------------------------------
// <copyright file="RegistrationXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    using QueryableDataSourceType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry.QueryableDataSourceType;

    /// <summary>
    ///     The registration xml bean builder.
    /// </summary>
    public class RegistrationXmlBuilder : AbstractAssembler, IBuilder<RegistrationType, IRegistrationObject>
    {
        /// <summary>
        ///     Build a <see cref="RegistrationType" /> from <paramref name="buildFrom" /> and return it
        /// </summary>
        /// <param name="buildFrom">
        ///     The <see cref="IRegistrationObject" />
        /// </param>
        /// <returns>
        ///     The <see cref="RegistrationType" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="buildFrom"/> is <see langword="null" />.</exception>
        public virtual RegistrationType Build(IRegistrationObject buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            var returnType = new RegistrationType { id = buildFrom.Id };
            if (buildFrom.IndexAttribtues.IsSet())
            {
                returnType.indexAttributes = buildFrom.IndexAttribtues.IsTrue;
            }

            if (buildFrom.IndexDataset.IsSet())
            {
                returnType.indexDataSet = buildFrom.IndexDataset.IsTrue;
            }

            if (buildFrom.IndexReportingPeriod.IsSet())
            {
                returnType.indexReportingPeriod = buildFrom.IndexReportingPeriod.IsTrue;
            }

            if (buildFrom.IndexTimeseries.IsSet())
            {
                returnType.indexTimeSeries = buildFrom.IndexTimeseries.IsTrue;
            }

            var provisionAgreementRefType = new ProvisionAgreementRefType();
            (returnType.ProvisionAgreement = new ProvisionAgreementReferenceType()).SetTypedRef(
                provisionAgreementRefType);

            this.SetReference(provisionAgreementRefType, buildFrom.ProvisionAgreementRef);
            if (buildFrom.DataSource != null)
            {
                var dataSourceType = new DataSourceType();
                returnType.Datasource = dataSourceType;
                IDataSource dataSource = buildFrom.DataSource;
                var dataUrl = dataSource.DataUrl;
                if (dataSource.SimpleDatasource)
                {
                    var simpleDataSource = dataUrl;
                    dataSourceType.SimpleDataSource.Add(simpleDataSource);
                }
                else
                {
                    var queryableDataSource = new QueryableDataSourceType();
                    dataSourceType.QueryableDataSource.Add(queryableDataSource);
                    queryableDataSource.DataURL = dataUrl;
                    if (dataSource.WsdlUrl != null)
                    {
                        queryableDataSource.WSDLURL = dataSource.WsdlUrl;
                    }

                    if (dataSource.WadlUrl != null)
                    {
                        queryableDataSource.WADLURL = dataSource.WadlUrl;
                    }

                    if (dataSource.RESTDatasource)
                    {
                        queryableDataSource.isRESTDatasource = true;
                        queryableDataSource.isWebServiceDatasource = false;
                    }
                    else if (dataSource.WebServiceDatasource)
                    {
                        queryableDataSource.isWebServiceDatasource = true;
                        queryableDataSource.isRESTDatasource = false;
                    }
                }
            }

            if (buildFrom.LastUpdated != null)
            {
                returnType.lastUpdated = buildFrom.LastUpdated.Date;
            }

            if (buildFrom.ValidFrom != null)
            {
                returnType.validFrom = buildFrom.ValidFrom.Date;
            }

            if (buildFrom.ValidTo != null)
            {
                returnType.validTo = buildFrom.ValidTo.Date;
            }

            return returnType;
        }
    }
}