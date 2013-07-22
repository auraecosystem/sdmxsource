// -----------------------------------------------------------------------
// <copyright file="TestStructureWritingManager.cs" company="Eurostat">
//   Date Created : 2013-07-19
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxApiTests
{
    using System.IO;
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Factory;
    using Estat.Sri.SdmxStructureMutableParser.Manager;

    using NUnit.Framework;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Output;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// Test unit for <see cref="StructureWritingManager"/>
    /// </summary>
    [TestFixture]
    public class TestStructureWritingManager
    {

        private IStructureWriterManager _writerManager;
        private IStructureParsingManager _parsingManager;

        [SetUp]
        public void Setup()
        {
            this._writerManager = new StructureWritingManager();
            this._parsingManager = new StructureParsingManager();
        }

        /// <summary>
        /// Test unit for <see cref="StructureWritingManager.WriteStructures"/> 
        /// </summary>
        [TestCase("tests/v20/CATEGORY_SCHEME_ESTAT_DATAFLOWS_SCHEME_annotations.xml")]
        public void TestWriteStructures(string file)
        {
            ISdmxObjects objects;
            FileInfo fileInfo = new FileInfo(file);
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                objects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument);
            var sdmxStructureFormat = new SdmxStructureFormat(format);
            var outputFileName = string.Format("{0}-output.xml", fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(objects, sdmxStructureFormat, stream);    
            }
        }

        /// <summary>
        /// Test unit for <see cref="StructureWritingManager.WriteStructures"/> 
        /// </summary>
        [TestCase("tests/v20/CATEGORY_SCHEME_ESTAT_DATAFLOWS_SCHEME_annotations.xml")]
        public void TestWriteStructuresV2(string file)
        {
            ISdmxObjects objects;
            FileInfo fileInfo = new FileInfo(file);
            using (IReadableDataLocation location = new FileReadableDataLocation(fileInfo))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                objects = structureWorkspace.GetStructureObjects(false);
            }

            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV2RegistryQueryResponseDocument);
            var sdmxStructureFormat = new SdmxStructureFormat(format);
            var outputFileName = string.Format("{0}-output.xml", fileInfo.Name);
            using (var stream = File.Create(outputFileName))
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(stream, settings))
                {
                    IStructureWriterManager structureWritingManager = new StructureWritingManager(new SdmxStructureWriterV2Factory(writer));
                    structureWritingManager.WriteStructures(objects, sdmxStructureFormat, null);
                    writer.Flush();
                }
            }
        }
    }
}