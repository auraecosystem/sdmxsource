using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideTests.Chapter1;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.Structureparser.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing.Json.V2;
using Org.Sdmxsource.Translator;
using System.Globalization;

namespace GuideTests.Workshop2024
{
    internal class WriteStructureJSON20
    {
        private StructuresCreator _creator;

        public WriteStructureJSON20()
        {
            _creator = new StructuresCreator();
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);
        }

        /// <summary>
        /// Test unit for <see cref="ReadingStructures.ReadStructures"/> 
        /// </summary>
        [Test]
        public void TestWritingStructures()
        {
            var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
            SdmxStructureJsonFormat sdmxStructureJsonFormat = new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                                    StructureOutputFormatEnumType.Json);
            // create the output file
            using (var outputStream = new FileStream("structures.json", FileMode.Create))
            {
                ISdmxObjects sdmxObjects = new SdmxObjectsImpl();
                IDataStructureObject dsd = _creator.BuildDataStructure();
                sdmxObjects.AddDataStructure(dsd);
                sdmxObjects.AddDataflow(_creator.BuildDataflow("DF_WDI", "World Development Indicators", dsd));

                var writer = new JsonV2StructureWriterEngineSdmxCoreAdapter(outputStream, sdmxStructureJsonFormat);
                writer.WriteStructures(sdmxObjects);
            }
        }



    }
}
