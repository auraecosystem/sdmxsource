// -----------------------------------------------------------------------
// <copyright file="SdmxStructureWriterFactory.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System.IO;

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
                    return new StructureWriterEngineV1(stream.BaseStream);
                case SdmxSchemaEnumType.VersionTwo:
                    return new StructureWriterEngineV2(stream.BaseStream);
                case SdmxSchemaEnumType.Edi:
                    return new StructureWriterEngineEdi(stream.BaseStream);
                case SdmxSchemaEnumType.VersionTwoPointOne:
                    return new StructureWriterEngineV21(stream.BaseStream);
                default:
                    throw new UnsupportedException(
                        ExceptionCode.Unsupported, schemaVersion + " - StructureWritingManagerImpl.writeStructure");
            }
        }
    }
}
