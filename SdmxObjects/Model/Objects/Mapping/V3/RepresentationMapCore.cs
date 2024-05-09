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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Regexpr;

    /// <summary>  
    /// Represents a SDMX v3.0 representation map, where source and target can be one of the following:  
    /// <ul>  
    ///  <li>Codelist</li> 
    ///  <li>Valuelist</li> 
    ///  <li>Free Text</li> 
    /// </ul> 
    ///  <p/> The source and target can be mixed types allowing for Codelists to map to free text for example.<p/>
    ///  <p> There can be multiple source and targets </p> 
    ///     SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap)
    ///  </summary> 
    public class RepresentationMapCore : 
        MaintainableObjectCore<IRepresentationMapObject, IRepresentationMapMutableObject>, 
        IRepresentationMapObject
    {
        private static readonly long serialVersionUID = 2L;
        private IList<IRepresentationMapRefObject> sourceRef = new List<IRepresentationMapRefObject>();
        private IList<IRepresentationMapRefObject> targetRef = new List<IRepresentationMapRefObject>();
        private IList<IMappedRelationshipObject> mappedValues = new List<IMappedRelationshipObject>();

        /// <summary>  
        ///  Stub constructor 
        /// </summary> 
        private RepresentationMapCore(IRepresentationMapObject sdmxObject, Uri actualLocation, bool isServiceUrl)
            : base(sdmxObject, actualLocation, isServiceUrl)
        {
        }

        public RepresentationMapCore(IRepresentationMapMutableObject sdmxObject) 
            : base(sdmxObject)
        {
            AddRefs(sdmxObject.SourceRef, sourceRef);
            AddRefs(sdmxObject.TargetRef, targetRef);

            if (sdmxObject.MappedValues != null)
            {
                int poisition = 0;
                foreach (IMappedRelationshipMutableObject mappeedRelationship in sdmxObject.MappedValues)
                {
                    poisition++;
                    this.mappedValues.Add(new MappedRelationshipCore(mappeedRelationship, poisition, this));
                }
            }
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        public IList<IRepresentationMapRefObject> SourceRef => sourceRef;
        public IList<IRepresentationMapRefObject> TargetRef => targetRef;
        public IList<IMappedRelationshipObject> MappedValues => mappedValues;
        public override IRepresentationMapMutableObject MutableInstance => new RepresentationMapMutableCore(this);

        private void AddRefs(IList<IRepresentationMapRefMutableObject> refList, IList<IRepresentationMapRefObject> fromSource)
        {
            if (refList != null)
            {
                foreach (IRepresentationMapRefMutableObject xsRef in refList)
                {
                    fromSource.Add(new RepresentationMapRef(xsRef, this));
                }
            }
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            //TODO Validate Mapped values with respect to selected text type

            //Validate mapped size
            int sourceSize = sourceRef.Count;
            int targetSize = targetRef.Count;
            foreach (IMappedRelationshipObject mappedRelationship in mappedValues)
            {
                if (mappedRelationship.SourceValue.Count != sourceSize)
                {
                    throw new SdmxSemmanticException("Source Mapping expected " + sourceSize + " source Item(s), " + mappedRelationship.SourceValue.Count + " defined");
                }
                if (mappedRelationship.TargetValue.Count != targetSize)
                {
                    throw new SdmxSemmanticException("Source Mapping expected " + targetSize + " target Item(s), " + mappedRelationship.TargetValue.Count + " defined");
                }
            }
            this.sourceRef = new ReadOnlyCollection<IRepresentationMapRefObject>(sourceRef);            
            this.targetRef = new ReadOnlyCollection<IRepresentationMapRefObject>(targetRef);
            this.mappedValues = new ReadOnlyCollection<IMappedRelationshipObject>(mappedValues);
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                IRepresentationMapObject that = (IRepresentationMapObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(sourceRef, that.SourceRef, includeFinalProperties, RepresentationMapProperties.SourceReferences.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(targetRef, that.TargetRef, includeFinalProperties, RepresentationMapProperties.TargetReferences.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.mappedValues, that.MappedValues, includeFinalProperties, RepresentationMapProperties.MappedValues.ToString(), diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////REFERENCES				             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        //@Override
        protected ISet<ICrossReference> GetCrossReferenceInternal()
        {
            ISet<ICrossReference> references = new HashSet<ICrossReference>();
            foreach (IMappedRelationshipObject mappedRelationship in this.mappedValues)
            {
                int sourceIdx = 0;
                foreach (IMappedValueObject mappedValue in mappedRelationship.SourceValue)
                {
                    IRepresentationMapRefObject mapRef = sourceRef[sourceIdx];
                    ICrossReference xsRef = mapRef.EnumerationRef;
                    if (xsRef != null && xsRef.MaintainableStructureEnumType == SdmxStructureEnumType.CodeList && mappedValue.Pattern == null && mappedValue.StartIndex <= 0 && mappedValue.EndIndex <= 0)
                    {
                        references.Add(new CrossReferenceImpl(mappedValue, xsRef.AgencyId, xsRef.MaintainableId, xsRef.Version, SdmxStructureEnumType.Code, mappedValue.Value));
                    }
                    sourceIdx++;
                }
                int targetIdx = 0;
                foreach (string targetValue in mappedRelationship.TargetValue)
                {                  
                    if (!RegexUtil.HasCaptureGroup(targetValue))
                    {
                        IRepresentationMapRefObject mapRef = targetRef[targetIdx];
                        ICrossReference xsRef = mapRef.EnumerationRef;
                        if (xsRef != null && xsRef.MaintainableStructureEnumType == SdmxStructureEnumType.CodeList)
                        {
                            references.Add(new CrossReferenceImpl(mappedRelationship, xsRef.AgencyId, xsRef.MaintainableId, xsRef.Version, SdmxStructureEnumType.Code, targetValue));
                        }
                    }
                    targetIdx++;
                }
            }
            return references;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES				             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////       
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            base.AddToCompositeSet(mappedValues, composites);
            base.AddToCompositeSet(sourceRef, composites);
            base.AddToCompositeSet(targetRef, composites);
            return composites;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        
        public override IRepresentationMapObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new RepresentationMapCore(this, actualLocation, isServiceUrl);
        }
                           
    }

}