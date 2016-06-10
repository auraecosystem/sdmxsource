// -----------------------------------------------------------------------
// <copyright file="StructureMapAssembler.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The structure map bean assembler.
    /// </summary>
    public class StructureMapAssembler : NameableAssembler, IAssembler<StructureMapType, IStructureMapObject>
    {
        /// <summary>
        ///     The text format assembler.
        /// </summary>
        private readonly TextFormatAssembler _textFormatAssembler = new TextFormatAssembler();

        /// <summary>
        ///     The to value type type builder.
        /// </summary>
        private readonly ToValueTypeTypeBuilder _toValueTypeTypeBuilder = new ToValueTypeTypeBuilder();

        /// <summary>
        ///     Assemble from <paramref name="assembleFrom" /> to <paramref name="assembleInto" />
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(StructureMapType assembleInto, IStructureMapObject assembleFrom)
        {
            // Populate it using this class's specifics
            this.AssembleNameable(assembleInto, assembleFrom);
            assembleInto.isExtension = assembleFrom.Extension;

            // Source
            this.SetSourceTarget(assembleInto, assembleFrom);

            // Child maps
            foreach (IComponentMapObject eachMapBean in assembleFrom.Components)
            {
                // Defer child creation to subclass
                var newMap = new ComponentMapType();

                //// FIXME TODO ComponetMap should be a list
                assembleInto.ComponentMapTypes.Add(newMap);

                // Common source and target id allocation
                this.SetSourceTarget(newMap, eachMapBean);

                // Representation mapping
                this.BuildRepresentationMapping(eachMapBean, newMap);
            }
        }

        /// <summary>
        ///     Sets the component reference.
        /// </summary>
        /// <param name="crossReference">
        ///     The crossReference.
        /// </param>
        /// <param name="partialReference">
        ///     The partial reference.
        /// </param>
        protected internal void SetComponentReference(RefBaseType crossReference, string partialReference)
        {
            if (crossReference == null)
            {
                throw new ArgumentNullException("crossReference");
            }

            crossReference.id = partialReference;
            crossReference.containerID = "DimensionList";
            crossReference.package = PackageTypeCodelistTypeConstants.Datastructure;
            crossReference.@class = ObjectTypeCodelistTypeConstants.Dimension;
        }

        /// <summary>
        /// Builds the representation mapping.
        /// </summary>
        /// <param name="eachMapBean">The each map bean.</param>
        /// <param name="newMap">The new map.</param>
        private void BuildRepresentationMapping(IComponentMapObject eachMapBean, ComponentMapType newMap)
        {
            if (eachMapBean.RepMapRef != null)
            {
                IRepresentationMapRef repMapRef = eachMapBean.RepMapRef;
                var repMap = new RepresentationMapType();
                newMap.RepresentationMapping = repMap;
                if (repMapRef.CodelistMap != null)
                {
                    var codelistMapReferenceType = new LocalCodelistMapReferenceType();
                    repMap.CodelistMap = codelistMapReferenceType;
                    codelistMapReferenceType.SetTypedRef(new CodelistMapRefType { id = repMapRef.CodelistMap.ChildReference.Id });
                }

                if (repMapRef.ToTextFormat != null)
                {
                    this._textFormatAssembler.Assemble(repMap.ToTextFormat = new TextFormatType(), repMapRef.ToTextFormat);
                }

                if (repMapRef.ToValueType != ToValue.Null)
                {
                    repMap.ToValueType = this._toValueTypeTypeBuilder.Build(repMapRef.ToValueType);
                }

                if (repMapRef.ValueMappings.Count > 0)
                {
                    var vmt = new ValueMapType();
                    repMap.ValueMap = vmt;

                    IDictionary<string, ISet<string>> valueMappings = repMapRef.ValueMappings;

                    foreach (var currentKeyPair in valueMappings)
                    {
                        var currentKey = currentKeyPair.Key;
                        foreach (string currentValue in currentKeyPair.Value)
                        {
                            var valueMappingType = new ValueMappingType();
                            vmt.ValueMapping.Add(valueMappingType);

                            valueMappingType.source = currentKey;
                            valueMappingType.target = currentValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the source target.
        /// </summary>
        /// <param name="assembleInto">The assemble into.</param>
        /// <param name="assembleFrom">The assemble from.</param>
        private void SetSourceTarget(StructureMapType assembleInto, IStructureMapObject assembleFrom)
        {
            var source = new StructureOrUsageReferenceType();
            var sourceRef = new StructureOrUsageRefType();
            source.SetTypedRef(sourceRef);
            assembleInto.Source = source;
            this.SetReference(sourceRef, assembleFrom.SourceRef);

            var target = new StructureOrUsageReferenceType();
            var targetRef = new StructureOrUsageRefType();
            target.SetTypedRef(targetRef);
            assembleInto.Target = target;
            this.SetReference(targetRef, assembleFrom.TargetRef);
        }

        /// <summary>
        /// Sets the source target.
        /// </summary>
        /// <param name="newMap">The new map.</param>
        /// <param name="eachMapBean">The each map bean.</param>
        private void SetSourceTarget(ComponentMapType newMap, IComponentMapObject eachMapBean)
        {
            var sourceComponent = new LocalComponentListComponentReferenceType();
            newMap.Source = sourceComponent;
            var targetComponent = new LocalComponentListComponentReferenceType();
            newMap.Target = targetComponent;
            var sourceComponentRef = new LocalComponentListComponentRefType();
            var targetComponentRef = new LocalComponentListComponentRefType();
            sourceComponent.SetTypedRef(sourceComponentRef);
            targetComponent.SetTypedRef(targetComponentRef);

            this.SetComponentReference(sourceComponentRef, eachMapBean.MapConceptRef);
            this.SetComponentReference(targetComponentRef, eachMapBean.MapTargetConceptRef);
        }
    }
}