// -----------------------------------------------------------------------
// <copyright file="ConceptSchemeSuperObjectBuilder.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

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
    ///     ConceptSchemeSuperObjectBuilder
    /// </summary>
    public class ConceptSchemeSuperObjectBuilder : StructureBuilder<IConceptSchemeSuperObject, IConceptSchemeObject>
    {
        // @Autowired
        private CodelistSuperBeanBuilder _codelistSuperBeanBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="codelistSuperBeanBuilder">The codelist super bean builder.</param>
        public ConceptSchemeSuperObjectBuilder(CodelistSuperBeanBuilder codelistSuperBeanBuilder)
        {
            _codelistSuperBeanBuilder = codelistSuperBeanBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeSuperObjectBuilder" /> class.
        /// </summary>
        public ConceptSchemeSuperObjectBuilder()
            : this(new CodelistSuperBeanBuilder())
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
        public IConceptSchemeSuperObject Build(
            IConceptSchemeObject buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var superBeanRetrievalManager = new InMemorySdmxSuperObjectRetrievalManager(existingBeans);

            var codelistMap = new Dictionary<IConceptObject, ICodelistSuperObject>();
            foreach (var conceptObject in buildFrom.Items)
            {
                if (conceptObject.CoreRepresentation != null && conceptObject.CoreRepresentation.Representation != null)
                {
                    var codelistRef = conceptObject.CoreRepresentation.Representation;

                    var codelistSuperBean = superBeanRetrievalManager.GetCodelistSuperBean(codelistRef);
                    if (codelistSuperBean == null)
                    {
                        var codelist = retrievalManager.GetIdentifiableObject<ICodelistObject>(codelistRef);
                        codelistSuperBean = _codelistSuperBeanBuilder.Build(codelist);
                        existingBeans.AddCodelist(codelistSuperBean);
                        if (codelistSuperBean == null)
                        {
                            throw new CrossReferenceException(conceptObject.CoreRepresentation.Representation);
                        }
                    }

                    codelistMap.Add(conceptObject, codelistSuperBean);
                }
            }

            return new ConceptSchemeSuperObject(buildFrom, codelistMap);
        }

        // Spring Controlled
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