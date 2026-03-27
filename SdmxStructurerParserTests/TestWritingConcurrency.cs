using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Factory;
using Org.Sdmxsource.Sdmx.Structureparser.Manager;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Translator;

namespace SdmxStructureParserTests
{
    public class TestWritingConcurrency
    {
        private readonly ISdmxObjects _dataflows;
        private readonly BestMatchLanguageTranslator _translator;
        private readonly StructureWriterManager _structureWriterManager = new StructureWriterManager(new SdmxJsonStructureWriterFactory(), new SdmxStructureWriterFactory());
        private readonly StructureParsingManager _structureParsingManager = new StructureParsingManager();

        public TestWritingConcurrency()
        {
            _dataflows = BuildDataflow();
            _translator = new BestMatchLanguageTranslator([CultureInfo.GetCultureInfo("en")], _dataflows, CultureInfo.GetCultureInfo("en"));

        }

        private ISdmxObjects BuildDataflow()
        {
            var sdmxObjects = new FileInfo("tests/v21/dsd.xml").GetSdmxObjects(_structureParsingManager);
            var dsd = sdmxObjects.DataStructures.First().AsReference;
            for (int i = 0; i < 2000; i++)
            {
                var dataflow = new DataflowMutableCore();
                dataflow.Id = Guid.CreateVersion7().ToString("N");
                dataflow.AgencyId = "TEST";
                dataflow.Version = "1.2";
                dataflow.AddName("en", "Dataflow " + i);
                dataflow.AddName("fr", "Dataflow " + i);
                dataflow.AddAnnotation(new AnnotationMutableCore() { Type = "test123" });
                dataflow.DataStructureRef = dsd;
                sdmxObjects.AddDataflow(dataflow.ImmutableInstance);
            }
            return sdmxObjects;
        }

        [Parallelizable(ParallelScope.All)]
        [Repeat(100)]
        [TestCase(StructureOutputFormatEnumType.JsonV10)]
        [TestCase(StructureOutputFormatEnumType.JsonV20)]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument)]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument)]
        public void ShouldWriteDataflow(StructureOutputFormatEnumType format)
        {
            IStructureFormat structureFormat = BuildFormat(format);
            using MemoryStream memoryStream = new MemoryStream();
            _structureWriterManager.WriteStructures(_dataflows, structureFormat, memoryStream);
        }

        private IStructureFormat BuildFormat(StructureOutputFormatEnumType format)
        {
            switch (format)
            {
                case StructureOutputFormatEnumType.JsonV10:
                case StructureOutputFormatEnumType.JsonV20:
                    return new SdmxStructureJsonFormat(_translator, format);
                case StructureOutputFormatEnumType.SdmxV21StructureDocument:
                case StructureOutputFormatEnumType.SdmxV3StructureDocument:
                    return new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(format));
            }

            throw new NotImplementedException();
        }
    }
}
