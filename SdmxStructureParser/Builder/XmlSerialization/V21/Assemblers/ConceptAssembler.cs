// -----------------------------------------------------------------------
// <copyright file="ConceptAssembler.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;

    /// <summary>
    ///     The concept bean assembler.
    /// </summary>
    public class ConceptAssembler : NameableAssembler, IAssembler<ConceptType, IConceptObject>
    {
        /// <summary>
        ///     The representation xml bean builder.
        /// </summary>
        private static readonly RepresentationXmlBuilder<ConceptRepresentation> _representationXmlBuilder =
            new RepresentationXmlBuilder<ConceptRepresentation>();

        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(ConceptType assembleInto, IConceptObject assembleFrom)
        {
            // Populate it from inherited super
            this.AssembleNameable(assembleInto, assembleFrom);

            string parentConcept = assembleFrom.ParentConcept;
            if (!string.IsNullOrWhiteSpace(parentConcept))
            {
                var parent = new LocalConceptReferenceType();
                assembleInto.SetTypedParent(parent);
                var xref = new LocalConceptRefType();
                parent.SetTypedRef(xref);
                xref.id = assembleFrom.ParentConcept;
            }

            if (assembleFrom.CoreRepresentation != null)
            {
                var representationType = new ConceptRepresentation();
                assembleInto.CoreRepresentation = representationType;
                _representationXmlBuilder.Assemble(representationType, assembleFrom.CoreRepresentation);
            }
        }
    }
}