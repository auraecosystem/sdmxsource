// -----------------------------------------------------------------------
// <copyright file="ComponentAssembler.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The component assembler.
    /// </summary>
    /// <typeparam name="T">
    ///     The representation type
    /// </typeparam>
    public sealed class ComponentAssembler<T> : IdentifiableAssembler
        where T : RepresentationType, new()
    {
        /// <summary>
        ///     The representation xml bean builder.
        /// </summary>
        /// <typeparam name="T">
        ///     The representation type
        /// </typeparam>
        private readonly RepresentationXmlBuilder<T> _representationXmlBuilder = new RepresentationXmlBuilder<T>();

        /// <summary>
        ///     Assemble component.
        /// </summary>
        /// <param name="builtObj">
        ///     The destination component.
        /// </param>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        public void AssembleComponent(ComponentType builtObj, IComponent buildFrom)
        {
            this.AssembleIdentifiable(builtObj, buildFrom);
            if (buildFrom.ConceptRef != null)
            {
                var conceptReference = new ConceptReferenceType();
                builtObj.ConceptIdentity = conceptReference;
                var conceptRefType = new ConceptRefType();
                conceptReference.SetTypedRef(conceptRefType);
                this.SetReference(conceptRefType, buildFrom.ConceptRef);
            }

            if (buildFrom.Representation != null)
            {
                var representationType = new T();
                builtObj.LocalRepresentation = representationType;
                this._representationXmlBuilder.Assemble(representationType, buildFrom.Representation);
            }
        }
    }
}