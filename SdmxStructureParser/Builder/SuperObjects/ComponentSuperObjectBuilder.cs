// -----------------------------------------------------------------------
// <copyright file="ComponentSuperObjectBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     ComponentSuperObjectBuilder
    /// </summary>
    /// <typeparam name="TK"></typeparam>
    /// <typeparam name="TV"></typeparam>
    public abstract class ComponentSuperObjectBuilder<TK, TV> : StructureBuilder<TK, TV>
        where TK : ISuperObject where TV : ISdmxObject
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ComponentSuperObjectBuilder<TK, TV>));

        // @Autowired
        private readonly CodelistSuperBeanBuilder _codelistSuperBeanBuilder;

        // @Autowired
        private readonly ConceptSuperObjectBuilder _conceptSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentSuperObjectBuilder{K, V}" /> class.
        /// </summary>
        /// <param name="conceptSuperObjectBuilder">The concept super bean builder.</param>
        /// <param name="codelistSuperBeanBuilder">The codelist super bean builder.</param>
        protected ComponentSuperObjectBuilder(
            ConceptSuperObjectBuilder conceptSuperObjectBuilder, 
            CodelistSuperBeanBuilder codelistSuperBeanBuilder)
        {
            _conceptSuperObjectBuilder = conceptSuperObjectBuilder;
            _codelistSuperBeanBuilder = codelistSuperBeanBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentSuperObjectBuilder{K, V}" /> class.
        /// </summary>
        protected ComponentSuperObjectBuilder()
            : this(new ConceptSuperObjectBuilder(), new CodelistSuperBeanBuilder())
        {
        }

        internal ICodelistSuperObject GetCodelist(
            IComponent componentBean, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            if (componentBean.HasCodedRepresentation())
            {
                var codelistRef = componentBean.Representation.Representation;

                _log.Debug("get codelist super bean : " + codelistRef);

                var codelistSuperBean = superBeanRetrievalManager.GetCodelistSuperBean(codelistRef);
                if (codelistSuperBean == null)
                {
                    var codelistBean = retrievalManager.GetIdentifiableObject<ICodelistObject>(codelistRef);

                    if (codelistBean == null)
                    {
                        throw new CrossReferenceException(componentBean.Representation.Representation);
                    }

                    _log.Debug("no existing super bean found build new : " + codelistBean.Urn);
                    codelistSuperBean = _codelistSuperBeanBuilder.Build(codelistBean);

                    existingBeans.AddCodelist(codelistSuperBean);
                }

                return codelistSuperBean;
            }

            _log.Debug("component is uncoded");
            return null;
        }

        internal IConceptSuperObject GetConcept(
            IComponent componentBean, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            var conceptRef = componentBean.ConceptRef;

            _log.Debug("get concept super bean : " + conceptRef);

            var conceptId = conceptRef.ChildReference.Id;

            // Return an existing super bean if you have one
            var csSuperBean = superBeanRetrievalManager.GetConceptSchemeSuperBean(conceptRef);
            if (csSuperBean != null)
            {
                _log.Debug("check existing concept scheme super bean : " + csSuperBean.Urn);
                foreach (var conceptSuperObject in csSuperBean.Concepts)
                {
                    if (conceptSuperObject.Id.Equals(conceptId))
                    {
                        _log.Debug("existing concept super bean found");
                        return conceptSuperObject;
                    }
                }
            }

            _log.Debug("No existing concept super bean found, build new from concept scheme bean");

            // Could not find an existing one.
            var conceptBean = retrievalManager.GetIdentifiableObject<IConceptObject>(conceptRef);
            if (conceptBean == null)
            {
                _log.Error("Could not find concept bean to build concept super bean from : " + conceptRef);
                throw new CrossReferenceException(conceptRef);
            }

            return _conceptSuperObjectBuilder.Build(conceptBean, retrievalManager, existingBeans);
        }
    }
}