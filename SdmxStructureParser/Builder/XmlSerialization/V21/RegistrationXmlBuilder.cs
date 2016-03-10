// -----------------------------------------------------------------------
// <copyright file="RegistrationXmlBuilder.cs" company="EUROSTAT">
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
        public virtual RegistrationType Build(IRegistrationObject buildFrom)
        {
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
                        queryableDataSource.WADLURL = dataSource.WsdlUrl;
                    }

                    if (dataSource.WadlUrl != null)
                    {
                        queryableDataSource.WSDLURL = dataSource.WadlUrl;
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