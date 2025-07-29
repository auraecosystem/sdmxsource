// -----------------------------------------------------------------------
// <copyright file="TestStructureWritingManager.cs" company="EUROSTAT">
//   Date Created : 2013-07-19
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
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Factory;
    using Estat.Sri.SdmxStructureMutableParser.Model;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Structureparser.Factory;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Extension;
    using Org.Sdmxsource.Sdmx.Util.Objects.Annotation;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.XmlHelper;

    /// <summary>
    /// Test unit for <see cref="StructureWriterManager"/>
    /// </summary>
    [TestFixture]
    public class TestStructureWritingForSDMXStandard
    {
        /// <summary>
        /// The _writer manager
        /// </summary>
        private IStructureWriterManager _writerManager;

        /// <summary>
        /// The _parsing manager
        /// </summary>
        private IStructureParsingManager _parsingManager;

        /// <summary>
        /// Setups this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            this._parsingManager = new StructureParsingManager();
        }

       

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo,false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne,false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree,false)]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20,false)]
        public void TestDsd20(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate,bool throwsException)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v20/na_main+1.6.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20):new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
            }

            Assert.IsTrue(requestedObjects != null);
            //foreach(var dsd in requestedObjects.DataStructures)
            //{
            //    Assert.IsTrue(dsd.DeepEquals(originalObjects.DataStructures.First(x => x.Id == dsd.Id),false,diff));
            //}
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false)]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false)]
        public void TestDsd20CrossSectional(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool throwsException)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v20/demo_xs_dsd.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
            }

            Assert.IsTrue(requestedObjects != null);
            //foreach(var dsd in requestedObjects.DataStructures)
            //{
            //    Assert.IsTrue(dsd.DeepEquals(originalObjects.DataStructures.First(x => x.Id == dsd.Id),false,diff));
            //}
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false)]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false)]
        public void TestDsd21(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool throwsException)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v21/structure/test-sdmxv2.1-ESTAT+STS+2.0.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
            }

            Assert.IsTrue(requestedObjects != null);
            //foreach(var dsd in requestedObjects.DataStructures)
            //{
            //    Assert.IsTrue(dsd.DeepEquals(originalObjects.DataStructures.First(x => x.Id == dsd.Id),false,diff));
            //}
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false)]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false)]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false)]
        public void TestDsd30Simple(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool throwsException)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v30/ECB_EXR.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
            }

            Assert.IsTrue(requestedObjects != null);
            //foreach(var dsd in requestedObjects.DataStructures)
            //{
            //    Assert.IsTrue(dsd.DeepEquals(originalObjects.DataStructures.First(x => x.Id == dsd.Id),false,diff));
            //}
        }


        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, true, "Artefact incompatible with requested version SMDX 2.0 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, true, "Artefact incompatible with requested version SMDX 2.1 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false, "")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false, "")]
        public void TestDsd30SimpleWithVersion(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v30/ECB_EXR_with_version.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                
                    this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

            Assert.IsTrue(requestedObjects != null);
            if (checkAnnotation)
            {
                Assert.AreEqual(annotation, requestedObjects.MetadataStructures.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Value);
            }

        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, true, "Artefact incompatible with requested version SMDX 2.0 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, true, "Artefact incompatible with requested version SMDX 2.1 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false,"")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false,"")]
        public void TestDsd30WithMultipleMeasuresAndArrayValues(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation,string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v30/datastructure-3.0.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
               this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

            Assert.IsTrue(requestedObjects != null);
            if (checkAnnotation)
            {
                Assert.AreEqual(annotation, requestedObjects.MetadataStructures.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Value);
            }

        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, true, "Artefact incompatible with requested version SMDX 2.0 - please use SDMX 2.1")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false,"")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, true, "Artefact incompatible with requested version SMDX 3.0.0 - please use SDMX 2.1")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, true, "Artefact incompatible with requested version SMDX JSONV20 - please use SDMX 2.1")]
        public void TestMsd21(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v21/Structure/MSDv21-TEST.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
               this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

                Assert.IsTrue(requestedObjects != null);
                if (checkAnnotation)
                {
                    Assert.AreEqual(annotation, requestedObjects.MetadataStructures.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Value);
                }
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, false, "")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false, "")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, true, "Artefact incompatible with requested version SMDX 3.0.0 - please use SDMX 2.0")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, true, "Artefact incompatible with requested version SMDX JSONV20 - please use SDMX 2.0")]
        public void TestMsd20(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v20/ESTAT+ESMS_MSD+2.2.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            if (!checkAnnotation)
            {
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

                Assert.IsTrue(requestedObjects != null);
                if (checkAnnotation)
                {
                    Assert.AreEqual(annotation,requestedObjects.MetadataStructures.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Value);
                }
            }
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, true, "Artefact incompatible with requested version SMDX 2.0 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, true, "Artefact incompatible with requested version SMDX 2.1 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false, "")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false, "")]
        public void TestMsd30(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v30/samples/Confluence/estat+esms_msd+2.2.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

                Assert.IsTrue(requestedObjects != null);
                if (checkAnnotation)
                {
                    var actualValue = requestedObjects.MetadataStructures.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Text.First().Value;
                    Assert.AreEqual(annotation, actualValue);
                }
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, true, "Artefact incompatible with requested version SMDX 2.0 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, true, "Artefact incompatible with requested version SMDX 2.1 - please use SDMX 3.0")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, false, "")]
        [TestCase(StructureOutputFormatEnumType.JsonV20, SdmxSchemaEnumType.JsonV20, false, "")]
        public void TestMetadataflow30(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v30/samples/Confluence/estat+esms_msd+2.2.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV20 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV20) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }

            
                ISdmxObjects requestedObjects;
                using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
                {
                    var structureWorkspace = this._parsingManager.ParseStructures(location);
                    requestedObjects = structureWorkspace.GetStructureObjects(false);
                }

                Assert.IsTrue(requestedObjects != null);
                if (checkAnnotation)
                {
                    var actualValue = requestedObjects.Metadataflows.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Text.First().Value;
                    Assert.AreEqual(annotation, actualValue);
                }
        }

        [TestCase(StructureOutputFormatEnumType.SdmxV2StructureDocument, SdmxSchemaEnumType.VersionTwo, false, "")]
        [TestCase(StructureOutputFormatEnumType.SdmxV21StructureDocument, SdmxSchemaEnumType.VersionTwoPointOne, false, "")]
        [TestCase(StructureOutputFormatEnumType.SdmxV3StructureDocument, SdmxSchemaEnumType.VersionThree, true, "Artefact incompatible with requested version SMDX 3.0.0 - please use SDMX 2.1")]
        [TestCase(StructureOutputFormatEnumType.JsonV10, SdmxSchemaEnumType.Json, false, "")]
        public void TestMetadataflow21(StructureOutputFormatEnumType expectedFormat, SdmxSchemaEnumType validate, bool checkAnnotation, string annotation)
        {
            IStructureWriterFactory factory = expectedFormat == StructureOutputFormatEnumType.JsonV10 ? new SdmxJsonStructureWriterFactory() : new SdmxStructureWriterFactory();
            _writerManager = new StructureWriterManager(factory);
            var extension = expectedFormat == StructureOutputFormatEnumType.JsonV10 ? ".json" : ".xml";
            ISdmxObjects originalObjects;
            var fileInfo = new FileInfo("tests/v21/Structure/MetadataflowWithMSDv21-TEST.xml");
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                originalObjects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            ;
            IStructureFormat sdmxStructureFormat = expectedFormat == StructureOutputFormatEnumType.JsonV10 ? new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                               StructureOutputFormatEnumType.JsonV10) : new SdmxStructureFormat(format);
            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output" + extension, fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(originalObjects, sdmxStructureFormat, stream);
            }


            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
            }

            Assert.IsTrue(requestedObjects != null);
            if (checkAnnotation)
            {
                var actualValue = requestedObjects.Metadataflows.First().GetAnnotationsByType(AnnotationConstant.SdmxStandard).First().Text.First().Value;
                Assert.AreEqual(annotation, actualValue);
            }
        }
    }
}