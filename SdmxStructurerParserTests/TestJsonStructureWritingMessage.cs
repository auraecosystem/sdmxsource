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
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Factory;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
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
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.XmlHelper;

    /// <summary>
    /// Test unit for todo
    /// </summary>
    [TestFixture]
    public class TestJsonStructureWritingMessage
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
            this._writerManager = new StructureWriterManager();
            this._parsingManager = new StructureParsingManager();
        }

        [TestCase("tests/v20/dataflows.xml")]
        //[TestCase("tests/v21/dataflow.xml")]
        //[TestCase("tests/v21/structures.xml")]
        //[TestCase("tests/v21/ECB/AGENCIES.xml")]
        public void TestWriteDataflows_JsonFormat(string dataflow)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects objects = new SdmxObjectsImpl();

            //StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.Json);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("it"),
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                CultureInfo.GetCultureInfo("en"));

            SdmxStructureJsonFormat sdmxStructureFormat = new SdmxStructureJsonFormat(SdmxStructureEnumType.Dataflow, System.Text.Encoding.UTF8, preferedLanguageTranslator);

            using (IReadableDataLocation location = new FileReadableDataLocation(dataflow))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            var outputFileName = string.Format(CultureInfo.InvariantCulture, "{0}-output.json", dataflow);
            if (File.Exists(outputFileName))
                File.Delete(outputFileName);

            using (FileStream stream = File.Create(outputFileName))
            {
                IStructureWriterManager structureWritingManager = new StructureWriterManager(new SdmxJsonStructureWriterFactory());
                structureWritingManager.WriteStructures(objects, sdmxStructureFormat, stream);
            }
        }

        [TestCase("tests/v20/CATEGORY_SCHEME_ESTAT_DATAFLOWS_SCHEME_annotations.xml")]
        public void TestWriteCategoryScheme_DataflowsScheme_JsonFormat(string filePath)
        {
            IStructureParsingManager parsingManager = new StructureParsingManager();
            ISdmxObjects objects = new SdmxObjectsImpl();

            //StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.Json);
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("it"),
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                new List<CultureInfo>()
                {
                    CultureInfo.GetCultureInfo("fr"),
                    CultureInfo.GetCultureInfo("en")
                },
                CultureInfo.GetCultureInfo("en"));

            SdmxStructureJsonFormat sdmxStructureFormat = new SdmxStructureJsonFormat(SdmxStructureEnumType.CategoryScheme, System.Text.Encoding.UTF8, preferedLanguageTranslator);

            using (IReadableDataLocation location = new FileReadableDataLocation(filePath))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output.json", filePath);
            if (File.Exists(outputFileName))
                File.Delete(outputFileName);

            using (FileStream stream = File.Create(outputFileName))
            {
                IStructureWriterManager structureWritingManager = new StructureWriterManager(new SdmxJsonStructureWriterFactory());
                structureWritingManager.WriteStructures(objects, sdmxStructureFormat, stream);
            }
        }

        //[TestCase("tests/v21/dataflow.xml-output.json")]
        //[TestCase("tests/v21/step4.json")]
        [TestCase("tests/v21/CategoryScheme.json")]
        public void TestRead_JsonFormat(string filePath)
        {
            SdmxStructureJsonFormat sdmxStructureJsonFormat = new SdmxStructureJsonFormat(SdmxStructureEnumType.CategoryScheme, System.Text.Encoding.UTF8, new PreferedLanguageTranslator(null, null, CultureInfo.GetCultureInfo("en")));
            IStructureParsingManager parsingManager = new StructureParsingJsonManager(sdmxStructureJsonFormat);
            ISdmxObjects objects = new SdmxObjectsImpl();

            using (IReadableDataLocation location = new FileReadableDataLocation(filePath))
            {
                objects.Merge(parsingManager.ParseStructures(location).GetStructureObjects(false));
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV21StructureDocument);
            var sdmxStructureFormat = new SdmxStructureFormat(format);

            var outputFileName = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-output.xml", filePath);
            if (File.Exists(outputFileName))
                File.Delete(outputFileName);

            using (FileStream stream = File.Create(outputFileName))
            {
                IStructureWriterManager structureWritingManager = new StructureWriterManager(new SdmxStructureWriterFactory());
                structureWritingManager.WriteStructures(objects, sdmxStructureFormat, stream);
            }
        }
    }
}