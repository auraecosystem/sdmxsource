// -----------------------------------------------------------------------
// <copyright file="AbstractSchemeMapAssembler.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;

    /// <summary>
    ///     The abstract scheme map bean assembler.
    /// </summary>
    public abstract class AbstractSchemeMapAssembler : NameableAssembler
    {
        /// <summary>
        ///     The assemble map.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public void AssembleMap(ItemSchemeMapType assembleInto, ISchemeMapObject assembleFrom)
        {
            // Populate it from inherited super
            this.AssembleNameable(assembleInto, assembleFrom);
            ItemSchemeReferenceBaseType sourceReference = this.CreateSourceReference(assembleInto);
            ItemSchemeReferenceBaseType targetReference = this.CreateTargetReference(assembleInto);
            ItemSchemeRefBaseType sourceRef = this.CreateRef(sourceReference);
            ItemSchemeRefBaseType targetRef = this.CreateRef(targetReference);
            this.SetReference(sourceRef, assembleFrom.SourceRef);
            this.SetReference(targetRef, assembleFrom.TargetRef);
        }

        /// <summary>
        ///     Create the ref. base type
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemSchemeRefBaseType" />.
        /// </returns>
        protected abstract ItemSchemeRefBaseType CreateRef(ItemSchemeReferenceBaseType assembleInto);

        /// <summary>
        ///     Create the source reference.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemSchemeReferenceBaseType" />.
        /// </returns>
        protected abstract ItemSchemeReferenceBaseType CreateSourceReference(ItemSchemeMapType assembleInto);

        /// <summary>
        ///     Create the target reference.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemSchemeReferenceBaseType" />.
        /// </returns>
        protected abstract ItemSchemeReferenceBaseType CreateTargetReference(ItemSchemeMapType assembleInto);
    }
}