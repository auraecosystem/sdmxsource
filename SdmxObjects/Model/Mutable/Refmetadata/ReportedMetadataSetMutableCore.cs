// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataSetMutableObject.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Refmetadata
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Refmetadata;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class ReportedMetadataSetMutableCore : MaintainableMutableCore<IReportedMetadataSetObject>, IReportedMetadataSetMutableObject
    {
        private IStructureReference structure;
        private IList<IStructureReference> targets = new List<IStructureReference>();
        private IList<IReportedMetadataAttributeMutableObject> attributes = new List<IReportedMetadataAttributeMutableObject>();

        public ReportedMetadataSetMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataSet))
        {
        }

        public ReportedMetadataSetMutableCore(IReportedMetadataSetObject sdmxObject) : base(sdmxObject)
        {
            this.structure = new StructureReferenceImpl(sdmxObject.Structure.TargetUrn);
            foreach (IStructureReference target in sdmxObject.Targets)
            {
                this.targets.Add(target.CreateCopy());
            }
            foreach (IReportedMetadataAttributeObject attr in sdmxObject.Attributes)
            {
                this.attributes.Add(new ReportedMetadataAttributeMutableCore(attr, this));
            }
        }

        public IStructureReference Structure => structure ?? new StructureReferenceImpl();

        public IReportedMetadataSetMutableObject SetStructure(IStructureReference reference)
        {
            this.structure = reference;
            return this;
        }

        public IList<IStructureReference> Targets => this.targets;

        public IReportedMetadataSetMutableObject SetTargets(IList<IStructureReference> targets)
        {
            this.targets = targets;
            return this;
        }

        public IReportedMetadataSetMutableObject AddTarget(IStructureReference target)
        {
            if (this.targets == null)
            {
                this.targets = new List<IStructureReference>();
            }
            this.targets.Add(target);
            return this;
        }

        public IList<IReportedMetadataAttributeMutableObject> Attributes => this.attributes;

        public IReportedMetadataSetMutableObject SetAttributes(IList<IReportedMetadataAttributeMutableObject> attrs)
        {
            this.attributes = attrs;
            return this;
        }

        public IReportedMetadataSetMutableObject AddAttribute(IReportedMetadataAttributeMutableObject attr)
        {
            if (this.attributes == null)
            {
                this.attributes = new List<IReportedMetadataAttributeMutableObject>();
            }
            this.attributes.Add(attr);
            return this;
        }

        public override IReportedMetadataSetObject ImmutableInstance
        {
            get
            {
                return new ReportedMetadataSetCore(this);
            }
        }    

    }

}