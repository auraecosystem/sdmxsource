// -----------------------------------------------------------------------
// <copyright file="RepresentationMapRefMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-05-09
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
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    public class RepresentationMapRefMutableCore : MutableCore, IRepresentationMapRefMutableObject
    {
        private static readonly long serialVersionUID = 1l;

        private IStructureReference enumerationRef;
        private TextType textType;

        public RepresentationMapRefMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any))
        {
        }

        public RepresentationMapRefMutableCore(IRepresentationMapRefObject createdFrom, IRepresentationMapMutableObject parent)
            : base(createdFrom, parent)
        {
            if (createdFrom.EnumerationRef != null)
            {
                this.enumerationRef = new StructureReferenceImpl(createdFrom.EnumerationRef.TargetUrn);
            }
            this.textType = createdFrom.TextType;
        }

        public IStructureReference EnumerationRef
        {
            get => this.enumerationRef;
            set => this.enumerationRef = value;
        }

        public TextType TextType
        {
            get => textType;
            set => textType = value;
        }
    }

}