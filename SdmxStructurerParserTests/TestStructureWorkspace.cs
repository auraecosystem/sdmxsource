// -----------------------------------------------------------------------
// <copyright file="TestStructureWorkspace.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParserTests.
//     SdmxStructureParserTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParserTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParserTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace SdmxStructureParserTests
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Linq;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Extension;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.XmlHelper;

    /// <summary>
    ///     Test unit for <see cref="IStructureParsingManager" />
    /// </summary>
    [TestFixture]
    public class TestStructureWorkspace
    {
        #region Public Methods and Operators

        /// <summary>
        /// Test the structure parsing manager.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        [Test]
        [TestCase("tests/v20/CENSAGR_CAPOAZ_GEN+IT1+1.3.xml")]
        [TestCase("tests/v20/EGR_1_TS+ESTAT+1.4.xml")]
        [TestCase("tests/v20/CATEGORY_SCHEME_ESTAT_DATAFLOWS_SCHEME.xml")]
        [TestCase("tests/v20/CENSUSHUB+ESTAT+1.1_alllevels.xml")]
        [TestCase("tests/v20/CL_SEX_v1.1.xml")]
        
        [TestCase("tests/v20/ESTAT+DEMOGRAPHY+2.1.xml")]
        [TestCase("tests/v20/ESTAT+HCL_SAMPLE+2.0.xml")]
        [TestCase("tests/v20/ESTAT+HCL_SAMPLE_NZ+2.1.xml")]
        [TestCase("tests/v20/ESTAT+SSTSCONS_PROD_M+2.0.xml")]
        [TestCase("tests/v20/ESTAT+STS+2.0.xml")]
        [TestCase("tests/v20/ESTAT+TESTLEVELS+1.0.xml")]
        [TestCase("tests/v20/ESTAT_CPI_v1.0.xml")]
        
        [TestCase("tests/v20/QueryProvisioningRequest.xml")]
        [TestCase("tests/v20/QueryProvisioningResponse.xml")]
        [TestCase("tests/v20/QueryRegistrationRequest.xml")]

        //// TODO: BUG with the URI parsing [TestCase("tests/v20/QueryRegistrationResponse.xml")]
        [TestCase("tests/v20/queryResponse-estat-sts.xml")]
        [TestCase("tests/v20/QueryResponseDataflowCategories.xml")]
        [TestCase("tests/v20/QueryStructureRequest.xml")]
        [TestCase("tests/v20/QueryStructureRequestDataflowCodelist.xml")]
        [TestCase("tests/v20/QueryStructureResponse.xml")]
        
        [TestCase("tests/v20/QUESTIONNAIRE_MSD_v0-correct.xml")]
        
        [TestCase("tests/v20/SubmitProvisioningRequest.xml")]
        [TestCase("tests/v20/SubmitProvisioningResponse.xml")]
        
        [TestCase("tests/v20/SubmitRegistrationResponse.xml")]
        [TestCase("tests/v20/SubmitStructureRequest.xml")]
        [TestCase("tests/v20/SubmitStructureResponse.xml")]
        [TestCase("tests/v20/response.xml")]
        [TestCase("tests/v20/WRDOP+US_WAWA+1.7.xml")]
        
        [TestCase("tests/v20/ESTAT+ESMS_MSD+2.2.xml")]
        
        [TestCase("tests/v20/global-registry-stub-keyfamily.xml")]
        public void TestIStructureParsingManagerV20(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }
        }

        [TestCase("tests/v20/CR1_12_data_report.xml", typeof(ArgumentException))]
        [TestCase("tests/v20/ESTAT_STS2GRP_v2.2.xml", typeof(SdmxSemmanticException))]
        [TestCase("tests/v20/query.xml", typeof(ArgumentException))]
        [TestCase("tests/v20/QUESTIONNAIRE_MSD_v0.xml", typeof(SdmxSemmanticException))]
        [TestCase("tests/v20/SDMX_Query_Type_A_NO_TRANS.xml", typeof(ArgumentException))]
        [TestCase("tests/v20/SubmitRegistrationRequest.xml", typeof(SdmxNotImplementedException))]
        [TestCase("tests/v20/SubmitSubscriptionRequest.xml", typeof(SdmxNotImplementedException))] // unsuported schema version 2
        [TestCase("tests/v20/SubmitSubscriptionResponse.xml", typeof(SdmxNotImplementedException))] // unsuported schema version 2
        [TestCase("tests/v20/imf-stub-keyfamilies.xml", typeof(SdmxSemmanticException))]
        public void TestIStructureParsingManagerV20Exception(string file, Type type)
        {
            Assert.Throws(type, (() => TestIStructureParsingManagerV20(file)));
        }

        /// <summary>
        /// Tests the parsing component text format.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="componentId">The component identifier.</param>
        /// <param name="textType">Type of the text.</param>
        [TestCase("tests/v20/ESTAT_CPI_v1.0.xml", "OBS_PRE_BREAK", TextEnumType.String)]
        [TestCase("tests/v20/ESTAT_CPI_v1.0_fixed.xml", "OBS_PRE_BREAK", TextEnumType.String)]
        public void TestParsingComponentTextFormat(string file, string componentId, TextEnumType textType)
        {
            var sdmxObjects = new FileInfo(file).GetSdmxObjects(new StructureParsingManager());
            var dsd = sdmxObjects.DataStructures.First();
            var component = dsd.GetComponent(componentId);
            Assert.IsNotNull(component.Representation);
            Assert.IsNotNull(component.Representation.TextFormat);
            Assert.AreEqual(textType, component.Representation.TextFormat.TextType.EnumType);
        }

        /// <summary>
        /// Tests the i structure parsing manager V20 code time dimension.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="expectedAgency">The expected agency.</param>
        /// <param name="expectedId">The expected identifier.</param>
        /// <param name="expectedVersion">The expected version.</param>
        [TestCase("tests/v20/WRDOP+US_WAWA+1.7.xml", "US_WAWA", "CL_ROK", "1.6")]
        public void TestIStructureParsingManagerV20CodeTimeDimension(string file, string expectedAgency, string expectedId, string expectedVersion)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
                var timeDimension = structureBeans.DataStructures.First().TimeDimension;
                Assert.IsTrue(timeDimension.HasCodedRepresentation());
                Assert.AreEqual(expectedAgency, timeDimension.Representation.Representation.AgencyId);
                Assert.AreEqual(expectedId, timeDimension.Representation.Representation.MaintainableId);
                Assert.AreEqual(expectedVersion, timeDimension.Representation.Representation.Version);
            }
        }

        /// <summary>
        /// The test i structure parsing manager v 21.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        [TestCase("tests/v21/demography.xml")]
        [TestCase("tests/v21/demography2.xml")]
        [TestCase("tests/v21/structures.xml")]
        [TestCase("tests/v21/ecb_exr_ng_full.xml")]
        
        [TestCase("tests/v21/repsonse_cl_all.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.0.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.1.xml")]
        [TestCase("tests/v21/21_IT1+SEP_IND_COSTR_PR+1.3.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1.xml")]
        [TestCase("tests/v21/Structure/TEST_5+ESTAT+1.0.xml")]
        [TestCase("tests/v21/Structure/StructureSet-sdmxv2.1-ESTAT+STS+2.0.xml")]
        [TestCase("tests/v21/Structure/AGENCIES+ESTAT+1.0.xml")]
        [TestCase("tests/v21/Structure/registry.sdmx.org.xml")]
        [TestCase("tests/v21/Structure/StructureSet_example.xml")]
        [TestCase("tests/v21/Constraint_Sample1.xml")]
        [TestCase("tests/v21/Constraint_Sample2.xml")]
        [TestCase("tests/v21/Structure/CN_DP_DS_MDS.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1-withQueryableSource.xml")]
        [TestCase("tests/v21/Structure/CN_SimpleDataSource.xml")]
        [TestCase("tests/v21/Structure/DTI_COLL_09122021_Multiple.xml")]
        [TestCase("tests/v21/Structure/Structureset_ConceptSchemeMap_testPDC2+BE2+1.0.xml")]
        [TestCase("tests/v21/Submit-Structure-Request.xml", IgnoreReason = "Not yet supported")]
        public void TestIStructureParsingManagerV21(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }
        }

        [TestCase("tests/v21/response_demo_stub.xml", typeof(SdmxSemmanticException))]
        public void TestIStructureParsingManagerV21Exception(string file, Type type)
        {
            Assert.Throws(type, (() => TestIStructureParsingManagerV21(file)));
        }
        /// <summary>
        /// Tests the i structure parsing manager component map V21.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="expectedComponentMap">The expected component map.</param>
        [TestCase("tests/v21/Structure/StructureSet-sdmxv2.1-ESTAT+STS+2.0.xml", 2)]
        public void TestIStructureParsingManagerComponentMapV21(string file, int expectedComponentMap)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
                Assert.IsNotEmpty(structureBeans.StructureSets);
                var structureMap = structureBeans.StructureSets.First(o => o.StructureMapList.Count > 0).StructureMapList.First();
                Assert.AreEqual(expectedComponentMap, structureMap.Components.Count);
            }
        }

        /// <summary>
        /// Tests the get mutable instance.
        /// </summary>
        /// <param name="file">The file.</param>
        [TestCase("tests/v21/demography.xml")]
        [TestCase("tests/v21/demography2.xml")]
        [TestCase("tests/v21/structures.xml")]
        [TestCase("tests/v21/ecb_exr_ng_full.xml")]
        [TestCase("tests/v21/repsonse_cl_all.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.0.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.1.xml")]
        [TestCase("tests/v21/21_IT1+SEP_IND_COSTR_PR+1.3.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1.xml")]
        [TestCase("tests/v21/Structure/MSDv21-TEST.xml")]
        [TestCase("tests/v21/Structure/StructureSet-sdmxv2.1-ESTAT+STS+2.0.xml")]
        [TestCase("tests/v21/Structure/StructureSet_example.xml")]
        [TestCase("tests/v21/Structure/CN_DP_DS_MDS.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1-withQueryableSource.xml")]
        [TestCase("tests/v21/Structure/Structureset_ConceptSchemeMap_testPDC2+BE2+1.0.xml")]
        [TestCase("tests/v21/Structure/CN_SimpleDataSource.xml")]
        public void TestGetMuttableInstance(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            ISdmxObjects structureBeans;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            var mutableObjects = structureBeans.MutableObjects;
            Assert.NotNull(mutableObjects);
        }

        /// <summary>
        /// The test i structure parsing manager v 21.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        [TestCase("tests/v21/demography.xml")]
        [TestCase("tests/v21/demography2.xml")]
        [TestCase("tests/v21/structures.xml")]
        [TestCase("tests/v21/ecb_exr_ng_full.xml")]
        
        [TestCase("tests/v21/repsonse_cl_all.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.0.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.1.xml")]
        [TestCase("tests/v21/21_IT1+SEP_IND_COSTR_PR+1.3.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1.xml")]
        [TestCase("tests/v21/Structure/MSDv21-TEST.xml")]
        [TestCase("tests/v21/Structure/StructureSet-sdmxv2.1-ESTAT+STS+2.0.xml")]
        [TestCase("tests/v21/Structure/StructureSet_example.xml")]
        [TestCase("tests/v21/Constraint_Sample1.xml")]
        [TestCase("tests/v21/Constraint_Sample2.xml")]
        [TestCase("tests/v21/Structure/ESTAT+CR_STSOTHER_HOUR_Q+2.1.xml")]
        [TestCase("tests/v21/Structure/CN_DP_DS_MDS.xml")]
        [TestCase("tests/v21/Structure/registry.sdmx.org.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1-withQueryableSource.xml")]
        [TestCase("tests/v21/Structure/CN_SimpleDataSource.xml")]
        [TestCase("tests/v21/Structure/Structureset_ConceptSchemeMap_testPDC2+BE2+1.0.xml")]
        [TestCase("tests/v21/Structure/ESTAT_EI_IS_M_VTG_1.0.xml")]
        public void TestReadWriteSdmxV21(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            ISdmxObjects structureBeans;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            IStructureWriterManager writerManager = new StructureWriterManager();

            var outputFileName = file + "-out.xml";
            using (Stream outputStream = File.Create(outputFileName))
            {
                writerManager.WriteStructures(structureBeans, new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument)), outputStream);
                outputStream.Flush();
            }

            using (var stream = File.OpenRead(outputFileName))
            {
                XMLParser.ValidateXml(stream, SdmxSchemaEnumType.VersionTwoPointOne);
            }
        }

        [TestCase("tests/v21/response_demo_stub.xml", typeof(SdmxSemmanticException))]
        public void TestReadWriteSdmxV21Exception(string file, Type type)
        {
            Assert.Throws(type, (() => TestReadWriteSdmxV21(file)));
        }

        [TestCase("tests/v21/Structure/ESTAT+CR_STSOTHER_HOUR_Q+2.1.xml", new [] { "VSTSOTHER_HOUR_Q", "STSOTHER_HOUR_Q" })]
        public void TestContentConstraintAttachment(string file, string [] dataflows)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            var sdmxObjects = new FileInfo(file).GetSdmxObjects(parsingManager);
            Assert.That(sdmxObjects.ContentConstraintObjects, Is.Not.Null.And.Not.Empty);
            foreach (var contentConstraintObject in sdmxObjects.ContentConstraintObjects)
            {
                var structureReference = contentConstraintObject.ConstraintAttachment.StructureReference.Where(reference => reference.TargetReference == SdmxStructureEnumType.Dataflow).Select(reference => reference.MaintainableId).ToArray();
                Assert.That(
                    structureReference.Length,
                    Is.EqualTo(dataflows.Length));

                foreach (var dataflow in dataflows)
                {
                    Assert.That(structureReference, Has.Exactly(1).EqualTo(dataflow));
                }
            }
        }

        [TestCase("tests/v21/Structure/ESTAT+CR_STSOTHER_HOUR_Q+2.1.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1-withQueryableSource.xml")]
        [TestCase("tests/v21/Structure/CN_DP_DS_MDS.xml")]
        [TestCase("tests/v21/Structure/CN_SimpleDataSource.xml")]
        [TestCase("tests/v21/Structure/OECD+CR_DF_AIR_EMSSIONS+1.0.xml")]
        public void TestContentConstraintAttachmentRoundTrip(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            var structureBeans = new FileInfo(file).GetSdmxObjects(parsingManager);
            IStructureWriterManager writerManager = new StructureWriterManager();

            var outputFileName = file + "-out.xml";
            using (Stream outputStream = File.Create(outputFileName))
            {
                writerManager.WriteStructures(structureBeans, new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument)), outputStream);
                outputStream.Flush();
            }
            
            var sdmxObjects = new FileInfo(outputFileName).GetSdmxObjects(parsingManager);
            Assert.That(sdmxObjects.ContentConstraintObjects, Is.Not.Null.And.Not.Empty);
            foreach (var contentConstraintObject in sdmxObjects.ContentConstraintObjects)
            {
                var original = structureBeans.GetContentConstraintObjects(contentConstraintObject.AsReference).First();
                Assert.That(contentConstraintObject.ConstraintAttachment.StructureReference.Count, Is.EqualTo(original.ConstraintAttachment.StructureReference.Count));
                Assert.That(contentConstraintObject.ConstraintAttachment.StructureReference.IsSupersetOf(original.ConstraintAttachment.StructureReference));

                Assert.That(contentConstraintObject.ConstraintAttachment.DeepEquals(original.ConstraintAttachment, false));
            }
        }

        /// <summary>
        /// The test i structure parsing manager v 21.
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        [TestCase("tests/v21/demography.xml")]
        [TestCase("tests/v21/demography2.xml")]
        [TestCase("tests/v21/structures.xml")]
        [TestCase("tests/v21/ecb_exr_ng_full.xml")]
        
        [TestCase("tests/v21/repsonse_cl_all.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.0.xml")]
        [TestCase("tests/v21/ESTAT_STS_3.1.xml")]
        [TestCase("tests/v21/21_IT1+SEP_IND_COSTR_PR+1.3.xml")]
        [TestCase("tests/v21/Structure/CNS_PR+UN+1.1.xml")]
        [TestCase("tests/v21/Structure/MSDv21-TEST.xml")]
        [TestCase("tests/v21/Structure/StructureSet-sdmxv2.1-ESTAT+STS+2.0.xml")]
        [TestCase("tests/v21/Structure/StructureSet_example.xml")]
        [TestCase("tests/v21/Constraint_Sample1.xml")]
        [TestCase("tests/v21/Constraint_Sample2.xml")]
        [TestCase("tests/v21/Structure/ESTAT+CR_STSOTHER_HOUR_Q+2.1.xml")]
        [TestCase("tests/v21/Structure/registry.sdmx.org.xml")]
        [TestCase("tests/v21/Structure/Structureset_ConceptSchemeMap_testPDC2+BE2+1.0.xml")]
        [TestCase("tests/v21/Structure/ESTAT_EI_IS_M_VTG_1.0.xml")]
        public void TestReadWriteSdmxV21ObjectCount(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            ISdmxObjects structureBeans;
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            IStructureWriterManager writerManager = new StructureWriterManager();

            var outputFileName = file + "-out.xml";
            using (Stream outputStream = File.Create(outputFileName))
            {
                writerManager.WriteStructures(structureBeans, new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument)), outputStream);
                outputStream.Flush();
            }

            ISdmxObjects objects2;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = parsingManager.ParseStructures(location);
                objects2 = structureWorkspace.GetStructureObjects(false);
            }

            Assert.AreEqual(structureBeans.GetAllMaintainables().Count, objects2.GetAllMaintainables().Count);
        }

        [TestCase("tests/v21/response_demo_stub.xml", typeof(SdmxSemmanticException))]
        public void TestQueryParserManagerV20DeepException(string file,  Type type)
        {
            Assert.Throws(type, (() => TestReadWriteSdmxV21ObjectCount(file)));
        }
        /// <summary>
        /// Tests the codelist with parent code.
        /// </summary>
        /// <param name="file">The file.</param>
        [TestCase("tests/v21/CL_CODELIST_PARENT.xml")]
        [TestCase("tests/v21/CL_CODELIST_PARENT2.xml")]
        public void TestCodelistWithParentCode(string file)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
                Assert.IsNotEmpty(structureBeans.Codelists);
                var codelist = structureBeans.Codelists.FirstOrDefault(o => o.Items.Any(code => !string.IsNullOrWhiteSpace(code.ParentCode)));
                Assert.NotNull(codelist);
            } 
        }

        /// <summary>
        /// The test write read big code list v 20.
        /// </summary>
        /// <param name="count">The count.</param>
        [TestCase(100)]
        [TestCase(10000)]
        [TestCase(100000)]
        [TestCase(1000000, Ignore = "true", IgnoreReason = "Enable only when profiling")]
        public void TestWriteReadBigCodeListV20(int count)
        {
            string countStr = count.ToString(CultureInfo.InvariantCulture);
            ICodelistMutableObject codelist = new CodelistMutableCore();
            codelist.Id = "CL_K" + countStr;
            codelist.AgencyId = "TEST";
            codelist.AddName("en", "Test CL with " + countStr);
            for (int i = 0; i < count; i++)
            {
                ICodeMutableObject code = new CodeMutableCore();
                code.Id = i.ToString(CultureInfo.InvariantCulture);
                code.AddName("en", "Code " + code.Id);
                codelist.AddItem(code);
            }

            var sw = new Stopwatch();
            string output = string.Format(CultureInfo.InvariantCulture, "big-2.0-immutable-codelist-{0}.xml", countStr);
            var writingManager = new StructureWriterManager();
            sw.Start();
            ICodelistObject immutableInstance = codelist.ImmutableInstance;
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "To immutable {0} took {1}", countStr, sw.Elapsed));
            CollectionAssert.IsNotEmpty(immutableInstance.Items);
            sw.Restart();
            using (FileStream writer = File.Create(output))
            {
                writingManager.WriteStructure(immutableInstance, new HeaderImpl("ZZ9", "ZZ9"), new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV2StructureDocument)), writer);
            }

            sw.Stop();
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "Writing {0} took {1}", countStr, sw.Elapsed));

            sw.Reset();
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);
            sw.Start();
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(output))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            sw.Stop();
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "Reading {0} took {1}", countStr, sw.Elapsed));
        }

        /// <summary>
        /// The test write read big code list v 21.
        /// </summary>
        /// <param name="count">
        /// The count.
        /// </param>
        [TestCase(10000)]
        [TestCase(100000)]
        [TestCase(1000000, Ignore = "true", IgnoreReason = "Enable only when profiling")]
        public void TestWriteReadBigCodeListV21(int count)
        {
            string countStr = count.ToString(CultureInfo.InvariantCulture);
            ICodelistMutableObject codelist = new CodelistMutableCore();
            codelist.Id = "CL_K" + countStr;
            codelist.AgencyId = "TEST";
            codelist.AddName("en", "Test CL with " + countStr);
            for (int i = 0; i < count; i++)
            {
                ICodeMutableObject code = new CodeMutableCore();
                code.Id = i.ToString(CultureInfo.InvariantCulture);
                code.AddName("en", "Code " + code.Id);
                codelist.AddItem(code);
            }

            var sw = new Stopwatch();
            string output = string.Format(CultureInfo.InvariantCulture, "big-2.1-immutable-codelist-{0}.xml", countStr);
            var writingManager = new StructureWriterManager();
            sw.Start();
            ICodelistObject immutableInstance = codelist.ImmutableInstance;
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "To immutable {0} took {1}", countStr, sw.Elapsed));
            CollectionAssert.IsNotEmpty(immutableInstance.Items);
            sw.Restart();
            using (FileStream writer = File.Create(output))
            {
                writingManager.WriteStructure(immutableInstance, new HeaderImpl("ZZ9", "ZZ9"), new SdmxStructureFormat(StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument)), writer);
            }

            sw.Stop();
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "Writing {0} took {1}", countStr, sw.Elapsed));

            sw.Reset();
            IStructureParsingManager parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwoPointOne);
            sw.Start();
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(output))
            {
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                Assert.NotNull(structureBeans);
            }

            sw.Stop();
            Trace.WriteLine(string.Format(CultureInfo.InvariantCulture, "Reading {0} took {1}", countStr, sw.Elapsed));
        }

        #endregion
    }
}
