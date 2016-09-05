using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using org.sdmxsource.sdmx.dataparser.transform;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Engine.Reader;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.DataParser.Transform;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util.Extensions;
using Org.Sdmxsource.Util.Io;
using Org.Sdmxsource.XmlHelper;

namespace SdmxDataParserTests
{
    [TestFixture]
    class DataReaderWriterTransformTests
    {
        public IDataReaderWriterTransform CreateSUT()
        {
            return new DataReaderWriterTransform();
        }

        [Test]
        public void CopyDatasetToWriterForNonTimePeriod()
        {
            var dsd = BuildDsd();
            var outfile = string.Format(CultureInfo.InvariantCulture, "f:\\{0}-multi.xml", DataEnumType.Generic21);
            using (var sourceData = new ReadableDataLocationFactory().GetReadableDataLocation(new FileInfo(@"tests\Data\Generic-VersionTwoPointOne.xml")))
            using (Stream writer = File.Create(outfile))
            using (var dataWriter = new DataWriterManager().GetDataWriterEngine(new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21)), writer))
            {
                var dataReaderEngine = new GenericDataReaderEngine(sourceData, null, dsd);
                dataReaderEngine.MoveNextDataset();
                var dataReaderWriterTransform = CreateSUT();
                dataReaderWriterTransform.CopyDatasetToWriter(dataReaderEngine, dataWriter, "FREQ", true, 10, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), true, true);
            }

            using (var fileReadableDataLocation = new FileReadableDataLocation(outfile))
            {
                XMLParser.ValidateXml(fileReadableDataLocation, SdmxSchemaEnumType.VersionTwoPointOne);    
            }
            
        }

        [Test]
        public void CopyDatasetToWriterForTimePeriod()
        {
            var dsd = BuildDsd();
            var outfile = string.Format(CultureInfo.InvariantCulture, "f:\\{0}-multi.xml", DataEnumType.Generic21);
            using (var sourceData = new ReadableDataLocationFactory().GetReadableDataLocation(new FileInfo(@"tests\Data\Generic-VersionTwoPointOne.xml")))
            using (Stream writer = File.Create(outfile))
            using (var dataWriter = new DataWriterManager().GetDataWriterEngine(new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21)), writer))
            {
                var dataReaderEngine = new GenericDataReaderEngine(sourceData, null, dsd);
                dataReaderEngine.MoveNextDataset();
                var dataReaderWriterTransform = CreateSUT();
                dataReaderWriterTransform.CopyDatasetToWriter(dataReaderEngine, dataWriter, "TIME_PERIOD", true, 10, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), true, true);
            }

            
            using (var fileReadableDataLocation = new FileReadableDataLocation(outfile))
            {
                XMLParser.ValidateXml(fileReadableDataLocation, SdmxSchemaEnumType.VersionTwoPointOne);    
            }
            
        }


        [Test]
        public void CopyToWriterForTimePeriod()
        {
            var dsd = BuildDsd();
            var outfile = string.Format(CultureInfo.InvariantCulture, "f:\\{0}-multi.xml", DataEnumType.Generic21);
            using (var sourceData = new ReadableDataLocationFactory().GetReadableDataLocation(new FileInfo(@"tests\Data\Generic-VersionTwoPointOne.xml")))
            using (Stream writer = File.Create(outfile))
            using (var dataWriter = new DataWriterManager().GetDataWriterEngine(new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21)), writer))
            {
                var dataReaderEngine = new GenericDataReaderEngine(sourceData, null, dsd);
                dataReaderEngine.MoveNextDataset();
                var dataReaderWriterTransform = CreateSUT();
                dataReaderWriterTransform.CopyToWriter(dataReaderEngine, dataWriter, "TIME_PERIOD",true);
            }

            using (var fileReadableDataLocation = new FileReadableDataLocation(outfile))
            {
                XMLParser.ValidateXml(fileReadableDataLocation, SdmxSchemaEnumType.VersionTwoPointOne);
            }
        }


        //[Test]
        //public void WriteKeyableToWriterTimePeriod()
        //{
        //    var dsd = BuildDsd();
        //    var outfile = string.Format(CultureInfo.InvariantCulture, "f:\\{0}-multi.xml", DataEnumType.Generic21);
        //    using (var sourceData = new ReadableDataLocationFactory().GetReadableDataLocation(new FileInfo(@"tests\Data\Generic-VersionTwoPointOne.xml")))
        //    using (Stream writer = File.Create(outfile))
        //    using (var dataWriter = new DataWriterManager().GetDataWriterEngine(new SdmxDataFormatCore(DataType.GetFromEnum(DataEnumType.Generic21)), writer))
        //    {
        //        var dataReaderEngine = new GenericDataReaderEngine(sourceData, null, dsd);
        //        dataReaderEngine.MoveNextDataset();
        //        var dataReaderWriterTransform = CreateSUT();
        //        dataReaderEngine.MoveNextKeyable();
        //        dataReaderWriterTransform.WriteKeyableToWriter(dataReaderEngine, dataWriter,dataReaderEngine.CurrentKey,10);
        //    }

        //    using (var fileReadableDataLocation = new FileReadableDataLocation(outfile))
        //    {
        //        XMLParser.ValidateXml(fileReadableDataLocation, SdmxSchemaEnumType.VersionTwoPointOne);
        //    }
        //}


        /// <summary>
        /// Builds the DSD.
        /// </summary>
        /// <returns>
        /// The <see cref="IDataStructureObject" />.
        /// </returns>
        private static IDataStructureObject BuildDsd()
        {
            IDataStructureMutableObject dsdMutableObject = new DataStructureMutableCore { AgencyId = "TEST", Id = "TEST_DSD", Version = "1.0" };
            dsdMutableObject.AddName("en", "Test data");

            // FREQ="Q" ADJUSTMENT="N" STS_ACTIVITY="A" 
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "FREQ"),
                new StructureReferenceImpl("SDMX", "CL_FREQ", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "ADJUSTMENT"),
                new StructureReferenceImpl("SDMX", "CL_ADJUSTMENT", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "STS_ACTIVITY"),
                new StructureReferenceImpl("STS", "CL_STS_ACTIVITY", "1.0", SdmxStructureEnumType.CodeList));
            dsdMutableObject.AddDimension(
                new DimensionMutableCore { ConceptRef = new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "TIME_PERIOD"), TimeDimension = true });

            dsdMutableObject.AddPrimaryMeasure(new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "OBS_VALUE"));

            var attributeMutableObject = dsdMutableObject.AddAttribute(
                new StructureReferenceImpl("TEST", "TEST_CS", "1.0", SdmxStructureEnumType.Concept, "DECIMALS"),
                new StructureReferenceImpl("STS", "CL_DECIMALS", "1.0", SdmxStructureEnumType.CodeList));
            attributeMutableObject.AttachmentLevel = AttributeAttachmentLevel.DimensionGroup;
            attributeMutableObject.DimensionReferences.AddAll(new[] { "FREQ", "ADJUSTMENT", "STS_ACTIVITY" });
            attributeMutableObject.AssignmentStatus = "Mandatory";
            return dsdMutableObject.ImmutableInstance;
        }
    }
}
