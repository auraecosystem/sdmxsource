// -----------------------------------------------------------------------
// <copyright file="MetadataflowObjectCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    using System;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    using MetadataStructureRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.MetadataStructureRefType;

    /// <summary>
    ///     The metadataflow object core.
    /// </summary>
    [Serializable]
    public class MetadataflowObjectCore : MaintainableObjectCore<IMetadataFlow, IMetadataFlowMutableObject>, 
                                          IMetadataFlow
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog Log = LogManager.GetLogger(typeof(MetadataflowObjectCore));

        /// <summary>
        ///     The metadata structure ref.
        /// </summary>
        private readonly ICrossReference metadataStructureRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowObjectCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        public MetadataflowObjectCore(IMetadataFlowMutableObject itemMutableObject)
            : base(itemMutableObject)
        {
            Log.Debug("Building IMetadataFlow from Mutable Object");
            if (itemMutableObject.MetadataStructureRef != null)
            {
                this.metadataStructureRef = new CrossReferenceImpl(this, itemMutableObject.MetadataStructureRef);
            }

            if (Log.IsDebugEnabled)
            {
                Log.Debug("IMetadataFlow Built " + this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowObjectCore" /> class.
        /// </summary>
        /// <param name="metadataflow">
        ///     The sdmxObject.
        /// </param>
        public MetadataflowObjectCore(MetadataflowType metadataflow)
            : base(metadataflow, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow))
        {
            Log.Debug("Building IMetadataFlow from 2.1 SDMX");
            var dataStructureReferenceType = metadataflow.GetStructure<MetadataStructureReferenceType>();
            if (!metadataflow.isExternalReference)
            {
                if (dataStructureReferenceType != null)
                {
                    this.metadataStructureRef = RefUtil.CreateReference(this, dataStructureReferenceType);
                }
            }

            if (Log.IsDebugEnabled)
            {
                Log.Debug("IMetadataFlow Built " + this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowObjectCore" /> class.
        /// </summary>
        /// <param name="metadataflow">
        ///     The sdmxObject.
        /// </param>
        public MetadataflowObjectCore(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.MetadataflowType metadataflow)
            : base(
                metadataflow, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow), 
                metadataflow.validTo, 
                metadataflow.validFrom, 
                metadataflow.version, 
                CreateTertiary(metadataflow.isFinal), 
                metadataflow.agencyID, 
                metadataflow.id, 
                metadataflow.uri, 
                metadataflow.Name, 
                metadataflow.Description, 
                CreateTertiary(metadataflow.isExternalReference), 
                metadataflow.Annotations)
        {
            Log.Debug("Building IMetadataFlow from 2.0 SDMX");
            if (metadataflow.MetadataStructureRef != null)
            {
                MetadataStructureRefType xref = metadataflow.MetadataStructureRef;
                if (xref.URN != null)
                {
                    this.metadataStructureRef = new CrossReferenceImpl(this, xref.URN);
                }
                else
                {
                    this.metadataStructureRef = new CrossReferenceImpl(
                        this, 
                        xref.MetadataStructureAgencyID, 
                        xref.MetadataStructureID, 
                        xref.Version, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd));
                }
            }

            if (Log.IsDebugEnabled)
            {
                Log.Debug("IMetadataFlow Built " + this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowObjectCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The sdmxObject.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        private MetadataflowObjectCore(IMetadataFlow agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            Log.Debug("Stub IMetadataFlow Built");
        }

        /// <summary>
        ///     Gets the metadata structure ref.
        /// </summary>
        public virtual ICrossReference MetadataStructureRef
        {
            get
            {
                return this.metadataStructureRef;
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IMetadataFlowMutableObject MutableInstance
        {
            get
            {
                return new MetadataflowMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IMetadataFlow)sdmxObject;
                if (!this.Equivalent(this.metadataStructureRef, that.MetadataStructureRef))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataFlow" /> .
        /// </returns>
        public override IMetadataFlow GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new MetadataflowObjectCore(this, actualLocation, isServiceUrl);
        }

        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}