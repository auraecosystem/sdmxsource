// -----------------------------------------------------------------------
// <copyright file="SdmxStructureWriterFactory.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System.IO;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class SdmxStructureWriterFactory : IStructureWriterFactory
    {
        /// <summary>
        /// The XML writer instance. May be null.
        /// </summary>
        private readonly XmlWriter _writer;

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureWriterFactory"/> class. 
        /// </summary>
        /// <param name="writer">
        /// The XML writer instance to use with SDMX-ML <see cref="IStructureWriterEngine"/>.
        /// </param>
        public SdmxStructureWriterFactory(XmlWriter writer)
        {
            this._writer = writer;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object"/> class.
        /// </summary>
        public SdmxStructureWriterFactory()
        {
        }

        public IStructureWriterEngine GetStructureWriterEngine(
            IStructureFormat structureFormat, StreamWriter streamWriter)
        {
            if (structureFormat.SdmxOutputFormat != null)
            {
                var outputFormat = structureFormat.SdmxOutputFormat;
                SdmxSchema schemaVersion = outputFormat.OutputVersion;
                if (!outputFormat.IsQueryResponse && !outputFormat.IsRegistryDocument)
                {
                    return this.GetBeanEngine(schemaVersion, streamWriter);
                }
                if (outputFormat.EnumType == StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument)
                {
                    if (this._writer != null)
                    {
                        return new RegistryQueryResponseWriterEngineV2(this._writer);
                    }

                    return new RegistryQueryResponseWriterEngineV2(streamWriter.BaseStream);
                }
            }

            return null;
        }

        private IStructureWriterEngine GetBeanEngine(SdmxSchema schemaVersion, StreamWriter stream)
        {
            switch (schemaVersion.EnumType)
            {
                case SdmxSchemaEnumType.VersionOne:
                    return this._writer != null ? new StructureWriterEngineV1(this._writer) : new StructureWriterEngineV1(stream.BaseStream);
                case SdmxSchemaEnumType.VersionTwo:
                    return this._writer != null ? new StructureWriterEngineV2(this._writer) : new StructureWriterEngineV2(stream.BaseStream);
                case SdmxSchemaEnumType.Edi:
                    return new StructureWriterEngineEdi(stream.BaseStream);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return this._writer != null ? new StructureWriterEngineV21(this._writer) : new StructureWriterEngineV21(stream.BaseStream);
                default:
                    throw new UnsupportedException(
                        ExceptionCode.Unsupported, schemaVersion + " - StructureWritingManagerImpl.writeStructure");
            }
        }
    }
}
