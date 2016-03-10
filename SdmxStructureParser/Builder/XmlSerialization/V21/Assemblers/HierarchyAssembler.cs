// -----------------------------------------------------------------------
// <copyright file="HierarchyAssembler.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

    /// <summary>
    ///     The hierarchy hierarchicalCodelist assembler.
    /// </summary>
    public class HierarchyAssembler : NameableAssembler, IAssembler<HierarchyType, IHierarchy>
    {
        /// <summary>
        ///     The hierarchical code hierarchicalCodelist assembler.
        /// </summary>
        private readonly HierarchicalCodeAssembler _hierarchicalCodeAssembler = new HierarchicalCodeAssembler();

        /// <summary>
        ///     The level assembler.
        /// </summary>
        private readonly LevelAssembler _levelAssembler = new LevelAssembler();

        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(HierarchyType assembleInto, IHierarchy assembleFrom)
        {
            // Populate it from inherited super
            this.AssembleNameable(assembleInto, assembleFrom);

            // Populate it using this class's specifics
            foreach (IHierarchicalCode eachCodeRefBean in assembleFrom.HierarchicalCodeObjects)
            {
                var eachHierarchicalCode = new HierarchicalCodeType();
                assembleInto.HierarchicalCode.Add(eachHierarchicalCode);
                this._hierarchicalCodeAssembler.Assemble(eachHierarchicalCode, eachCodeRefBean);
            }

            if (assembleFrom.Level != null)
            {
                this._levelAssembler.Assemble(assembleInto.Level = new LevelType(), assembleFrom.Level);
            }

            assembleInto.leveled = assembleFrom.HasFormalLevels();
        }
    }
}