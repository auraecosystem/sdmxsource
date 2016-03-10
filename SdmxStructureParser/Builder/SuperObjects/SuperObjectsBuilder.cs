// -----------------------------------------------------------------------
// <copyright file="SuperObjectsBuilder.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     SuperObjectsBuilder
    /// </summary>
    public class SuperObjectsBuilder : ISuperObjectsBuilder
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(FileUtil));

        // @Autowired
        private readonly CategorySchemeSuperBeanBuilder _categorySchemeSuperBeanBuilder;

        // @Autowired
        private readonly CodelistSuperBeanBuilder _codelistSuperBeanBuilder;

        // @Autowired
        private readonly ConceptSchemeSuperObjectBuilder _conceptSchemeSuperObjectBuilder;

        // @Autowired
        private readonly DataflowSuperObjectBuilder _dataflowSuperObjectBuilder;

        // @Autowired
        private readonly DataStructureSuperObjectBuilder _dataStructureSuperObjectBuilder;

        // @Autowired
        private readonly HierarchicalCodelistSuperObjectBuilder _hierarchicalCodelistSuperObjectBuilder;

        // @Autowired
        private readonly ProcessSuperObjectBuilder _processSuperObjectBuilder;

        // @Autowired
        private readonly ProvisionSuperObjectBuilder _provisionSuperObjectBuilder;

        // @Autowired
        private readonly RegistrationSuperObjectBuilder _registrationSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObjectsBuilder" /> class.
        /// </summary>
        /// <param name="categorySchemeSuperBeanBuilder">The category scheme super bean builder.</param>
        /// <param name="codelistSuperBeanBuilder">The codelist super bean builder.</param>
        /// <param name="conceptSchemeSuperObjectBuilder">The concept scheme super object builder.</param>
        /// <param name="dataflowSuperObjectBuilder">The dataflow super object builder.</param>
        /// <param name="dataStructureSuperObjectBuilder">The data structure super object builder.</param>
        /// <param name="hierarchicalCodelistSuperObjectBuilder">The hierarchical codelist super object builder.</param>
        /// <param name="provisionSuperObjectBuilder">The provision super object builder.</param>
        /// <param name="processSuperObjectBuilder">The process super object builder.</param>
        /// <param name="registrationSuperObjectBuilder">The registration super object builder.</param>
        public SuperObjectsBuilder(
            CategorySchemeSuperBeanBuilder categorySchemeSuperBeanBuilder, 
            CodelistSuperBeanBuilder codelistSuperBeanBuilder, 
            ConceptSchemeSuperObjectBuilder conceptSchemeSuperObjectBuilder, 
            DataflowSuperObjectBuilder dataflowSuperObjectBuilder, 
            DataStructureSuperObjectBuilder dataStructureSuperObjectBuilder, 
            HierarchicalCodelistSuperObjectBuilder hierarchicalCodelistSuperObjectBuilder, 
            ProvisionSuperObjectBuilder provisionSuperObjectBuilder, 
            ProcessSuperObjectBuilder processSuperObjectBuilder, 
            RegistrationSuperObjectBuilder registrationSuperObjectBuilder)
        {
            _categorySchemeSuperBeanBuilder = categorySchemeSuperBeanBuilder;
            _codelistSuperBeanBuilder = codelistSuperBeanBuilder;
            _conceptSchemeSuperObjectBuilder = conceptSchemeSuperObjectBuilder;
            _dataflowSuperObjectBuilder = dataflowSuperObjectBuilder;
            _dataStructureSuperObjectBuilder = dataStructureSuperObjectBuilder;
            _hierarchicalCodelistSuperObjectBuilder = hierarchicalCodelistSuperObjectBuilder;
            _provisionSuperObjectBuilder = provisionSuperObjectBuilder;
            _processSuperObjectBuilder = processSuperObjectBuilder;
            _registrationSuperObjectBuilder = registrationSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObjectsBuilder" /> class.
        /// </summary>
        public SuperObjectsBuilder()
            : this(
                new CategorySchemeSuperBeanBuilder(), 
                new CodelistSuperBeanBuilder(), 
                new ConceptSchemeSuperObjectBuilder(), 
                new DataflowSuperObjectBuilder(), 
                new DataStructureSuperObjectBuilder(), 
                new HierarchicalCodelistSuperObjectBuilder(), 
                new ProvisionSuperObjectBuilder(), 
                new ProcessSuperObjectBuilder(), 
                new RegistrationSuperObjectBuilder())
        {
        }

        public ISuperObjects Build(ISdmxObjects buildFrom)
        {
            return Build(buildFrom, null, new InMemoryRetrievalManager(buildFrom));
        }

        public ISuperObjects Build(
            ISdmxObjects buildFrom, 
            ISuperObjects existingObjects, 
            ISdmxObjectRetrievalManager retrievalManager)
        {
            _log.Debug("Build Superbeans: Create LocalRetrievalManager");

            if (existingObjects == null)
            {
                existingObjects = new SuperObjects();
            }

            foreach (var categoryScheme in buildFrom.CategorySchemes)
            {
                _log.Debug("Build SuperBean: " + categoryScheme.Urn);
                existingObjects.AddCategoryScheme(_categorySchemeSuperBeanBuilder.Build(categoryScheme));
            }

            foreach (var codelistObject in buildFrom.Codelists)
            {
                _log.Debug("Build SuperBean: " + codelistObject.Urn);
                existingObjects.AddCodelist(_codelistSuperBeanBuilder.Build(codelistObject));
            }

            foreach (var conceptSchemeObject in buildFrom.ConceptSchemes)
            {
                _log.Debug("Build SuperBean: " + conceptSchemeObject.Urn);
                existingObjects.AddConceptScheme(
                    _conceptSchemeSuperObjectBuilder.Build(conceptSchemeObject, retrievalManager, existingObjects));
            }

            foreach (var dataflowObject in buildFrom.Dataflows)
            {
                _log.Debug("Build SuperBean: " + dataflowObject.Urn);
                existingObjects.AddDataflow(
                    _dataflowSuperObjectBuilder.Build(dataflowObject, retrievalManager, existingObjects));
            }

            foreach (var dataStructureObject in buildFrom.DataStructures)
            {
                _log.Debug("Build SuperBean: " + dataStructureObject.Urn);
                existingObjects.AddDataStructure(
                    _dataStructureSuperObjectBuilder.Build(dataStructureObject, retrievalManager, existingObjects));
            }

            foreach (var hierarchicalCodelistObject in buildFrom.HierarchicalCodelists)
            {
                _log.Debug("Build SuperBean: " + hierarchicalCodelistObject.Urn);
                existingObjects.AddHierarchicalCodelist(
                    _hierarchicalCodelistSuperObjectBuilder.Build(hierarchicalCodelistObject, retrievalManager));
            }

            foreach (var provisionAgreementObject in buildFrom.ProvisionAgreements)
            {
                _log.Debug("Build SuperBean: " + provisionAgreementObject.Urn);
                existingObjects.AddProvision(
                    _provisionSuperObjectBuilder.Build(provisionAgreementObject, retrievalManager, existingObjects));
            }

            foreach (var processObject in buildFrom.Processes)
            {
                _log.Debug("Build SuperBean: " + processObject.Urn);
                existingObjects.AddProcess(_processSuperObjectBuilder.Build(processObject, retrievalManager));
            }

            foreach (var registration in buildFrom.Registrations)
            {
                _log.Debug("Build SuperBean: " + registration.Urn);
                existingObjects.AddRegistration(
                    _registrationSuperObjectBuilder.Build(registration, retrievalManager, existingObjects));
            }

            return existingObjects;
        }
    }
}