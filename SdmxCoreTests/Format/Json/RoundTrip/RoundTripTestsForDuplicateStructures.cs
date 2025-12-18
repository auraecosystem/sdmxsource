using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
using Io.Sdmx.Utils.Sdmx.Xs;
using Microsoft.VisualStudio.TestPlatform.PlatformAbstractions.Interfaces;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Output;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
using Org.Sdmxsource.Sdmx.Structureparser.Factory;
using Org.Sdmxsource.Sdmx.Structureparser.Manager;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;
using Org.Sdmxsource.Util.Io;

namespace SdmxCoreTests.Format.Json.RoundTrip
{
    [TestFixture]
    public class RoundTripTestsForDuplicateStructures
    {
        private IStructureWriterManager _writerManager = new StructureWriterManager(new SdmxJsonStructureWriterFactory(), new SdmxStructureWriterFactory());
        private IStructureParsingManager _parsingManager = new StructureParsingManager();

        [TestCase("Resources/Engine/Structure/3.0.0/SSTSCONS_PROD_M_TUTORIAL-3.0.0 11.xml",
                  "Resources/Engine/Structure/3.0.0/SSTSCONS_PROD_M_TUTORIAL-3.0.0-draft 4.xml")]
        public void RoundTripForMultipleFormats(params string[] files)
        {
            ISdmxObjects inputBeans = new SdmxObjectsImpl();
            foreach (var file in files)
            {
                var fi = new FileInfo(file);
                IReadableDataLocation rdl = new ReadableDataLocationTmp(fi);

                //Read from XML 3.0.0 in file
                inputBeans.Merge(new StructureParsingManager().ParseStructures(rdl).GetStructureObjects(false));
            }

            ///XML 3.0
            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(StructureOutputFormatEnumType.SdmxV3StructureDocument);


            IStructureFormat sdmxStructureFormat = GetSdmxStructureFormat(StructureOutputFormatEnumType.SdmxV3StructureDocument);
            var outputFileName = "temp-output";
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(inputBeans, sdmxStructureFormat, stream);
            }

            ISdmxObjects requestedObjects;
            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
                CheckForVersion30(requestedObjects, true);
            }



            //XML 2.1
            sdmxStructureFormat = GetSdmxStructureFormat(StructureOutputFormatEnumType.SdmxV21StructureDocument);
            outputFileName = "temp-output";
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(inputBeans, sdmxStructureFormat, stream);
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
                CheckForVersion30(requestedObjects, false);
            }

            ///XML 2.0
            sdmxStructureFormat = GetSdmxStructureFormat(StructureOutputFormatEnumType.SdmxV2StructureDocument);
            outputFileName = "temp-output";
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(inputBeans, sdmxStructureFormat, stream);
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
                CheckForVersion30(requestedObjects, false);
            }

            //write and read json 2.0

            sdmxStructureFormat = GetSdmxStructureFormat(StructureOutputFormatEnumType.JsonV20);
            outputFileName = "temp-output";
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(inputBeans, sdmxStructureFormat, stream);
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
                CheckForVersion30(requestedObjects, true);
            }

            //write and read json 1.0

            sdmxStructureFormat = GetSdmxStructureFormat(StructureOutputFormatEnumType.JsonV10);
            outputFileName = "temp-output";
            using (var stream = File.Create(outputFileName))
            {
                this._writerManager.WriteStructures(inputBeans, sdmxStructureFormat, stream);
            }

            using (IReadableDataLocation location = new FileReadableDataLocation(outputFileName))
            {
                var structureWorkspace = this._parsingManager.ParseStructures(location);
                requestedObjects = structureWorkspace.GetStructureObjects(false);
                CheckForVersion30(requestedObjects, false);
            }
        }

        private void CheckForVersion30(ISdmxObjects sdmxBeansFromWrite, bool shouldHave30versionArtefacts)
        {
            var artefacts30 = sdmxBeansFromWrite.GetAllMaintainables().Where(x => !x.IsFinal.IsTrue);
            Assert.That(artefacts30.Any(), Is.EqualTo(shouldHave30versionArtefacts));
        }


        private static IStructureFormat GetSdmxStructureFormat(StructureOutputFormatEnumType expectedFormat)
        {
            StructureOutputFormat format = StructureOutputFormat.GetFromEnum(expectedFormat);
            if (format.OutputVersion.IsXmlFormat())
            {
                return new SdmxStructureWithExtraInfoFormat(format, true, "nunit", "1.0.0");
            }

            var preferredLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            return
                new SdmxStructureJsonFormat(preferredLanguageTranslator, expectedFormat);
        }
    }
}
