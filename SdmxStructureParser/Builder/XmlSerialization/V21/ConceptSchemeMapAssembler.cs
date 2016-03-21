// -----------------------------------------------------------------------
// <copyright file="ConceptSchemeMapAssembler.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    using ConceptMap = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.ConceptMap;

    /// <summary>
    ///     The concept scheme map bean assembler.
    /// </summary>
    public class ConceptSchemeMapAssembler : AbstractItemSchemeMapAssembler, 
                                             IAssembler<ConceptSchemeMapType, IConceptSchemeMapObject>
    {
        /// <summary>
        ///     The sdmx structure type.
        /// </summary>
        private static readonly SdmxStructureType _sdmxStructureType =
            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptSchemeMap);

        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(ConceptSchemeMapType assembleInto, IConceptSchemeMapObject assembleFrom)
        {
            // Populate it from inherited super
            this.AssembleSchemeMap(assembleInto, assembleFrom);
        }

        /// <summary>
        ///     Create the item ref.
        /// </summary>
        /// <param name="itemReferenceType">
        ///     The item reference
        /// </param>
        /// <returns>
        ///     The <see cref="LocalItemRefBaseType" />.
        /// </returns>
        protected internal override LocalItemRefBaseType CreateItemRef(LocalItemReferenceType itemReferenceType)
        {
            if (itemReferenceType == null)
            {
                throw new ArgumentNullException("itemReferenceType");
            }

            var refBase = new LocalConceptRefType();
            itemReferenceType.SetTypedRef(refBase);
            return refBase;
        }

        /// <summary>
        ///     Create the new map.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemAssociationType" />.
        /// </returns>
        protected internal override ItemAssociationType CreateNewMap(ItemSchemeMapType assembleInto)
        {
            if (assembleInto == null)
            {
                throw new ArgumentNullException("assembleInto");
            }

            var conceptMap = new ConceptMap();
            assembleInto.ItemAssociation.Add(conceptMap);
            return conceptMap.Content;
        }

        /// <summary>
        ///     Create the source item reference.
        /// </summary>
        /// <param name="itemAssociation">
        ///     The item association.
        /// </param>
        /// <returns>
        ///     The <see cref="LocalItemReferenceType" />.
        /// </returns>
        protected internal override LocalItemReferenceType CreateSourceItemReference(
            ItemAssociationType itemAssociation)
        {
            if (itemAssociation == null)
            {
                throw new ArgumentNullException("itemAssociation");
            }

            var referenceType = new LocalConceptReferenceType();
            itemAssociation.Source = referenceType;
            return referenceType;
        }

        /// <summary>
        ///     Create the target item reference.
        /// </summary>
        /// <param name="itemAssociation">
        ///     The item association.
        /// </param>
        /// <returns>
        ///     The <see cref="LocalItemReferenceType" />.
        /// </returns>
        protected internal override LocalItemReferenceType CreateTargetItemReference(
            ItemAssociationType itemAssociation)
        {
            if (itemAssociation == null)
            {
                throw new ArgumentNullException("itemAssociation");
            }

            var referenceType = new LocalConceptReferenceType();
            itemAssociation.Target = referenceType;
            return referenceType;
        }

        /// <summary>
        ///     The map structure type.
        /// </summary>
        /// <returns>
        ///     The <see cref="SdmxStructureType" />.
        /// </returns>
        protected internal override SdmxStructureType MapStructureType()
        {
            return _sdmxStructureType;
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
        /// <exception cref="ArgumentNullException"><paramref name="assembleInto"/> is <see langword="null" />.</exception>
        protected override ItemSchemeRefBaseType CreateRef(ItemSchemeReferenceBaseType assembleInto)
        {
            if (assembleInto == null)
            {
                throw new ArgumentNullException("assembleInto");
            }

            var refBase = new ConceptSchemeRefType();
            assembleInto.SetTypedRef(refBase);
            return refBase;
        }

        /// <summary>
        ///     Create the source reference.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemSchemeReferenceBaseType" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembleInto"/> is <see langword="null" />.</exception>
        protected override ItemSchemeReferenceBaseType CreateSourceReference(ItemSchemeMapType assembleInto)
        {
            if (assembleInto == null)
            {
                throw new ArgumentNullException("assembleInto");
            }

            var referenceType = new ConceptSchemeReferenceType();
            assembleInto.Source = referenceType;
            return referenceType;
        }

        /// <summary>
        ///     Create the target reference.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemSchemeReferenceBaseType" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembleInto"/> is <see langword="null" />.</exception>
        protected override ItemSchemeReferenceBaseType CreateTargetReference(ItemSchemeMapType assembleInto)
        {
            if (assembleInto == null)
            {
                throw new ArgumentNullException("assembleInto");
            }

            var referenceType = new ConceptSchemeReferenceType();
            assembleInto.Target = referenceType;
            return referenceType;
        }
    }
}