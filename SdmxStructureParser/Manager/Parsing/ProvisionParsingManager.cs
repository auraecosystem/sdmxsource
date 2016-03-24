// -----------------------------------------------------------------------
// <copyright file="ProvisionParsingManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Registry;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.XmlHelper;

    /// <summary>
    ///     The provision parsing manager implementation.
    /// </summary>
    public class ProvisionParsingManager : BaseParsingManager, IProvisionParsingManager
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionParsingManager" /> class.
        /// </summary>
        public ProvisionParsingManager()
        {
        }

        // TODO Handle error responses

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionParsingManager" /> class.
        /// </summary>
        /// <param name="sdmxSchema">
        ///     The sdmx schema.
        /// </param>
        public ProvisionParsingManager(SdmxSchemaEnumType sdmxSchema)
            : base(sdmxSchema)
        {
        }

        /// <summary>
        ///     Process a SMDX document to retrieve the Provisions, these can either be in
        ///     a QueryProvisionResponse message or inside a SubmitProvisionRequest message
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location of the SDMX document
        /// </param>
        /// <returns>
        ///     The Provisions from <paramref name="dataLocation" />
        /// </returns>
        /// <exception cref="XmlException">An error occurred while parsing the XML. </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        public virtual IList<IProvisionAgreementObject> ParseXML(IReadableDataLocation dataLocation)
        {
            if (dataLocation == null)
            {
                throw new ArgumentNullException("dataLocation");
            }

            SdmxSchemaEnumType schemaVersion = this.GetSchemaVersion(dataLocation);
            XMLParser.ValidateXml(dataLocation, schemaVersion);
            Stream stream = dataLocation.InputStream;
            XmlReader reader = XMLParser.CreateSdmxMlReader(stream, schemaVersion);

            IList<IProvisionAgreementObject> returnList = new List<IProvisionAgreementObject>();
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    RegistryInterface rid = RegistryInterface.Load(reader);
                    if (rid.QueryProvisioningResponse != null
                        && rid.QueryProvisioningResponse.ProvisionAgreement != null)
                    {
                        /* foreach */
                        foreach (ProvisionAgreementType provType in
                            rid.QueryProvisioningResponse.ProvisionAgreement)
                        {
                            returnList.Add(new ProvisionAgreementObjectCore(provType));
                        }

                        // FUNC Support provisions by these types
                        if (ObjectUtil.ValidCollection(rid.QueryProvisioningResponse.DataflowRef))
                        {
                            throw new SdmxNotImplementedException(ExceptionCode.Unsupported, "Provision for Dataflow");
                        }

                        if (ObjectUtil.ValidCollection(rid.QueryProvisioningResponse.MetadataflowRef))
                        {
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Provision for Metadataflow");
                        }

                        if (ObjectUtil.ValidCollection(rid.QueryProvisioningResponse.DataProviderRef))
                        {
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Provision for Dataprovider");
                        }
                    }

                    if (rid.SubmitProvisioningRequest != null
                        && rid.SubmitProvisioningRequest.ProvisionAgreement != null)
                    {
                        /* foreach */
                        foreach (ProvisionAgreementType provType0 in rid.SubmitProvisioningRequest.ProvisionAgreement)
                        {
                            returnList.Add(new ProvisionAgreementObjectCore(provType0));
                        }

                        // FUNC Support provisions by these types
                        if (ObjectUtil.ValidCollection(rid.SubmitProvisioningRequest.DataflowRef))
                        {
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Submit Provision for Dataflow");
                        }

                        if (ObjectUtil.ValidCollection(rid.SubmitProvisioningRequest.MetadatataflowRef))
                        {
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Submit Provision for Metadataflow");
                        }

                        if (ObjectUtil.ValidCollection(rid.SubmitProvisioningRequest.DataProviderRef))
                        {
                            throw new SdmxNotImplementedException(
                                ExceptionCode.Unsupported, 
                                "Submit Provision for Dataprovider");
                        }
                    }

                    break;
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, schemaVersion);
            }

            return returnList;
        }
    }
}