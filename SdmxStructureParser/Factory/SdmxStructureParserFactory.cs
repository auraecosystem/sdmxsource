// -----------------------------------------------------------------------
// <copyright file="SdmxStructureParserFactory.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System;
    using System.IO;
    using System.Xml;
    using log4net;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.message;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Util.Log;
    using Org.Sdmxsource.XmlHelper;

    class SdmxStructureParserFactory : IStructureParserFactory
    {
        #region Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILog _log = LogManager.GetLogger(typeof(SdmxStructureParserFactory));

        /// <summary>
        ///     The sdmx objects builder.
        /// </summary>
        private ISdmxObjectsBuilder _sdmxBeansBuilder;

        /// <summary>
        ///     The provision parsing manager.
        /// </summary>
        private IProvisionParsingManager _provisionParsingManager;

        /// <summary>
        ///     The registration parsing manager.
        /// </summary>
        private IRegistrationParsingManager _registrationParsingManager;

        /// <summary>
        ///     The subscription parsing manager.
        /// </summary>
        private ISubscriptionParsingManager _subscriptionParsingManager;

        #endregion

        /// <summary>
        /// Returns the <see cref="ISdmxObjects"/>.
        /// </summary>
        /// <param name="dataLocation">
        /// The data location.
        /// </param>
        /// <param name="stream">
        /// The stream.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        public ISdmxObjects GetSdmxObjects(IReadableDataLocation dataLocation)
        {
            SdmxSchemaEnumType schemaVersion = SdmxSchemaEnumType.Null;
            try
            {
                schemaVersion = SdmxMessageUtil.GetSchemaVersion(dataLocation);
            }
            catch (Exception)
            {
                return null;
            }

            _log.Debug("Schema Version : " + schemaVersion);

            if (schemaVersion == SdmxSchemaEnumType.Edi)
                return null;

            MessageEnumType messageType = SdmxMessageUtil.GetMessageType(dataLocation);
            _log.Debug("Message type: " + messageType);

            if (schemaVersion.IsXmlFormat())
            {
                _log.Debug("Validate XML");
                XMLParser.ValidateXml(dataLocation, schemaVersion);
                LoggingUtil.Debug(_log, "XML VALID");
            }

            RegistryMessageEnumType registryMessage = RegistryMessageEnumType.Null;
            if (messageType == RegistryMessageEnumType.RegistryInterface)
            {
                registryMessage = SdmxMessageUtil.GetRegistryMessageType(dataLocation);
                return ProcessRegistryInterfaceDocument(dataLocation, registryMessage, schemaVersion);
            }

            Stream stream = dataLocation.InputStream;
            try
            {
                return ParseSdmxStructureMessage(dataLocation.InputStream, schemaVersion, messageType);
            }
            catch (XmlException e)
            {
                throw new SdmxException(e, "Error while attempting to process SDMX-ML Structure file");
            }
            catch (IOException e)
            {
                throw new SdmxException(e, "Error while attempting to process SDMX-ML Structure file");
            }
            finally
            {
                StreamUtil.CloseStream(stream);
            }
        }

        /// <summary>
        /// parses the sdmx structure message.
        /// </summary>
        /// <param name="stream">
        /// The stream.
        /// </param>
        /// <param name="schemaVersion">
        /// The schema version type.
        /// </param>
        /// <param name="messageType">
        /// The message type.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        private ISdmxObjects ParseSdmxStructureMessage(Stream stream, SdmxSchemaEnumType schemaVersion, MessageEnumType messageType)
        {
            switch (schemaVersion)
            {
                case SdmxSchemaEnumType.VersionOne:
                    Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure sdV1 = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure.Factory.Parse(stream);
                    return _sdmxBeansBuilder.Build(sdV1);
                case SdmxSchemaEnumType.VersionTwo:
                    switch (messageType)
                    {
                        case MessageEnumType.Structure:
                            Structure sdV2 = Structure.Factory.Parse(stream);
                            return _sdmxBeansBuilder.Build(sdV2);
                        case MessageEnumType.RegistryInterface:
                            RegistryInterface rid = RegistryInterface.Factory.Parse(stream);
                            return _sdmxBeansBuilder.Build(rid);
                        default:
                            throw new ArgumentException("StructureParsingManagerImpl can not parse document '" + messageType + "' was expecting Structure document or RegistryInterface document");
                    }
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    switch (messageType)
                    {
                        case MessageEnumType.Structure:
                            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure sdV2_1 = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure.Factory.Parse(stream);
                            return _sdmxBeansBuilder.Build(sdV2_1);
                        case MessageEnumType.Error:
                            return new SdmxObjectsImpl();
                        default:
                            throw new ArgumentException("StructureParsingManagerImpl can not parse document '" + messageType + "' was expecting Structure document or Error document");
                    }
            }
            return null;
        }

        /// <summary>
        /// Processes the registry interface document.
        /// </summary>
        /// <param name="dataLocation">
        /// The data location.
        /// </param>
        /// <param name="registryMessage">
        /// The registry message type.
        /// </param>
        /// <param name="schemaVersion">
        /// The schema version type.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        private ISdmxObjects ProcessRegistryInterfaceDocument(IReadableDataLocation dataLocation, RegistryMessageEnumType registryMessage, SdmxSchemaEnumType schemaVersion)
        {
            ArtifactType artifactType = registryMessage.GetArtifactType();
            ISdmxObjects returnBeans = new SdmxObjectsImpl();
            switch (artifactType)
            {
                case ArtifactType.Provision:
                    returnBeans.AddIdentifiables(_provisionParsingManager.ParseXML(dataLocation));
                    break;
                case ArtifactType.Registration:
                    foreach (IRegistrationInformation regInfo in _registrationParsingManager.ParseRegXML(dataLocation))
                        returnBeans.AddRegistration(regInfo.Registration);
                    break;
                case ArtifactType.Structure:
                    Stream stream = dataLocation.InputStream;
                    try
                    {
                        switch (schemaVersion)
                        {
                            case SdmxSchemaEnumType.VersionTwo:
                                RegistryInterface rid = RegistryInterface.Factory.Parse(stream);
                                return _sdmxBeansBuilder.Build(rid);
                            case SdmxSchemaEnumType.VersionTwoPointOne:
                                Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface rid2_1 = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface.Factory.Parse(stream);
                                return _sdmxBeansBuilder.Build(rid2_1);
                            default:
                                throw new ArgumentException("Schema version unsupported for RegistryInterfaceDocument: " + schemaVersion.ToString());
                        }

                    }
                    catch (XmlException e)
                    {
                        throw new SdmxException(e.StackTrace);
                    }
                    catch (IOException e)
                    {
                        throw new SdmxException(e.StackTrace);
                    }
                    finally
                    {
                        if (stream != null)
                            StreamUtil.CloseStream(stream);
                    }
                case ArtifactType.Subscription:
                    returnBeans.AddIdentifiables(_subscriptionParsingManager.ParseSubscriptionXML(dataLocation));
                    break;
                default:
                    throw new SdmxNotImplementedException("StructureParsingManager does not support message of type : " + registryMessage.ToString());
            }
            return returnBeans;
        }
    }
}
