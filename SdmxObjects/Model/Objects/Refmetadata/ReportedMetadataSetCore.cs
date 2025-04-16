// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataSetObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Refmetadata
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Collections.ObjectModel;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    public class ReportedMetadataSetCore : MaintainableObjectCore<IReportedMetadataSetObject, IReportedMetadataSetMutableObject>, IReportedMetadataSetObject          
    {

        private readonly ICrossReference reportedAgainst;
        private IList<IStructureReference> targets;
        private IList<IReportedMetadataAttributeObject> attributes;

        /// <summary> 
        /// Stub constructor 
        /// </summary> 
        private ReportedMetadataSetCore(IReportedMetadataSetObject sdmxObject, Uri actualLocation, bool isServiceUrl)
            //NOTE SDMXSOURCE_SDMXCORE CHANGE: no completeStub parameter in sdmxsource interface
            : base(sdmxObject, actualLocation, isServiceUrl)
        {                 
            this.targets = ImmutableList<IStructureReference>.Empty;         
            this.attributes = ImmutableList<IReportedMetadataAttributeObject>.Empty;
        }

        public ReportedMetadataSetCore(IReportedMetadataSetMutableObject sdmxObject) : base(sdmxObject)
        {
            if (sdmxObject.Structure != null)
            {
                this.reportedAgainst = new CrossReferenceImpl(this, sdmxObject.Structure);
            }
            if (sdmxObject.Targets != null)
            {
                this.targets = new List<IStructureReference>(sdmxObject.Targets.Count);
                foreach (IStructureReference target in sdmxObject.Targets)
                {
                    if (target != null)
                    {
                        this.targets.Add(target.CreateCopy());
                    }
                }
            }
            if (sdmxObject.Attributes != null)
            {
                this.attributes = new List<IReportedMetadataAttributeObject>(sdmxObject.Attributes.Count);
                foreach (IReportedMetadataAttributeMutableObject mAttr in sdmxObject.Attributes)
                {
                    if (mAttr != null)
                    {
                        this.attributes.Add(new ReportedMetadataAttributeCore(mAttr, this));
                    }
                }
            }
            Validate();
        }

        public ICrossReference Structure => this.reportedAgainst;

        public IList<IStructureReference> Targets => this.targets;

        public IList<IReportedMetadataAttributeObject> Attributes => this.attributes;

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (this.reportedAgainst == null)
            {
                throw new SdmxSemmanticException("Metadata ISet must be reported against a metadata provision or metadata flow");
            }
            //NOTE SDMXSOURCE_SDMXCORE CHANGE
            if (this.reportedAgainst.TargetReference != SdmxStructureEnumType.MetadataProvisionAgreement &&
                    this.reportedAgainst.TargetReference != SdmxStructureEnumType.MetadataFlow)
            {
                throw new SdmxSemmanticException("Metadata ISet must be reported against a metadata provision or metadata flow");
            }
            if (!ObjectUtil.ValidCollection(this.targets))
            {
                throw new SdmxSemmanticException("Metadata ISet must have at least 1 target");
            }
            if (!ObjectUtil.ValidCollection(attributes))
            {
                throw new SdmxSemmanticException("Metadata ISet must have at least 1 reported attribute");
            }

            this.targets = new ReadOnlyCollection<IStructureReference>(this.targets);
            this.attributes = new ReadOnlyCollection<IReportedMetadataAttributeObject>(this.attributes); 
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
            if (sdmxObject.StructureType == this.StructureType)
            {
                IReportedMetadataSetObject that = (IReportedMetadataSetObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(this.Attributes, that.Attributes, includeFinalProperties, "", diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.Structure, that.Structure, diff))
                {
                    returnVal = false;
                }
                if (!EquivalentCollection(this, this.targets, that.Targets, "Target", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }
     
        //NOTE SDMXSOURCE_SDMXCORE CHANGE no completeStub
        public override IReportedMetadataSetObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new ReportedMetadataSetCore(this, actualLocation, isServiceUrl);
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES		                     //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            base.AddToCompositeSet(this.attributes, composites);
            return composites;
        }

        protected override ISet<ICrossReference> GetCrossReferenceInternal()
        {
            ISet<ICrossReference> references = new HashSet<ICrossReference>();
            if (reportedAgainst != null)
            {
                references.Add(reportedAgainst);
            }

            return references;
        }

        /// <inheritdoc/>
        public override ISet<ICrossReference> CrossReferences
        {
            get
            {
                ISet<ICrossReference> references = new HashSet<ICrossReference>();
                if (reportedAgainst != null)
                {
                    references.Add(reportedAgainst);
                }

                return references;
            }
        }

        /// <inheritdoc/>
        public override IList<ICrossReference> AllCrossReferences
        {
            get
            {
                return null;
            }
        }

        /// <inheritdoc/>
        public override IReportedMetadataSetMutableObject MutableInstance => new ReportedMetadataSetMutableCore(this);

       

      
        

    }

}