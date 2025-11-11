// -----------------------------------------------------------------------
// <copyright file="DatasetStructureReferenceCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header
{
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

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetStructureReferenceCore"/> class.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="structureReference">The structure reference.</param>
        /// <param name="serviceUrl">The service URL.</param>
        /// <param name="structureUrl">The structure URL.</param>
        /// <param name="dimensionAtObservation">The dimension at observation.</param>
        /// <param name="isExplicitMeasures">if set to <c>true</c> [is explicit measures].</param>
        public DatasetStructureReferenceCore(
            string id,
            IStructureReference structureReference,
            Uri serviceUrl,
            Uri structureUrl,
            string dimensionAtObservation,
            bool isExplicitMeasures)
        {
            _dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            _id = id;
            _structureReference = structureReference;
            _serviceUrl = serviceUrl;
            _structureUrl = structureUrl;
            if (!string.IsNullOrWhiteSpace(dimensionAtObservation))
            {
                _dimensionAtObservation = dimensionAtObservation;
            }

            IsExplicitMeasures = isExplicitMeasures;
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
        /// <exception cref="ArgumentNullException"><paramref name="payloadSt"/> is <see langword="null" />.</exception>
        public DatasetStructureReferenceCore(PayloadStructureType payloadSt)
        {
            if (payloadSt == null)
            {
                throw new ArgumentNullException("payloadSt");
            }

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
        /// <exception cref="ArgumentNullException"><paramref name="payloadSt"/> is <see langword="null" />.</exception>
        public DatasetStructureReferenceCore(GenericMetadataStructureType payloadSt)
        {
            if (payloadSt == null)
            {
                throw new ArgumentNullException("payloadSt");
            }
            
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
        /// Gets or sets a value indicating whether this instance is explicit measures.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is explicit measures; otherwise, <c>false</c>.
        /// </value>
        public bool IsExplicitMeasures { get; set; }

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