// -----------------------------------------------------------------------
// <copyright file="AbstractSchemeMapAssembler.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureParser.
// 
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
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
        #region Public Methods and Operators

        /// <summary>
        /// The assemble map.
        /// </summary>
        /// <param name="assembleInto">
        /// The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        /// The assemble from.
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

        #endregion

        #region Methods

        /// <summary>
        /// Create the ref. base type
        /// </summary>
        /// <param name="assembleInto">
        /// The assemble into.
        /// </param>
        /// <returns>
        /// The <see cref="ItemSchemeRefBaseType"/>.
        /// </returns>
        protected abstract ItemSchemeRefBaseType CreateRef(ItemSchemeReferenceBaseType assembleInto);

        /// <summary>
        /// Create the source reference.
        /// </summary>
        /// <param name="assembleInto">
        /// The assemble into.
        /// </param>
        /// <returns>
        /// The <see cref="ItemSchemeReferenceBaseType"/>.
        /// </returns>
        protected abstract ItemSchemeReferenceBaseType CreateSourceReference(ItemSchemeMapType assembleInto);

        /// <summary>
        /// Create the target reference.
        /// </summary>
        /// <param name="assembleInto">
        /// The assemble into.
        /// </param>
        /// <returns>
        /// The <see cref="ItemSchemeReferenceBaseType"/>.
        /// </returns>
        protected abstract ItemSchemeReferenceBaseType CreateTargetReference(ItemSchemeMapType assembleInto);

        #endregion
    }
}