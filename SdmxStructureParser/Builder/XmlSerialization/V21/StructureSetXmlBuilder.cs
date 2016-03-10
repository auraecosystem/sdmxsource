// -----------------------------------------------------------------------
// <copyright file="StructureSetXmlBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The structure set xml bean builder.
    /// </summary>
    public class StructureSetXmlBuilder : MaintainableAssembler, IBuilder<StructureSetType, IStructureSetObject>
    {
        /// <summary>
        ///     The category scheme map bean assembler bean.
        /// </summary>
        private readonly CategorySchemeMapAssembler _categorySchemeMapAssemblerBean = new CategorySchemeMapAssembler();

        /// <summary>
        ///     The codelist map bean assembler bean.
        /// </summary>
        private readonly CodelistMapAssembler _codelistMapAssemblerBean = new CodelistMapAssembler();

        /// <summary>
        ///     The concept scheme map bean assembler bean.
        /// </summary>
        private readonly ConceptSchemeMapAssembler _conceptSchemeMapAssemblerBean = new ConceptSchemeMapAssembler();

        /// <summary>
        ///     The organisation scheme map bean assembler bean.
        /// </summary>
        private readonly OrganisationSchemeMapAssembler _organisationSchemeMapAssemblerBean =
            new OrganisationSchemeMapAssembler();

        /// <summary>
        ///     The structure map bean assembler bean.
        /// </summary>
        private readonly StructureMapAssembler _structureMapAssemblerBean = new StructureMapAssembler();

        /// <summary>
        ///     Build a <see cref="StructureSetType" /> from <paramref name="buildFrom" /> and return it
        /// </summary>
        /// <param name="buildFrom">
        ///     The <see cref="IStructureSetObject" />
        /// </param>
        /// <returns>
        ///     The <see cref="StructureSetType" />.
        /// </returns>
        public virtual StructureSetType Build(IStructureSetObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new StructureSetType();

            // Populate it from inherited super
            this.AssembleMaintainable(builtObj, buildFrom);

            // Populate it using this class's specifics
            foreach (IOrganisationSchemeMapObject eachOrganisationMapBean in buildFrom.OrganisationSchemeMapList)
            {
                var newOrganisationSchemeMapType = new OrganisationSchemeMapType();
                builtObj.OrganisationSchemeMap.Add(newOrganisationSchemeMapType);
                this._organisationSchemeMapAssemblerBean.Assemble(newOrganisationSchemeMapType, eachOrganisationMapBean);
            }

            foreach (ICategorySchemeMapObject eachCategoryMapBean in buildFrom.CategorySchemeMapList)
            {
                var newCategorySchemeMapType = new CategorySchemeMapType();
                builtObj.CategorySchemeMap.Add(newCategorySchemeMapType);
                this._categorySchemeMapAssemblerBean.Assemble(newCategorySchemeMapType, eachCategoryMapBean);
            }

            foreach (IConceptSchemeMapObject eachConceptMapBean in buildFrom.ConceptSchemeMapList)
            {
                var newConceptSchemeMapType = new ConceptSchemeMapType();
                builtObj.ConceptSchemeMap.Add(newConceptSchemeMapType);
                this._conceptSchemeMapAssemblerBean.Assemble(newConceptSchemeMapType, eachConceptMapBean);
            }

            // TODO RSG REPORTING TAXONOMY MAP CURRENTLY NOT YET IN MODEL ###
            foreach (ICodelistMapObject eachCodelistMapBean in buildFrom.CodelistMapList)
            {
                var newCodelistMapType = new CodelistMapType();
                builtObj.CodelistMap.Add(newCodelistMapType);
                this._codelistMapAssemblerBean.Assemble(newCodelistMapType, eachCodelistMapBean);
            }

            /* foreach */
            foreach (IStructureMapObject eachStructureMapBean in buildFrom.StructureMapList)
            {
                var newStructureMapType = new StructureMapType();
                builtObj.StructureMap.Add(newStructureMapType);
                this._structureMapAssemblerBean.Assemble(newStructureMapType, eachStructureMapBean);
            }

            return builtObj;
        }
    }
}