// -----------------------------------------------------------------------
// <copyright file="AbstractItemSchemeMapAssembler.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Util.Attributes;

    /// <summary>
    ///     The abstract item scheme map codelistRef assembler.
    /// </summary>
    public abstract class AbstractItemSchemeMapAssembler : AbstractSchemeMapAssembler
    {
        /// <summary>
        ///     The assemble scheme map.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public void AssembleSchemeMap([ValidatedNotNull]ItemSchemeMapType assembleInto, [ValidatedNotNull]IItemSchemeMapObject assembleFrom)
        {
            // Populate it from inherited super
            this.AssembleMap(assembleInto, assembleFrom);

            //// Populate it using this class's specifics
            //// Child maps
            foreach (IItemMap eachMapBean in assembleFrom.Items)
            {
                // Defer child creation to subclass
                ItemAssociationType newMap = this.CreateNewMap(assembleInto);

                //// Annotations
                //// TODO RSG AWAITING MODEL CHANGES
                ////             if(ObjectUtil.validCollection(eachMapBean.getAnnotations())) {
                ////                 newMap.setAnnotations(getAnnotationsType(eachMapBean));
                ////             }
                //// Common source and target id allocation
                LocalItemReferenceType sourceItemReference = this.CreateSourceItemReference(newMap);
                LocalItemReferenceType targetItemReference = this.CreateTargetItemReference(newMap);

                RefBaseType newSourceRef = this.CreateItemRef(sourceItemReference);
                newSourceRef.id = eachMapBean.SourceId;

                RefBaseType newTargetRef = this.CreateItemRef(targetItemReference);
                newTargetRef.id = eachMapBean.TargetId;

                // Comment out because it generates wrong class and is optional
                // It generates class="ConceptScheme" but should be class="Concept"
                //SdmxStructureType stype = this.MapStructureType();
                //if (stype != null)
                //{
                //    newSourceRef.@class = XmlobjectsEnumUtil.BuildV21(stype);
                //    newTargetRef.@class = XmlobjectsEnumUtil.BuildV21(stype);
                //}
            }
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
        protected internal abstract LocalItemRefBaseType CreateItemRef(LocalItemReferenceType itemReferenceType);

        /// <summary>
        ///     Create the new map.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <returns>
        ///     The <see cref="ItemAssociationType" />.
        /// </returns>
        protected internal abstract ItemAssociationType CreateNewMap(ItemSchemeMapType assembleInto);

        /// <summary>
        ///     Create the source item reference.
        /// </summary>
        /// <param name="itemAssociation">
        ///     The item association.
        /// </param>
        /// <returns>
        ///     The <see cref="LocalItemReferenceType" />.
        /// </returns>
        protected internal abstract LocalItemReferenceType CreateSourceItemReference(
            ItemAssociationType itemAssociation);

        /// <summary>
        ///     Create the target item reference.
        /// </summary>
        /// <param name="itemAssociation">
        ///     The item association.
        /// </param>
        /// <returns>
        ///     The <see cref="LocalItemReferenceType" />.
        /// </returns>
        protected internal abstract LocalItemReferenceType CreateTargetItemReference(
            ItemAssociationType itemAssociation);

        /// <summary>
        ///     Map the structure type.
        /// </summary>
        /// <returns>
        ///     The <see cref="SdmxStructureType" />.
        /// </returns>
        protected internal abstract SdmxStructureType MapStructureType();

        // TODO RSG NOT FOR CONCEPT MAP = NULL
    }
}