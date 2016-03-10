// -----------------------------------------------------------------------
// <copyright file="ConceptSuperObjectBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     ConceptSuperObjectBuilder
    /// </summary>
    public class ConceptSuperObjectBuilder : StructureBuilder<IConceptSuperObject, IConceptObject>
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ConceptSuperObjectBuilder));

        // @Autowired
        private CodelistSuperBeanBuilder _codelistSuperBeanBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="codelistSuperBeanBuilder">The codelist super bean builder.</param>
        public ConceptSuperObjectBuilder(CodelistSuperBeanBuilder codelistSuperBeanBuilder)
        {
            _codelistSuperBeanBuilder = codelistSuperBeanBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSuperObjectBuilder" /> class.
        /// </summary>
        public ConceptSuperObjectBuilder()
            : this(new CodelistSuperBeanBuilder())
        {
        }

        public IConceptSuperObject Build(
            IConceptObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            ICodelistSuperObject codelistSuperBean = null;
            if (buildFrom.CoreRepresentation != null && buildFrom.CoreRepresentation.Representation != null)
            {
                var codelistRef = buildFrom.CoreRepresentation.Representation;

                _log.Debug("get codelist super bean : " + codelistRef);

                codelistSuperBean = superBeanRetrievalManager.GetCodelistSuperBean(codelistRef);
                if (codelistSuperBean == null)
                {
                    _log.Debug("no existing super bean found build new : " + codelistRef);
                    var codelist = retrievalManager.GetIdentifiableObject<ICodelistObject>(codelistRef);

                    if (codelist == null)
                    {
                        throw new CrossReferenceException(buildFrom.CoreRepresentation.Representation);
                    }

                    codelistSuperBean = _codelistSuperBeanBuilder.Build(codelist);

                    _log.Debug("codelist super bean built");
                    existingBeans.AddCodelist(codelistSuperBean);
                }
            }

            return new ConceptSuperObject(buildFrom, codelistSuperBean);
        }

        /// <summary>
        ///     Sets the codelist super bean builder.
        /// </summary>
        /// <param name="codelistSuperBeanBuilder">The codelist super bean builder.</param>
        public void SetCodelistSuperBeanBuilder(CodelistSuperBeanBuilder codelistSuperBeanBuilder)
        {
            this._codelistSuperBeanBuilder = codelistSuperBeanBuilder;
        }
    }
}