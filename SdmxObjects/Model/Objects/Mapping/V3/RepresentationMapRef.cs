// -----------------------------------------------------------------------
// <copyright file="RepresentationMapRef.cs" company="EUROSTAT">
//   Date Created : 2024-05-09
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
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    public class RepresentationMapRef : SdmxObjectCore, IRepresentationMapRefObject
    {
        private static readonly long serialVersionUID = 1L;
        private ICrossReference enumerationRef;
        private TextType tt;

        public RepresentationMapRef(IRepresentationMapRefMutableObject ImutableObject, ISdmxObject parent)
                : base(ImutableObject, parent)
        {
            this.tt = ImutableObject.TextType;
            if (ImutableObject.EnumerationRef != null)
            {
                this.enumerationRef = new CrossReferenceImpl(this, ImutableObject.EnumerationRef);
            }
            Validate();
        }

        public ICrossReference EnumerationRef => enumerationRef;

        public TextType TextType => tt;

        public bool HasEnumerationRef => EnumerationRef != null;

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (enumerationRef != null)
            {
                switch (enumerationRef.TargetReference.EnumType)
                {
                    case SdmxStructureEnumType.CodeList:
                    case SdmxStructureEnumType.ValueList:  //OK
                        break;
                    default:
                        throw new SdmxSemmanticException("Representation IDictionary Illegal reference to '" + enumerationRef.TargetUrn + "'.  Reference expected to either a Codelist or Valuemap");
                }
            }
            else if (tt == null)
            {
                throw new SdmxSemmanticException("Representation IDictionary expects either a reference to a Codelist/Valuelist or a Text Type");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////      
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject is IRepresentationMapRefObject)
            {
                IRepresentationMapRefObject that = (IRepresentationMapRefObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(enumerationRef, that.EnumerationRef, "Reference", diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(tt, that.TextType, "Text Type", diff))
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
        protected ISet<ICrossReference> GetCrossReferenceInternal()
        {
            if (enumerationRef != null)
            {
                ISet<ICrossReference> references = new HashSet<ICrossReference>
                {
                    enumerationRef
                };
                return references;
            }
            return ImmutableHashSet<ICrossReference>.Empty;
        }
     
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            return ImmutableHashSet<ISdmxObject>.Empty;
        }
                   
        public string GetKey()
        {
            return null;
        }
    }

}