// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistXmlBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The hierarchical codelist xml builder.
    /// </summary>
    public class HierarchicalCodelistXmlBuilder : MaintainableAssembler, 
                                                  IBuilder<HierarchicalCodelistType, IHierarchicalCodelistObject>
    {
        /// <summary>
        ///     The codelist ref bean assembler bean.
        /// </summary>
        private readonly CodelistRefAssembler _codelistRefAssemblerBean = new CodelistRefAssembler();

        /// <summary>
        ///     The hierarchy bean assembler bean.
        /// </summary>
        private readonly HierarchyAssembler _hierarchyAssemblerBean = new HierarchyAssembler();

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="HierarchicalCodelistType" />.
        /// </returns>
        public virtual HierarchicalCodelistType Build(IHierarchicalCodelistObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new HierarchicalCodelistType();

            // Populate it from inherited super
            this.AssembleMaintainable(builtObj, buildFrom);

            // Populate it using this class's specifics
            // Code refs
            foreach (ICodelistRef eachCodelistRef in buildFrom.CodelistRef)
            {
                var newCodelistRef = new IncludedCodelistReferenceType();
                builtObj.IncludedCodelist.Add(newCodelistRef);
                this._codelistRefAssemblerBean.Assemble(newCodelistRef, eachCodelistRef);
            }

            // Hierarchies
            if (buildFrom.Hierarchies != null)
            {
                /* foreach */
                foreach (IHierarchy eachHierarchy in buildFrom.Hierarchies)
                {
                    var newValueHierarchy = new HierarchyType();
                    builtObj.Hierarchy.Add(newValueHierarchy);
                    this._hierarchyAssemblerBean.Assemble(newValueHierarchy, eachHierarchy);
                }
            }

            return builtObj;
        }
    }
}