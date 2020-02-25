using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.DataParser.Engine;
using Org.Sdmxsource.Sdmx.DataParser.Manager;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Metadata;
using Org.Sdmxsource.Util.Io;

namespace SdmxDataParserTests
{
    /// <summary>
    /// Test unit for MetadataSetWriterEngineJsonV1 <see cref="SdmxException"/>
    /// </summary>
    [TestFixture]
    public class MetadataSetWriterEngineJsonV1Tests
    {
        [Test]
        public void TestSerializingMetadataSet()
        {
            #region Create Metdataset

            GenericMetadata metadata = new GenericMetadata();
            var header = new GenericMetadataHeaderType();
            var structureType = new GenericMetadataStructureType();
            var structure = new MetadataStructureReferenceType();
            var refType = new MetadataStructureRefType();
            refType.agencyID = "ESTAT";
            refType.id = "NATACC_MSD";
            refType.version = "1.5";
            structure.SetTypedRef(refType);
            structureType.Structure = structure;
            structureType.structureID = "urn:sdmx:org.sdmx.infomodel.metadatastructure.MetadataStructure=ESTAT:NATACC_MSD(1.5)";
            header.Structure.Add(structureType);
            metadata.Content.Header = header;

            // TODO add DataSet to metadata
            var newDataSet = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.MetadataSetType();

            newDataSet.setID = "TEST_PRES";

            newDataSet.publicationPeriod = "20200201-20201201";
            //newDataSet.publicationYear
            newDataSet.reportingBeginDate = "2020-02-01";
            newDataSet.reportingEndDate = "2020-02-01";
            newDataSet.validFromDate = new System.DateTime(2020, 2, 1);
            newDataSet.validToDate = new System.DateTime(2020, 12, 31);

            newDataSet.Name.Add(new Name() { lang = "it", TypedValue = "test isPresentational" });


            newDataSet.structureRef = "urn:sdmx:org.sdmx.infomodel.metadatastructure.MetadataStructure=ESTAT:NATACC_MSD(1.5)";

            var newReport = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReportType();
            newReport.id = "A";

            //START Annotation
            var itemReportedAttributeType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReportedAttributeType();
            itemReportedAttributeType.Annotations = new Annotations();

            itemReportedAttributeType.Annotations.Annotation = new List<AnnotationType>();

            var itemAnnotationType = new AnnotationType();
            itemAnnotationType.id = "ReportId";
            itemAnnotationType.AnnotationText.Add(new Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType { TypedValue = "18", lang = "en" });
            itemReportedAttributeType.Annotations.Annotation.Add(itemAnnotationType);

            itemAnnotationType = new AnnotationType();
            itemAnnotationType.id = "MetadataSetId";
            itemAnnotationType.AnnotationText.Add(new Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType { TypedValue = "6", lang = "en" });
            itemReportedAttributeType.Annotations.Annotation.Add(itemAnnotationType);

            itemAnnotationType = new AnnotationType();
            itemAnnotationType.id = "ReportStateId";
            itemAnnotationType.AnnotationText.Add(new Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType { TypedValue = "4", lang = "en" });
            itemReportedAttributeType.Annotations.Annotation.Add(itemAnnotationType);

            itemAnnotationType = new AnnotationType();
            itemAnnotationType.id = "ReportStateName";
            itemAnnotationType.AnnotationText.Add(new Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType { TypedValue = "DRAFT", lang = "en" });
            itemReportedAttributeType.Annotations.Annotation.Add(itemAnnotationType);

            newReport.Annotations = itemReportedAttributeType.Annotations;
            //END Annotation

            //START Target

            var mainTarget = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.TargetType();
            mainTarget.id = "NATACC";
            newReport.Target = mainTarget;
            var listReferenceValueType = new List<Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReferenceValueType>();

            var itemReferenceValueType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReferenceValueType();
            itemReferenceValueType.id = "DATA_PROVIDER";
            var itemObjectReferenceType = new ObjectReferenceType();
            itemObjectReferenceType.URN = new List<Uri>();
            itemObjectReferenceType.URN.Add(new System.Uri("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=ECB:ECB_EXR1(1.0)"));
            itemReferenceValueType.ObjectReference = itemObjectReferenceType;
            listReferenceValueType.Add(itemReferenceValueType);

            itemReferenceValueType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReferenceValueType();
            itemReferenceValueType.id = "TIME_PERIOD";
            itemObjectReferenceType = new ObjectReferenceType();
            itemObjectReferenceType.URN = new List<Uri>();
            itemObjectReferenceType.URN.Add(new System.Uri("urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=ECB:ECB_EXR1(1.0)"));
            itemReferenceValueType.ObjectReference = itemObjectReferenceType;
            listReferenceValueType.Add(itemReferenceValueType);

            itemReferenceValueType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReferenceValueType();
            itemReferenceValueType.id = "DATAFLOW";
            itemObjectReferenceType = new ObjectReferenceType();
            itemObjectReferenceType.URN = new List<Uri>();
            itemObjectReferenceType.URN.Add(new Uri("urn:sdmx:org.sdmx.infomodel.datastructure.Dataflow=IT1:AAA(1.0)"));
            itemReferenceValueType.ObjectReference = itemObjectReferenceType;
            listReferenceValueType.Add(itemReferenceValueType);

            mainTarget.ReferenceValue = listReferenceValueType;
            //END Target


            //START AttributeSet
            var itemAttributeSetType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.AttributeSetType();
            itemReportedAttributeType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReportedAttributeType();
            itemReportedAttributeType.id = "COMMENT_DSET";
            itemReportedAttributeType.value = "348";
            itemAttributeSetType.ReportedAttribute.Add(itemReportedAttributeType);
            itemAttributeSetType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.AttributeSetType();
            itemReportedAttributeType = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic.ReportedAttributeType();
            itemReportedAttributeType.id = "COMMENT_DSET";
            itemReportedAttributeType.value = "349";
            itemAttributeSetType.ReportedAttribute.Add(itemReportedAttributeType);
            newReport.AttributeSet = itemAttributeSetType;
            //END AttributeSet

            //var newDataProvider = new Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.DataProviderReferenceType();
            //newDataSet.DataProvider = newDataProvider;

            newDataSet.Report.Add(newReport);
            metadata.Content.DataSet.Add(newDataSet);

            IMetadata metadataObject = new MetadataObjectCore(metadata);

            #endregion



            var format = new SdmxStructureSpecificMetadataFormat(StructureOutputFormatEnumType.JsonV10);

            //Serializer
            var stream = new MemoryStream();
            IMetadataWriterEngine swe = new MetadataSetWriterEngineJsonV1(stream, format);
            swe.WriteMetadataSet(null, metadataObject.MetadataSet.ToArray());
            
            var strJson = Encoding.UTF8.GetString(stream.ToArray());


            //Deserializer
            Encoding encoding = Encoding.UTF8;
            MemoryReadableLocation mrl = new MemoryReadableLocation(encoding.GetBytes(strJson));
            
            IMetadatasetsParsingManager metaParsing = new MetadatasetsParsingJsonManager(format);
            IMetadata metadataObjectParsed = metaParsing.BuildMetadataset(mrl);

            

            Assert.AreEqual("a", "a");
        }
    }
}

