// -----------------------------------------------------------------------
// <copyright file="DatasetStructureReferenceCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     The dataset structure reference core.
    /// </summary>
    [Serializable]
    public class DatasetStructureReferenceCore : IDatasetStructureReference
    {
        /// <summary>
        ///     The service url.
        /// </summary>
        private readonly Uri _serviceUrl;

        /// <summary>
        ///     The structure reference.
        /// </summary>
        private readonly IStructureReference _structureReference;

        /// <summary>
        ///     The structure url.
        /// </summary>
        private readonly Uri _structureUrl;

        /// <summary>
        ///     The dimension at observation.
        /// </summary>
        private string _dimensionAtObservation;

        /// <summary>
        ///     The id.
        /// </summary>
        private string _id;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetStructureReferenceCore" /> class.
        ///     Minimal Constructor
        /// </summary>
        /// <param name="structureReference">
        ///     CategorisationStructure reference object
        /// </param>
        public DatasetStructureReferenceCore(IStructureReference structureReference)
        {
            _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;

            _structureReference = structureReference;
            Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetStructureReferenceCore" /> class.
        /// </summary>
        /// <param name="id0">
        ///     The id 0.
        /// </param>
        /// <param name="structureReference1">
        ///     The structure reference 1.
        /// </param>
        /// <param name="serviceUrl2">
        ///     The service url 2.
        /// </param>
        /// <param name="structureUrl3">
        ///     The structure url 3.
        /// </param>
        /// <param name="dimensionAtObservation4">
        ///     The dimension at observation 4.
        /// </param>
        public DatasetStructureReferenceCore(
            string id0, 
            IStructureReference structureReference1, 
            Uri serviceUrl2, 
            Uri structureUrl3, 
            string dimensionAtObservation4)
        {
            _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            _id = id0;
            _structureReference = structureReference1;
            _serviceUrl = serviceUrl2;
            _structureUrl = structureUrl3;
            if (!string.IsNullOrWhiteSpace(dimensionAtObservation4))
            {
                _dimensionAtObservation = dimensionAtObservation4;
            }

            Validate();
        }

        // ///////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////BUILD FROM V2.1 XMLStreamReader    ///////////////////////////////////////////////////////
        // ///////////////////////////////////////////////////////////////////////////////////////////////////
        // public DatasetStructureReferenceCore(XMLStreamReader reader) {
        // }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA            ///////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetStructureReferenceCore" /> class.
        /// </summary>
        /// <param name="payloadSt">
        ///     The payload st.
        /// </param>
        public DatasetStructureReferenceCore(PayloadStructureType payloadSt)
        {
            _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            if (payloadSt.ProvisionAgrement != null)
            {
                _structureReference = RefUtil.CreateReference(payloadSt.ProvisionAgrement);
            }
            else if (payloadSt.StructureUsage != null)
            {
                _structureReference = RefUtil.CreateReference(payloadSt.StructureUsage);
            }
            else if (payloadSt.Structure != null)
            {
                _structureReference = RefUtil.CreateReference(payloadSt.Structure);
            }

            _id = payloadSt.structureID;
            _serviceUrl = payloadSt.serviceURL;
            _structureUrl = payloadSt.structureURL;
            _dimensionAtObservation = payloadSt.dimensionAtObservation.ToString();
            Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetStructureReferenceCore" /> class.
        /// </summary>
        /// <param name="payloadSt">
        ///     The payload st.
        /// </param>
        public DatasetStructureReferenceCore(GenericMetadataStructureType payloadSt)
        {
            _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            var metadataStructureReferenceType =
                payloadSt.MetadataStructureReferenceType.GetTypedRef<MetadataStructureRefType>();
            if (payloadSt.ProvisionAgrement != null)
            {
                _structureReference = new StructureReferenceImpl(
                    metadataStructureReferenceType.agencyID, 
                    metadataStructureReferenceType.id, 
                    metadataStructureReferenceType.version, 
                    SdmxStructureEnumType.ProvisionAgreement);
            }
            else if (payloadSt.StructureUsage != null)
            {
                _structureReference = new StructureReferenceImpl(
                    metadataStructureReferenceType.agencyID, 
                    metadataStructureReferenceType.id, 
                    metadataStructureReferenceType.version, 
                    SdmxStructureEnumType.MetadataFlow);
            }
            else
            {
                if (metadataStructureReferenceType != null)
                {
                    _structureReference = new StructureReferenceImpl(
                        metadataStructureReferenceType.agencyID, 
                        metadataStructureReferenceType.id, 
                        metadataStructureReferenceType.version, 
                        SdmxStructureEnumType.Msd);
                }
            }

            _id = payloadSt.structureID;
            _serviceUrl = payloadSt.serviceURL;
            _structureUrl = payloadSt.structureURL;
            Validate();
        }

        /// <summary>
        ///     Gets the dimension at observation.
        /// </summary>
        public string DimensionAtObservation
        {
            get
            {
                return _dimensionAtObservation;
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        ///     Gets the service url.
        /// </summary>
        public Uri ServiceUrl
        {
            get
            {
                return _serviceUrl;
            }
        }

        /// <summary>
        ///     Gets the structure reference.
        /// </summary>
        public IStructureReference StructureReference
        {
            get
            {
                return _structureReference;
            }
        }

        /// <summary>
        ///     Gets the structure url.
        /// </summary>
        public Uri StructureUrl
        {
            get
            {
                return _structureUrl;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether time series.
        /// </summary>
        public bool Timeseries
        {
            get
            {
                return _dimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);
            }
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_id))
            {
                _id = Guid.NewGuid().ToString();
            }

            if (_structureReference == null)
            {
                throw new SdmxSemmanticException("Header 'CategorisationStructure' missing ObjectStructure Reference");
            }

            if (_dimensionAtObservation == null)
            {
                _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////
        //////////VALIDATE                        /////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////
    }
}