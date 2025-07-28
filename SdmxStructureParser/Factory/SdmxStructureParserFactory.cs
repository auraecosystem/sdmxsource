// -----------------------------------------------------------------------
// <copyright file="SdmxStructureParserFactory.cs" company="EUROSTAT">
//   Date Created : 2014-03-25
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System;
    using System.IO;
    using System.Security;
    using System.Xml;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects.sdmx30;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.XmlHelper;

    using Structure = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure;
    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.StructureType;

    /// <summary>
    /// SdmxStructureParserFactory class
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Factory.IStructureParserFactory" />
    internal class SdmxStructureParserFactory : IStructureParserFactory
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(SdmxStructureParserFactory));

        /// <summary>
        ///     If set to a value other than <see cref="MessageEnumType.Null" />, this message type will be assumed for all input
        /// </summary>
        private readonly MessageEnumType _messageType;

        /// <summary>
        ///     The provision parsing manager.
        /// </summary>
        private readonly IProvisionParsingManager _provisionParsingManager;

        /// <summary>
        ///     The registration parsing manager.
        /// </summary>
        private readonly IRegistrationParsingManager _registrationParsingManager;

        /// <summary>
        ///     The registry message type,If set to a value other than <see cref="RegistryMessageEnumType.Null" />, this registry
        ///     message type will be assumed for all input
        /// </summary>
        private readonly RegistryMessageEnumType _registryMessageType;

        /// <summary>
        ///     The sdmx objects builder.
        /// </summary>
        private readonly ISdmxObjectsBuilder _sdmxBeansBuilder;

        /// <summary>
        ///     If set to a value other than <see cref="SdmxSchemaEnumType.Null" />, this SDMX schema will be assumed for all input
        /// </summary>
        private readonly SdmxSchemaEnumType _sdmxSchema;

        /// <summary>
        ///     The subscription parsing manager.
        /// </summary>
        private readonly ISubscriptionParsingManager _subscriptionParsingManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureParserFactory" /> class.
        /// </summary>
        public SdmxStructureParserFactory()
            : this(MessageEnumType.Null, SdmxSchemaEnumType.Null, RegistryMessageEnumType.Null, null, null, null, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureParserFactory" /> class.
        /// </summary>
        /// <param name="sdmxBeansBuilder">The SDMX beans builder.</param>
        /// <param name="provisionParsingManager">The provision parsing manager.</param>
        /// <param name="registrationParsingManager">The registration parsing manager.</param>
        /// <param name="subscriptionParsingManager">The subscription parsing manager.</param>
        public SdmxStructureParserFactory(
            ISdmxObjectsBuilder sdmxBeansBuilder, 
            IProvisionParsingManager provisionParsingManager, 
            IRegistrationParsingManager registrationParsingManager, 
            ISubscriptionParsingManager subscriptionParsingManager)
            : this(
                MessageEnumType.Null, 
                SdmxSchemaEnumType.Null, 
                RegistryMessageEnumType.Null, 
                sdmxBeansBuilder, 
                provisionParsingManager, 
                registrationParsingManager, 
                subscriptionParsingManager)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureParserFactory" /> class.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="sdmxSchema">The SDMX schema.</param>
        /// <param name="registryMessageType">Type of the registry message.</param>
        /// <param name="sdmxBeansBuilder">The SDMX beans builder.</param>
        /// <param name="provisionParsingManager">The provision parsing manager.</param>
        /// <param name="registrationParsingManager">The registration parsing manager.</param>
        /// <param name="subscriptionParsingManager">The subscription parsing manager.</param>
        public SdmxStructureParserFactory(
            MessageEnumType messageType, 
            SdmxSchemaEnumType sdmxSchema, 
            RegistryMessageEnumType registryMessageType, 
            ISdmxObjectsBuilder sdmxBeansBuilder, 
            IProvisionParsingManager provisionParsingManager, 
            IRegistrationParsingManager registrationParsingManager, 
            ISubscriptionParsingManager subscriptionParsingManager)
        {
            this._messageType = messageType;
            this._sdmxSchema = sdmxSchema;
            this._registryMessageType = registryMessageType;
            this._sdmxBeansBuilder = sdmxBeansBuilder ?? new SdmxObjectsBuilder();
            this._provisionParsingManager = provisionParsingManager ?? new ProvisionParsingManager();
            this._registrationParsingManager = registrationParsingManager ?? new RegistrationParsingManager();
            this._subscriptionParsingManager = subscriptionParsingManager ?? new SubscriptionParsingManager();
        }

        /// <summary>
        /// Returns the <see cref="ISdmxObjects" />.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-ML Structure file
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="dataLocation"/> is <see langword="null" />.</exception>
        /// <exception cref="SecurityException">The <see cref="T:System.Xml.XmlReader" /> does not have sufficient permissions to access the location of the XML data.</exception>
        /// <exception cref="SdmxSyntaxException">Can not get Scheme Version from SDMX message.  Unable to determine structure type from Namespaces- please ensure this is a valid SDMX document</exception>
        /// <exception cref="XmlException">An error occurred while parsing the XML. </exception>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-ML Structure file
        /// or
        /// Error while attempting to process SDMX-ML Structure file
        /// </exception>
        public ISdmxObjects GetSdmxObjects(IReadableDataLocation dataLocation)
        {
            if (dataLocation == null)
            {
                throw new ArgumentNullException("dataLocation");
            }

            SdmxSchema schemaVersion =
                SdmxSchema.GetFromEnum(
                    this._sdmxSchema == SdmxSchemaEnumType.Null
                        ? SdmxMessageUtil.GetSchemaVersion(dataLocation)
                        : this._sdmxSchema);

            _log.DebugFormat("Schema Version : {0}", schemaVersion.EnumType);

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Edi)
            {
                return null;
            }

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Json || schemaVersion.EnumType == SdmxSchemaEnumType.JsonV20)
            {
                return null;
            }

            MessageEnumType messageType = this._messageType == MessageEnumType.Null
                                              ? SdmxMessageUtil.GetMessageType(dataLocation)
                                              : this._messageType;
            _log.DebugFormat("Message type: {0}", messageType);

            if (messageType == MessageEnumType.RegistryInterface)
            {
                var registryMessage = RegistryMessageType.GetFromEnum(
                    this._registryMessageType == RegistryMessageEnumType.Null
                        ? SdmxMessageUtil.GetRegistryMessageType(dataLocation)
                        : this._registryMessageType);
                return this.ProcessRegistryInterfaceDocument(dataLocation, registryMessage, schemaVersion.EnumType).UpdateSdmxStandard(schemaVersion.SdmxStandard);
            }

            if (schemaVersion == SdmxSchemaEnumType.VersionThree)
            {
                StaxStructureReaderEngineV3 structureReaderEngineV3 = StaxStructureReaderEngineV3.Instance;
                StructureDocumentParser structureDocumentParser = new StructureDocumentParser(dataLocation);
                try
                {
                    // each engine supports different structures, merge the results
                    ISdmxObjects structureObjects = structureReaderEngineV3.GetSdmxObjects(dataLocation);
                    structureObjects.Merge(structureDocumentParser.Build());
                    return structureObjects.UpdateSdmxStandard(schemaVersion.SdmxStandard);
                }
                catch (XmlException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-ML Structure file", e);
                }
            }
            try
            {
                using (Stream inputStream = dataLocation.InputStream)
                {
                    using (XmlReader reader = XMLParser.CreateSdmxMlReader(inputStream, schemaVersion))
                    {
                        return this.ParseSdmxStructureMessage(reader, schemaVersion.EnumType, messageType).UpdateSdmxStandard(schemaVersion.SdmxStandard);
                    }
                }
            }
            catch (XmlException e)
            {
                throw new SdmxException("Error while attempting to process SDMX-ML Structure file", e);
            }
            catch (IOException e)
            {
                throw new SdmxException("Error while attempting to process SDMX-ML Structure file", e);
            }
        }

        /// <summary>
        /// parses the sdmx structure message.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="schemaVersion">The schema version type.</param>
        /// <param name="messageType">The message type.</param>
        /// <returns>
        /// The <see cref="ISdmxObjects" />.
        /// </returns>
        /// <exception cref="ArgumentException">Structure document or RegistryInterface document was expecting 
        /// or Structure document or Error document was expecting 
        /// </exception>
        private ISdmxObjects ParseSdmxStructureMessage(
            XmlReader reader, 
            SdmxSchemaEnumType schemaVersion, 
            MessageEnumType messageType)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionOne:

                    // Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure sdV1 = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure.Factory.Parse(stream);
                    Structure structureVersionOne = MessageFactory.Load<Structure, StructureType>(reader);
                    return this._sdmxBeansBuilder.Build(structureVersionOne);
                case SdmxSchemaEnumType.VersionTwo:
                    switch (messageType)
                    {
                        case MessageEnumType.Structure:
                            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure sdv2 =
                                Org.Sdmx.Resources.SdmxMl.Schemas.V20.MessageFactory
                                    .Load<Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.Structure, Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message.StructureType>(reader);

                            // Structure sdV2 = Structure.Parse(stream);//.Factory.Parse(stream);
                            return this._sdmxBeansBuilder.Build(sdv2);
                        case MessageEnumType.RegistryInterface:
                            RegistryInterface rid = RegistryInterface.Load(reader);
                            return this._sdmxBeansBuilder.Build(rid);
                        default:
                            throw new ArgumentException(
                                "StructureParsingManagerImpl can not parse document '" + messageType
                                + "' was expecting Structure document or RegistryInterface document");
                    }

                case SdmxSchemaEnumType.VersionTwoPointOne:
                    switch (messageType)
                    {
                        case MessageEnumType.Structure:
                            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure sdv21 =
                                Org.Sdmx.Resources.SdmxMl.Schemas.V21.MessageFactory
                                    .Load<Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure, Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.StructureType>(reader);

                            // Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure sdV2_1 = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure.Parse();//.Factory.Parse(stream);
                            return this._sdmxBeansBuilder.Build(sdv21);
                        case MessageEnumType.Error:
                            return new SdmxObjectsImpl();
                        default:
                            throw new ArgumentException(
                                "StructureParsingManagerImpl can not parse document '" + messageType
                                + "' was expecting Structure document or Error document");
                    }
            }

            return null;
        }

        /// <summary>
        ///     Processes the registry interface document.
        /// </summary>
        /// <param name="dataLocation">
        ///     The data location.
        /// </param>
        /// <param name="registryMessage">
        ///     The registry message type.
        /// </param>
        /// <param name="schemaVersion">
        ///     The schema version type.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        private ISdmxObjects ProcessRegistryInterfaceDocument(
            IReadableDataLocation dataLocation, 
            RegistryMessageType registryMessage, 
            SdmxSchemaEnumType schemaVersion)
        {
            ArtifactType artifactType = registryMessage.ArtifactType;
            ISdmxObjects returnBeans = new SdmxObjectsImpl();
            switch (artifactType)
            {
                case ArtifactType.Provision:
                    returnBeans.AddIdentifiables(this._provisionParsingManager.ParseXML(dataLocation));
                    break;
                case ArtifactType.Registration:
                    foreach (IRegistrationInformation regInfo in this._registrationParsingManager.ParseRegXML(dataLocation))
                    {
                        returnBeans.AddRegistration(regInfo.Registration);
                    }

                    break;
                case ArtifactType.Structure:
                    switch (schemaVersion)
                    {
                        case SdmxSchemaEnumType.VersionTwo:
                            RegistryInterface rid;
                            using (Stream inputStream = dataLocation.InputStream)
                            {
                                using (XmlReader reader = XMLParser.CreateSdmxMlReader(inputStream, schemaVersion))
                                {
                                    rid = RegistryInterface.Load(reader);
                                }
                            }

                            return this._sdmxBeansBuilder.Build(rid);
                        case SdmxSchemaEnumType.VersionTwoPointOne:
                            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface rid21;
                            using (Stream inputStream = dataLocation.InputStream)
                            {
                                using (XmlReader reader = XMLParser.CreateSdmxMlReader(inputStream, schemaVersion))
                                {
                                    rid21 = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface.Load(
                                        reader);
                                }
                            }

                            return this._sdmxBeansBuilder.Build(rid21);
                        default:
                            throw new ArgumentException(
                                "Schema version unsupported for RegistryInterfaceDocument: " + schemaVersion);
                    }

                case ArtifactType.Subscription:
                    returnBeans.AddIdentifiables(this._subscriptionParsingManager.ParseSubscriptionXML(dataLocation));
                    break;
                default:
                    throw new SdmxNotImplementedException(
                        "StructureParsingManager does not support message of type : " + registryMessage.EnumType);
            }

            return returnBeans;
        }
    }
}