// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureParsingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure parsing manager implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.message;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects;
    using Org.Sdmxsource.Sdmx.Structureparser.Workspace;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Log;
    using Org.Sdmxsource.XmlHelper;

    using Structure = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.Structure;
    using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V10.message.StructureType;

    ////using Org.Sdmxsource.Sdmx.Ediparser.Manager;
    ////using Org.Sdmxsource.Sdmx.Ediparser.Model;

    /// <summary>
    ///     The structure parsing manager implementation.
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="StructureParsingManager" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureParsingManager.cs" lang="cs" />
    /// </example>
    public class StructureParsingManager : BaseParsingManager, IStructureParsingManager
    {
        #region Static Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureParsingManager));

        #endregion

        #region Fields

        /// <summary>
        ///     The external reference manager.
        /// </summary>
        private readonly IExternalReferenceManager _externalReferenceManager = new ExternalReferenceManager();

        ////private EdiParseManager ediParseManager;

        /// <summary>
        ///     The provision parsing manager.
        /// </summary>
        private readonly IProvisionParsingManager _provisionParsingManager = new ProvisionParsingManager();

        /// <summary>
        ///     The registration parsing manager.
        /// </summary>
        private readonly IRegistrationParsingManager _registrationParsingManager = new RegistrationParsingManager();

        /// <summary>
        ///     The _sdmx objects builder.
        /// </summary>
        private readonly ISdmxObjectsBuilder _sdmxObjectsBuilder = new SdmxObjectsBuilder();

        /// <summary>
        ///     The subscription parsing manager.
        /// </summary>
        private readonly ISubscriptionParsingManager _subscriptionParsingManager = new SubscriptionParsingManager();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureParsingManager"/> class.
        /// </summary>
        public StructureParsingManager()
            : this(SdmxSchemaEnumType.Null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureParsingManager"/> class.
        /// </summary>
        /// <param name="sdmxSchema">
        /// The SDMX schema.
        /// </param>
        public StructureParsingManager(SdmxSchemaEnumType sdmxSchema)
            : base(sdmxSchema)
        {
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Build workspace.
        /// </summary>
        /// <param name="sdmxObjects">
        /// The input SDMX objects.
        /// </param>
        /// <param name="settings">
        /// The settings.
        /// </param>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureWorkspace"/>.
        /// </returns>
        public virtual IStructureWorkspace BuildWorkspace(
            ISdmxObjects sdmxObjects, ResolutionSettings settings, ISdmxObjectRetrievalManager retrievalManager)
        {
            if (settings.ResolveExternalReferences)
            {
                this._externalReferenceManager.ResolveExternalReferences(
                    sdmxObjects, settings.SubstituteExternal, settings.Lenient);
            }

            return new StructureWorkspace(
                sdmxObjects, 
                retrievalManager, 
                settings.ResolveCrossReferences, 
                settings.ResolveAgencyReferences, 
                settings.ResolutionDepth);
        }

        /// <summary>
        /// Parses a structure document OR a Registry document that contains structures.
        /// </summary>
        /// <param name="dataLocation">
        /// - the supplied structures
        /// </param>
        /// <returns>
        /// StructureWorkspace - from this structures can be retrieved in any format required
        /// </returns>
        /// <remarks>
        /// Validates the SDMX-ML against the correct schema, also validates the structure according to the SDMX standards,
        ///     using rules which can not be specified by schema.
        ///     Uses the default parsing settings, which is to not validate cross references, and therefore no <c>SdmxBeanRetrievalManager</c> is
        ///     required.
        /// </remarks>
        public virtual IStructureWorkspace ParseStructures(IReadableDataLocation dataLocation)
        {
            var settings = new ResolutionSettings(
                ResolveExternalSetting.DoNotResolve, ResolveCrossReferences.DoNotResolve);
            return this.ParseStructures(dataLocation, settings, null);
        }

        /// <summary>
        /// Parses a structure document OR a Registry document that contains structures.
        /// </summary>
        /// <param name="dataLocation">
        /// The structure location
        /// </param>
        /// <param name="settings">
        /// - addition settings to perform when parsing
        /// </param>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <returns>
        /// StructureWorkspace - from this structures can be retrieved in any format required
        /// </returns>
        /// <remarks>
        /// Validates the SDMX-ML against the correct schema, also validates the structure according to the SDMX standards,
        ///     using rules which can not be specified by schema.  Uses the supplied settings to perform any extra operations.  If
        ///     resolve external references is set to true, then these structures will also be validated against the Schema and business logic.
        /// </remarks>
        public virtual IStructureWorkspace ParseStructures(
            IReadableDataLocation dataLocation, ResolutionSettings settings, ISdmxObjectRetrievalManager retrievalManager)
        {
            LoggingUtil.Debug(_log, "Parse Structure request, for xml at location: " + dataLocation);
            SdmxSchemaEnumType schemaVersion = this.GetSchemaVersion(dataLocation);

            MessageEnumType structureType = this.GetMessageType(dataLocation);

            //// NOTE validation is performed during parsing, if enable.
            ////if (schemaVersionClass.IsXmlFormat())
            ////{
            ////    XMLParser.ValidateXml(dataLocation, schemaVersion);
            ////    LoggingUtil.Debug(LOG, "XML VALID");
            ////}
            ISdmxObjects beans;

            if (structureType == MessageEnumType.RegistryInterface)
            {
                RegistryMessageEnumType registryMessage = SdmxMessageUtil.GetRegistryMessageType(dataLocation);
                beans = this.ProcessRegistryInterfaceDocument(dataLocation, RegistryMessageType.GetFromEnum(registryMessage), schemaVersion);
            }
            else
            {
                using (Stream stream = dataLocation.InputStream)
                {
                    using (XmlReader reader = XMLParser.CreateSdmxMlReader(stream, schemaVersion))
                    {
                        switch (schemaVersion)
                        {
                            case SdmxSchemaEnumType.VersionOne:
                                Structure structurev1 = MessageFactory.Load<Structure, StructureType>(reader);

                                beans = this._sdmxObjectsBuilder.Build(structurev1);
                                break;
                            case SdmxSchemaEnumType.VersionTwo:
                                switch (structureType)
                                {
                                    case MessageEnumType.Structure:
                                        Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.Structure structurev2 =
                                            Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.Structure.Load(reader);
                                        beans = this._sdmxObjectsBuilder.Build(structurev2);
                                        break;
                                    case MessageEnumType.RegistryInterface:
                                        RegistryInterface registryInterface = RegistryInterface.Load(reader);
                                        beans = this._sdmxObjectsBuilder.Build(registryInterface);
                                        break;
                                    default:
                                        throw new ArgumentException(
                                            "StructureParsingManager can not parse document '" + structureType
                                            + "' was expecting Structure document or RegistryInterface document");
                                }

                                break;
                            case SdmxSchemaEnumType.VersionTwoPointOne:
                                switch (structureType)
                                {
                                    case MessageEnumType.Structure:
                                        Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure structurev21 =
                                            Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.Structure.Load(reader);
                                        beans = this._sdmxObjectsBuilder.Build(structurev21);
                                        break;
                                    case MessageEnumType.Error:
                                        beans = new SdmxObjectsImpl();
                                        break;
                                    default:
                                        throw new ArgumentException(
                                            "StructureParsingManager can not parse document '" + structureType
                                            + "' was expecting Structure document or Error document");
                                }

                                break;
                            case SdmxSchemaEnumType.Edi:
                                throw new NotImplementedException(
                                    "NO SDMX-EDI support for structures in this implementation");

                                ////EDIWorkspace ediWorkspace = ediParseManager
                                ////        .ParseEDIMessage(dataLocation);
                                ////if (ediWorkspace.HasStructures()) {
                                ////    sdmxObjects = ediWorkspace.MergedBeans;
                                ////} else {
                                ////    sdmxObjects = new SdmxObjectsImpl();
                                ////}
                                ////break;
                            default:
                                throw new ArgumentException("Schema version unsupported: " + schemaVersion.ToString());
                        }
                    }
                }
            }

            return this.BuildWorkspace(beans, settings, retrievalManager);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The process registry interface document.
        /// </summary>
        /// <param name="dataLocation">
        /// The data location.
        /// </param>
        /// <param name="registryMessage">
        /// The registry message.
        /// </param>
        /// <param name="schemaVersion">
        /// The schema version.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Schema version unsupported for RegistryInterface
        /// </exception>
        /// <exception cref="SdmxNotImplementedException">
        /// IStructureParsingManager does not support message
        /// </exception>
        private ISdmxObjects ProcessRegistryInterfaceDocument(
            IReadableDataLocation dataLocation, RegistryMessageType registryMessage, SdmxSchemaEnumType schemaVersion)
        {
            ArtifactType artifactType = registryMessage.ArtifactType;
            ISdmxObjects returnBeans = new SdmxObjectsImpl();
            switch (artifactType)
            {
                case ArtifactType.Provision:
                    returnBeans.AddIdentifiables(this._provisionParsingManager.ParseXML(dataLocation));
                    break;
                case ArtifactType.Registration:
                    {
                        /* foreach */
                        IList<IRegistrationInformation> regInfos =
                            this._registrationParsingManager.ParseRegXML(dataLocation);
                        foreach (IRegistrationInformation regInfo in regInfos)
                        {
                            returnBeans.AddRegistration(regInfo.Registration);
                        }
                    }

                    break;
                case ArtifactType.Structure:
                    using (Stream stream = dataLocation.InputStream)
                    {
                        using (XmlReader reader = XMLParser.CreateSdmxMlReader(stream, schemaVersion))
                        {
                            switch (schemaVersion)
                            {
                                case SdmxSchemaEnumType.VersionTwo:
                                    RegistryInterface rid = RegistryInterface.Load(reader);

                                    return this._sdmxObjectsBuilder.Build(rid);
                                case SdmxSchemaEnumType.VersionTwoPointOne:
                                    Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface rid21 =
                                        Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.RegistryInterface.Load(reader);

                                    return this._sdmxObjectsBuilder.Build(rid21);
                                default:
                                    throw new ArgumentException(
                                        "Schema version unsupported for RegistryInterface: " + schemaVersion, 
                                        "schemaVersion");
                            }
                        }
                    }

                case ArtifactType.Subscription:
                    returnBeans.AddIdentifiables(this._subscriptionParsingManager.ParseSubscriptionXML(dataLocation));
                    break;
                default:
                    throw new SdmxNotImplementedException(
                        "IStructureParsingManager does not support message of type : " + registryMessage.ToString());
            }

            return returnBeans;
        }

        #endregion
    }
}