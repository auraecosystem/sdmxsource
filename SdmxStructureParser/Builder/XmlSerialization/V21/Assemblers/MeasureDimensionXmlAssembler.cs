// -----------------------------------------------------------------------
// <copyright file="MeasureDimensionXmlAssembler.cs" company="EUROSTAT">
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
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The measure dimension xml assembler.
    /// </summary>
    public class MeasureDimensionXmlAssembler : IAssembler<MeasureDimensionType, IDimension>
    {
        /// <summary>
        ///     The component assembler.
        /// </summary>
        private readonly ComponentAssembler<MeasureDimensionRepresentationType> _componentAssembler =
            new ComponentAssembler<MeasureDimensionRepresentationType>();

        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(MeasureDimensionType assembleInto, IDimension assembleFrom)
        {
            this._componentAssembler.AssembleComponent(assembleInto, assembleFrom);

            if (assembleFrom.ConceptRole != null)
            {
                foreach (ICrossReference currentConceptRole in assembleFrom.ConceptRole)
                {
                    var conceptRef = new ConceptReferenceType();
                    assembleInto.ConceptRole.Add(conceptRef);
                    var conceptRefType = new ConceptRefType();
                    conceptRef.SetTypedRef(conceptRefType);
                    this._componentAssembler.SetReference(conceptRefType, currentConceptRole);
                }
            }

            assembleInto.position = assembleFrom.Position;
        }
    }
}