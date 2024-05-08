// -----------------------------------------------------------------------
// <copyright file="ComponentMapV3MutableCore.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    /**
 * Maps one or more source components to one or more target components between two DSDs referenced by the {@link StructureMapMutableBean}
 */
    public class ComponentMapV3MutableCore : AnnotableMutableCore, IComponentMapV3MutableObject
    {

        private List<string> sourceComponents;
        private List<string> targetComponents;
        private IStructureReference representationMapRef;

        public ComponentMapV3MutableCore() : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ComponentMap))
        {
        }

        public ComponentMapV3MutableCore(IComponentMapV3Object bean, IStructureMapV3Mutable parent) : base(bean)
        {
            this.sourceComponents = new List<string>(bean.SourceComponents);
            this.targetComponents = new List<string>(bean.TargetComponents);
            if (bean.RepresentationMapRef != null)
            {
                representationMapRef = new StructureReferenceImpl(bean.RepresentationMapRef.TargetUrn);
            }
        }

        public void ReverseMapping()
        {
            List<string> sourceComponentsCopy = sourceComponents;
            List<string> targetComponentsCopy = targetComponents;
            targetComponents = sourceComponentsCopy;
            sourceComponents = targetComponentsCopy;
        }

        public List<string> SourceComponents => sourceComponents;

        public IComponentMapV3MutableObject SetSourceComponents(List<string> sourceComponents)
        {
            this.sourceComponents = sourceComponents;
            return this;
        }

        public IComponentMapV3MutableObject AddSourceComponent(string compId)
        {
            if (sourceComponents == null)
            {
                sourceComponents = new List<string>();
            }
            sourceComponents.Add(compId);
            return this;
        }

        public List<string> TargetComponents => targetComponents;

        public IComponentMapV3MutableObject SetTargetComponents(List<string> targetComponents)
        {
            this.targetComponents = targetComponents;
            return this;
        }

        public IComponentMapV3MutableObject AddTargetComponent(string compId)
        {
            if (targetComponents == null)
            {
                targetComponents = new List<string>();
            }
            targetComponents.Add(compId);
            return this;
        }

        public IStructureReference RepresentationMapRef => representationMapRef;

        public IComponentMapV3MutableObject SetRepresentationMapRef(IStructureReference reference)
        {
            this.representationMapRef = reference;
            return this;
        }
    }
}
