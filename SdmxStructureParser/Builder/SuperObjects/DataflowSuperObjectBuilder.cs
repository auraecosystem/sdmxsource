// -----------------------------------------------------------------------
// <copyright file="DataflowSuperObjectBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     DataflowSuperObjectBuilder
    /// </summary>
    public class DataflowSuperObjectBuilder : StructureBuilder<IDataflowSuperObject, IDataflowObject>
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(DataflowSuperObjectBuilder));

        private readonly DataStructureSuperObjectBuilder _dataStructureSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="_dataStructureSuperObjectBuilder">The data structure super bean builder.</param>
        public DataflowSuperObjectBuilder(DataStructureSuperObjectBuilder _dataStructureSuperObjectBuilder)
        {
            this._dataStructureSuperObjectBuilder = _dataStructureSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataflowSuperObjectBuilder" /> class.
        /// </summary>
        public DataflowSuperObjectBuilder()
            : this(new DataStructureSuperObjectBuilder())
        {
        }

        /// <summary>
        ///     Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <param name="existingBeans">The existing beans.</param>
        /// <returns></returns>
        /// <exception cref="CrossReferenceException"></exception>
        public IDataflowSuperObject Build(
            IDataflowObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            var dsdRef = buildFrom.DataStructureRef;

            _log.Debug("Build Dataflow SuperBean. Get DSD Superbean :" + dsdRef);

            var kfSuperBean = superBeanRetrievalManager.GetDataStructureSuperBean(dsdRef);

            if (kfSuperBean == null)
            {
                _log.Debug("No existing dsd super bean found, build new");
                var keyFamily = retrievalManager.GetIdentifiableObject<IDataStructureObject>(dsdRef);
                if (keyFamily != null)
                {
                    kfSuperBean = _dataStructureSuperObjectBuilder.Build(keyFamily, retrievalManager, existingBeans);
                    existingBeans.AddDataStructure(kfSuperBean);
                }
                else
                {
                    throw new CrossReferenceException(buildFrom.DataStructureRef);
                }
            }

            return new DataflowSuperObject(buildFrom, kfSuperBean);
        }
    }
}