// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureWritingManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The structure writing manager implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager
{
    using System.IO;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     The structure writing manager implementation.
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="StructureWritingManager" />.
    ///     <code source="..\ReUsingExamples\Structure\ReUsingStructureWritingManager.cs" lang="cs" />
    /// </example>
    public class StructureWritingManager : IStructureWritingManager
    {
        #region Static Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(StructureWritingManager));

        #endregion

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
        public virtual void WriteStructure(
            IMaintainableObject sdmxObject, IHeader header, StructureOutputFormat outputFormat, Stream outputStream)
        {
            ISdmxObjects beans = new SdmxObjectsImpl(header);
            beans.AddIdentifiable(sdmxObject);
            this.WriteStructures(beans, outputFormat, outputStream);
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
        public virtual void WriteStructures(
            ISdmxObjects sdmxObjects, StructureOutputFormat outputFormat, Stream outputStream)
        {
            _log.Debug("write structures in format :" + outputFormat);

            SdmxSchema schemaVersion = outputFormat.OutputVersion;
            if (!outputFormat.IsQueryResponse && !outputFormat.IsRegistryDocument)
            {
                GetBeanEngine(schemaVersion, outputStream).WriteStructures(sdmxObjects);
                return;
            }

            switch (outputFormat.EnumType)
            {
                case StructureOutputFormatEnumType.Csv:
                    throw new UnsupportedException(
                        "Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.Edi:
                    throw new UnsupportedException(
                        "Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV21QueryResponseDocument:
                    throw new UnsupportedException(
                        "Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV21RegistrySubmitDocument:
                    throw new UnsupportedException(
                        "Writing structures as  " + outputFormat + " not currently supported");
                case StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument:
                    new RegistryQueryResponseWritingEngineV2(outputStream).WriteStructures(sdmxObjects);
                    return;
                case StructureOutputFormatEnumType.SdmxV2RegistrySubmitDocument:
                    throw new UnsupportedException(
                        "Writing structures as  " + outputFormat + " not currently supported");
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sdmx Object engine.
        /// </summary>
        /// <param name="schemaVersion">
        /// The schema version.
        /// </param>
        /// <param name="outputStream">
        /// The outputStream.
        /// </param>
        /// <returns>
        /// The <see cref="IStructureWritingEngine"/>.
        /// </returns>
        /// <exception cref="UnsupportedException">
        /// Unsupported value at <paramref name="schemaVersion"/>
        /// </exception>
        private static IStructureWritingEngine GetBeanEngine(
            BaseConstantType<SdmxSchemaEnumType> schemaVersion, Stream outputStream)
        {
            switch (schemaVersion.EnumType)
            {
                case SdmxSchemaEnumType.VersionOne:
                    return new StructureWritingEngineV1(outputStream);
                case SdmxSchemaEnumType.VersionTwo:
                    return new StructureWritingEngineV2(outputStream);
                case SdmxSchemaEnumType.Edi:
                    return new StructureWritingEngineEDI(outputStream);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return new StructureWritingEngineV21(outputStream);
                default:
                    throw new UnsupportedException(
                        ExceptionCode.Unsupported, schemaVersion + " - StructureWritingManager.writeStructure");
            }
        }

        #endregion
    }
}