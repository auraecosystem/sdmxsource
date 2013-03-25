// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureMutableWritingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure writing manager implementation.
//   It supports only a small subset of SDMX v2.0.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Manager
{
    using System;
    using System.IO;

    using Estat.Sri.SdmxStructureMutableParser.Engine.V2;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     The structure writing manager implementation.
    ///     It supports only a small subset of SDMX v2.0.
    /// </summary>
    /// <remarks>
    ///     Only the following structures are supported:
    ///     - Category Schemes (Metadataflow Ref are ignored)
    ///     - Codelists
    ///     - Concept schemes
    ///     - Dataflows
    ///     - Hierarchical Codelists
    ///     - KeyFamilies (DSD)
    /// </remarks>
    /// <example>
    ///     A sample implementation in C# of <see cref="StructureMutableWritingManager" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManagerFast.cs" lang="cs" />
    /// </example> 
    public class StructureMutableWritingManager : IStructureWritingManager
    {
        
        
        #region Static Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureMutableWritingManager));

        #endregion


        private IStructureWriterFactory _structureWriterFactory;


        public IStructureWriterFactory StructureWriterFactory
        {
            set
            {
                _structureWriterFactory = value;
            }
        }

        #region Public Methods and Operators

        /// <summary>
        /// Writes the contents of the @object out to the output stream in the version specified.
        /// </summary>
        /// <param name="sdmxObject">
        /// the sdmxObjects to write to the output stream
        /// </param>
        /// <param name="header">
        /// can be null, if null will create a default header
        /// </param>
        /// <param name="outputFormat">
        /// the output format of the message
        /// </param>
        /// <param name="outputStream">
        /// - the stream to write to, the stream is NOT closed on completion
        /// </param>
        public void WriteStructure(IMaintainableObject sdmxObject, IHeader header, IStructureFormat outputFormat, Stream outputStream)
        {
            ISdmxObjects beans = new SdmxObjectsImpl(header);
            beans.AddIdentifiable(sdmxObject);
            this.WriteStructures(beans, outputFormat, outputStream);
        }

        /// <summary>
        /// Writes the contents of the @object out to the output stream in the version specified.
        /// </summary>
        /// <param name="sdmxObject">
        /// the sdmxObjects to write to the output stream
        /// </param>
        /// <param name="header">
        /// can be null, if null will create a default header
        /// </param>
        /// <param name="outputFormat">
        /// the output format of the message
        /// </param>
        /// <param name="xmlStream">
        /// - the stream to write to, the stream is NOT closed on completion
        /// </param>
        public void WriteStructure(IMaintainableObject sdmxObject, IHeader header, IStructureFormat outputFormat, ISdmxXmlStream xmlStream)
        {
            ISdmxObjects beans = new SdmxObjectsImpl(header);
            beans.AddIdentifiable(sdmxObject);
            this.WriteStructures(beans, outputFormat, xmlStream);
        }

        /// <summary>
        /// Writes the contents of the sdmxObjects out to the output stream in the version specified.
        ///     Will write the header information contained within the SdmxObjects container if there is a header present.  If the header
        ///     is not present a default header will be created
        /// </summary>
        /// <param name="sdmxObjects">
        /// the sdmxObjects to write to the output stream
        /// </param>
        /// <param name="outputFormat">
        /// the output format of the message
        /// </param>
        /// <param name="outputStream">
        /// - the stream to write to, the stream is closed on completion
        /// </param>
        public void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, Stream outputStream)
        {
            _log.Debug("write structures in format :" + outputFormat.SdmxOutputFormat);

            SdmxSchema schemaVersion = outputFormat.SdmxOutputFormat.OutputVersion;

            if (schemaVersion.IsXmlFormat())
            {
                using (ISdmxXmlStream xmlStream = new SdmxXmlStream(outputStream, true))
                {
                    this.WriteStructures(sdmxObjects, outputFormat, xmlStream);
                }
            }
            else
            {
                throw new UnsupportedException(ExceptionCode.Unsupported, schemaVersion + " - StructureMutableWritingManager.writeStructure");
            }
        }

        /// <summary>
        /// Writes the contents of the sdmxObjects out to the output stream in the version specified.
        ///     Will write the header information contained within the SdmxObjects container if there is a header present.  If the header
        ///     is not present a default header will be created
        /// </summary>
        /// <param name="sdmxObjects">
        /// the sdmxObjects to write to the output stream
        /// </param>
        /// <param name="outputFormat">
        /// the output format of the message
        /// </param>
        /// <param name="xmlStream">
        /// - the stream to write to, the stream is closed on completion
        /// </param>
        public void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, ISdmxXmlStream xmlStream)
        {
            _log.Debug("write structures in format :" + outputFormat);
            if (!xmlStream.HasWriter)
            {
                throw new ArgumentException("ISdmxXmlStream doesnt have a Writer", "xmlStream");
            }

            SdmxSchema schemaVersion = outputFormat.SdmxOutputFormat.OutputVersion;

            if (!outputFormat.SdmxOutputFormat.IsQueryResponse && !outputFormat.SdmxOutputFormat.IsRegistryDocument)
            {
                GetStructureWritingEngine(outputFormat, xmlStream).WriteStructures(sdmxObjects);
                return;
            }

            switch (outputFormat.SdmxOutputFormat.EnumType)
            {
                case StructureOutputFormatEnumType.Csv:
                    throw new UnsupportedException("Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.Edi:
                    throw new UnsupportedException("Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV21QueryResponseDocument:
                    throw new UnsupportedException("Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV21RegistrySubmitDocument:
                    throw new UnsupportedException("Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument:
                    new RegistryInterfaceWriterV2(xmlStream.Writer).WriteStructures(sdmxObjects);
                    return;
                case StructureOutputFormatEnumType.SdmxV2RegistrySubmitDocument:
                    throw new UnsupportedException("Writing structures as  " + outputFormat + " not currently supported");
            }
        }

        #endregion

        #region Methods

        private IStructureWriterEngine GetStructureWritingEngine(IStructureFormat outputFormat, ISdmxXmlStream outputStream)
        {
            //return _structureWriterFactory.GetStructureWriterEngine(outputFormat, outputStream);
            switch (outputFormat.SdmxOutputFormat.OutputVersion.EnumType)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return new StructureWriterV2(outputStream.Writer);
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, outputStream.SdmxVersion + " - StructureMutableWritingManager.writeStructure");
            }
        }

        /// <summary>
        /// Gets the sdmx Object engine.
        /// </summary>
        /// <param name="schemaVersion">
        /// The SDMX version
        /// </param>
        /// <param name="outputStream">
        /// The outputStream.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureWriterEngine"/>.
        /// </returns>
        /// <exception cref="UnsupportedException">
        /// Unsupported Sdmx Version at <paramref name="outputStream"/>
        /// </exception>
        [Obsolete]
        private static IStructureWriterEngine GetBeanEngine(BaseConstantType<SdmxSchemaEnumType> schemaVersion, ISdmxXmlStream outputStream)
        {
            switch (schemaVersion.EnumType)
            {
                case SdmxSchemaEnumType.VersionTwo:
                    return new StructureWriterV2(outputStream.Writer);
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, outputStream.SdmxVersion + " - StructureMutableWritingManager.writeStructure");
            }
        }

        #endregion
    }
}