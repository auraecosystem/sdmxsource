// -----------------------------------------------------------------------
// <copyright file="ProvisionSuperObjectBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     ProvisionSuperObjectBuilder
    /// </summary>
    public class ProvisionSuperObjectBuilder :
        StructureBuilder<IProvisionAgreementSuperObject, IProvisionAgreementObject>
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ProvisionSuperObjectBuilder));

        // @Autowired 
        private readonly DataflowSuperObjectBuilder _dataflowSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="dataflowSuperObjectBuilder">The dataflow super object builder.</param>
        public ProvisionSuperObjectBuilder(DataflowSuperObjectBuilder dataflowSuperObjectBuilder)
        {
            _dataflowSuperObjectBuilder = dataflowSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionSuperObjectBuilder" /> class.
        /// </summary>
        public ProvisionSuperObjectBuilder()
            : this(new DataflowSuperObjectBuilder())
        {
        }

        /// <summary>
        ///     Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <param name="existingBeans">The existing beans.</param>
        /// <returns></returns>
        /// <exception cref="CrossReferenceException">
        /// </exception>
        public IProvisionAgreementSuperObject Build(
            IProvisionAgreementObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            var dataflowRef = buildFrom.StructureUseage;

            _log.Debug("Build provision, resolve dataflow ref: " + dataflowRef);

            var dataflowSuperBean = superBeanRetrievalManager.GetDataflowSuperBean(dataflowRef);

            if (dataflowSuperBean == null)
            {
                _log.Debug("Dataflow ref super bean not found, build new: " + dataflowRef);
                var dataflow = retrievalManager.GetIdentifiableObject<IDataflowObject>(dataflowRef);
                if (dataflow == null)
                {
                    throw new CrossReferenceException(buildFrom.StructureUseage);
                }

                dataflowSuperBean = _dataflowSuperObjectBuilder.Build(dataflow, retrievalManager, existingBeans);
                existingBeans.AddDataflow(dataflowSuperBean);
            }

            var dataProvider = retrievalManager.GetIdentifiableObject<IDataProvider>(buildFrom.DataproviderRef);
            if (dataProvider == null)
            {
                throw new CrossReferenceException(buildFrom.DataproviderRef);
            }

            return new ProvisionAgreementSuperObject(buildFrom, dataflowSuperBean, dataProvider);
        }
    }
}