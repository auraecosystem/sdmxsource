// -----------------------------------------------------------------------
// <copyright file="RepresentationMapMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3;

    /// <summary> 
    /// Represents a SDMX v3.0 representation map, where source and target can be one of the following:  
    /// <ul> 
    ///  <li>Codelist</li> 
    ///  <li>Valuelist</li>  
    ///  <li>Free Text</li>  
    ///  </ul>  
    ///  <p/>
    ///  The source and target can be mixed types allowing for Codelists to map to free text for example. 
    ///  <p/>  
    ///  SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap) 
    ///  </summary> 
    public class RepresentationMapMutableCore : MaintainableMutableCore<IRepresentationMapObject>, IRepresentationMapMutableObject
    {
        private static readonly long serialVersionUID = 1L;
        private IList<IRepresentationMapRefMutableObject> sourceRef = new List<IRepresentationMapRefMutableObject>();
        private IList<IRepresentationMapRefMutableObject> targetRef = new List<IRepresentationMapRefMutableObject>();
        private IList<IMappedRelationshipMutableObject> mappedValues = new List<IMappedRelationshipMutableObject>();

        public RepresentationMapMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RepresentationMapV30))
        {
        }

        public RepresentationMapMutableCore(IRepresentationMapObject sdmxObject)
            : base(sdmxObject)
        {
            AddRefs(sourceRef, sdmxObject.SourceRef);
            AddRefs(targetRef, sdmxObject.TargetRef);
            foreach (IMappedRelationshipObject mappeedRelationship in sdmxObject.MappedValues)
            {
                this.mappedValues.Add(new MappedRelationshipMutableCore(mappeedRelationship, this));
            }
        }
 
        public IRepresentationMapMutableObject ReverseMapping(ISet<string> validSources)
        {
            IList<IRepresentationMapRefMutableObject> sourceRefCopy = sourceRef;
            IList<IRepresentationMapRefMutableObject> targetRefCopy = targetRef;
            sourceRef = targetRefCopy;
            targetRef = sourceRefCopy;
            foreach (IMappedRelationshipMutableObject mappedValue in mappedValues)
            {
                mappedValue.ReverseMapping(validSources);
            }
            return this;
        }

        protected IList<IStructureReference> GetStructureReferencesInternal()
        {
            IList<IStructureReference> returnList = new List<IStructureReference>();
            foreach (IRepresentationMapRefMutableObject reference in this.SourceRef)
            {
                if (reference.EnumerationRef != null)
                {
                    returnList.Add(reference.EnumerationRef);
                }
            }
            foreach (IRepresentationMapRefMutableObject reference in this.TargetRef)
            {
                if (reference.EnumerationRef != null)
                {
                    returnList.Add(reference.EnumerationRef);
                }
            }
            return returnList;
        }

        private void AddRefs(IList<IRepresentationMapRefMutableObject> refList, IList<IRepresentationMapRefObject> fromSource)
        {
            foreach (IRepresentationMapRefObject xsRef in fromSource)
            {
                refList.Add(new RepresentationMapRefMutableCore(xsRef, this));
            }
        }

        public override IRepresentationMapObject ImmutableInstance => new RepresentationMapCore(this);

        public IList<IRepresentationMapRefMutableObject> SourceRef => this.sourceRef;

        public IRepresentationMapMutableObject SetSourceRef(IList<IRepresentationMapRefMutableObject> reference)
        {
            this.sourceRef = reference;
            return this;
        }

        public IRepresentationMapMutableObject AddSourceRef(IStructureReference reference)
        {
            if (this.sourceRef == null)
            {
                this.sourceRef = new List<IRepresentationMapRefMutableObject>();
            }
            IRepresentationMapRefMutableObject mutable = new RepresentationMapRefMutableCore();
            if (reference == null)
            {
                mutable.TextType = TextType.GetFromEnum(TextEnumType.String);
            }
            else
            {
                mutable.EnumerationRef = reference;
            }
            this.sourceRef.Add(mutable);
            return this;
        }

        public IRepresentationMapMutableObject AddSourceRef(TextType reference)
        {
            if (this.sourceRef == null)
            {
                this.sourceRef = new List<IRepresentationMapRefMutableObject>();
            }
            IRepresentationMapRefMutableObject mutable = new RepresentationMapRefMutableCore();
            mutable.TextType = reference;
            this.sourceRef.Add(mutable);
            return this;
        }
      
        public IRepresentationMapMutableObject AddTargetRef(TextType reference)
        {
            if (this.targetRef == null)
            {
                this.targetRef = new List<IRepresentationMapRefMutableObject>();
            }
            IRepresentationMapRefMutableObject mutable = new RepresentationMapRefMutableCore();
            mutable.TextType = reference;
            this.targetRef.Add(mutable);
            return this;
        }
       
        public IRepresentationMapMutableObject AddTargetRef(IStructureReference reference)
        {
            if (this.targetRef == null)
            {
                this.targetRef = new List<IRepresentationMapRefMutableObject>();
            }
            IRepresentationMapRefMutableObject mutable = new RepresentationMapRefMutableCore();
            if (reference == null)
            {
                mutable.TextType = TextType.GetFromEnum(TextEnumType.String);
            }
            else
            {
                mutable.EnumerationRef = reference;
            }
            this.targetRef.Add(mutable);
            return this;
        }

        public IList<IRepresentationMapRefMutableObject> TargetRef => targetRef;

        public IRepresentationMapMutableObject SetTargetRef(IList<IRepresentationMapRefMutableObject> reference)
        {
            this.targetRef = reference;
            return this;
        }

        public IMappedRelationshipMutableObject AddMappedRelationship()
        {
            IMappedRelationshipMutableObject newRelationship = new MappedRelationshipMutableCore();
            if (this.mappedValues == null)
            {
                this.mappedValues = new List<IMappedRelationshipMutableObject>();
            }
            this.mappedValues.Add(newRelationship);
            return newRelationship;
        }

        public IList<IMappedRelationshipMutableObject> MappedValues => mappedValues;

        public IRepresentationMapMutableObject SetMappedValues(IList<IMappedRelationshipMutableObject> values)
        {
            this.mappedValues = values;
            return this;
        }
    }

}