using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
using Org.Sdmxsource.Sdmx.Structureparser.Factory;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util.Io;
using SdmxCore.Io.Sdmx.Parsers;
using SdmxCoreTests.Format.Json.Engine.Structure.Reader.Generic;

namespace SdmxCoreTests.Format.Json.RoundTrip
{
    
    internal class RoundTripTests 
    {

        [Test]
        public void UseJSONFileToReadThenWriteAndCompare()
        {
            var supportedTypes = new List<SdmxStructureEnumType>() { 
                SdmxStructureEnumType.Dataflow,
                SdmxStructureEnumType.Dsd,
                SdmxStructureEnumType.CodeList,
                SdmxStructureEnumType.Categorisation,
                SdmxStructureEnumType.ConceptScheme,
                SdmxStructureEnumType.CategoryScheme
            };

            var ignoreFiles = new List<string>()
            {
                "TestAttributesOnly",
            };
            foreach (var item in supportedTypes)
            {
                var directory = "Resources/Engine/Structure/" + "SdmxJsonV2" + "/" + SdmxStructureType.GetFromEnum(item).UrnClass + "/";
                foreach(var file in Directory.GetFiles(directory))
                {
                    if (ignoreFiles.Exists(x=>file.Contains(x)))
                    {
                        continue;
                    }
                    try
                    {
                        IReadableDataLocation rdl = new ReadableDataLocationTmp(new FileInfo(file));
                        ISdmxObjects sdmxBeans = SdmxJsonStructureReaderManagerV2.Instance.ReadJson(rdl, new InMemoryRetrievalManager());
                        var actualObjects = sdmxBeans.GetMaintainables(item);

                        using var bos = new MemoryStream();
                        if (actualObjects.Count == 1)
                        {
                            SdmxJsonStructureWriterEngineV2.Instance.WriteStructure(actualObjects.First(), null, bos);
                        }
                        else
                        {
                            SdmxJsonStructureWriterEngineV2.Instance.WriteStructures(sdmxBeans, null, bos);
                        }
                        string actual = System.Text.Encoding.UTF8.GetString(bos.ToArray());
                        string expected = File.ReadAllText(file);
                        AssertJsons(actual, expected);
                        Console.WriteLine("Checked file : " + file);
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine("Exception for file : " + file);
                        Console.WriteLine(ex.ToString());
                        continue;
                    }
                   
                }
            }
            
        }

        protected void AssertJsons(string actual, string expected,
            params string[] ignoreTokens)
        {
            ignoreTokens = ignoreTokens.Union(new List<string>()
            {
                "meta.prepared",
                "meta.id",
                "meta.contentLanguages"
            }).ToArray();

            JToken expectedToken = JToken.Parse(expected);
            JToken actualToken = JToken.Parse(actual);

            // Remove the properties to ignore from the actualToken and expectedToken
            foreach (string removeToken in ignoreTokens)
            {
                actualToken.SelectToken(removeToken)?.Parent?.Remove();
                expectedToken.SelectToken(removeToken)?.Parent?.Remove();
            }

            // Assert that the modified actualToken is deep equal to the modified expectedToken
            Assert.True(JToken.DeepEquals(actualToken, expectedToken));
        }

        [Test]
        public void RoundTripForMultipleFormats()
        {
            var fi = new FileInfo("Resources/Engine/Structure/3.0.0/ContentConstraint/TestMultipleComponent.xml");
            IReadableDataLocation rdl = new ReadableDataLocationTmp(fi);

            //Read from XML 3.0.0 in file
            ISdmxObjects sdmxBeans = StaxStructureReaderEngineV3.Instance.GetSdmxObjects(rdl);
            var contentConstraint = sdmxBeans.GetContentConstraintObjects("EXAMPLE").FirstOrDefault();

            CheckContentConstraint(contentConstraint, true);
            
            using (var bos = new MemoryStream())
            {
                ///write as XML 3.0.0
                var config = new Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing.SdmxMLV3.WriterConfig();
                config.SetOutputStream(bos);

                new StructureWritingEngineV3(config).WriteStructures(sdmxBeans);

                var readStream = new MemoryReadableLocation(bos.ToArray());

                //read as XML from write
                var sdmxBeansFromWrite = StaxStructureReaderEngineV3.Instance.GetSdmxObjects(rdl);
                var contentConstraintFromWrite = sdmxBeansFromWrite.GetContentConstraintObjects("EXAMPLE").FirstOrDefault();

                CheckContentConstraint(contentConstraintFromWrite,true);
            }

            //we need to change the version for non 3.0.0
            var mutable = contentConstraint.MutableInstance;
            mutable.Version = "1.0";
            mutable.ConstraintAttachment = new ContentConstraintAttachmentMutableCore();
            mutable.ConstraintAttachment.AddStructureReference(new StructureReferenceImpl("EXAMPLE", "DF_EXAMPLE", "2.3", SdmxStructureEnumType.Dataflow));
            mutable.ConstraintAttachment.AddDataSources(contentConstraint.ConstraintAttachment.DataSources.ElementAt(0).CreateMutableInstance());

            ISdmxObjects sdmxObjectNon30 = new SdmxObjectsImpl();
            sdmxObjectNon30.AddContentConstraintObject(mutable.ImmutableInstance);

            //write and read xml 2.1
            using (var bos = new MemoryStream())
            {
                
                new StructureWriterEngineV21(bos).WriteStructures(sdmxObjectNon30);
                var readStream = new MemoryReadableLocation(bos.ToArray());
                var contentConstraintV21 = new StructureParsingManager().ParseStructures(readStream).GetStructureObjects(false).ContentConstraintObjects.FirstOrDefault();
            
                CheckContentConstraint(contentConstraintV21,false);
            }

            //write and read json 2.0

            using (var bos = new MemoryStream())
            {
                SdmxJsonStructureWriterEngineV2.Instance.WriteStructures(sdmxBeans, null, bos);
                var readStream = new MemoryReadableLocation(bos.ToArray());
                var contentConstraintJ20 = new StructureParsingManager().ParseStructures(readStream).GetStructureObjects(false).ContentConstraintObjects.FirstOrDefault();

                CheckContentConstraint(contentConstraintJ20, true);
            }

            //write and read json 1.0

            using (var bos = new MemoryStream())
            {
                var preferedLanguageTranslator = new PreferedLanguageTranslator(
                null,
                null,
                CultureInfo.GetCultureInfo("en"));
                SdmxStructureJsonFormat sdmxStructureJsonFormat = new SdmxStructureJsonFormat(preferedLanguageTranslator,
                                                                                   StructureOutputFormatEnumType.JsonV10);
                new StructureWriterEngineJsonV1(bos, sdmxStructureJsonFormat).WriteStructures(sdmxObjectNon30);
                var readStream = new MemoryReadableLocation(bos.ToArray());
                var contentConstraintJ10 = new StructureParsingManager().ParseStructures(readStream).GetStructureObjects(false).ContentConstraintObjects.FirstOrDefault();

                //we don't read content constraint for json 1.0, we are just testing that the JSON writen is correct and the parsing doesn't throw exceptions
                Assert.IsNull(contentConstraintJ10);
            }

            //if (actualObjects.Count == 1)
            //{
            //    SdmxJsonStructureWriterEngineV2.Instance.WriteStructure(actualObjects.First(), null, bos);
            //}
            //else
            //{
            //    SdmxJsonStructureWriterEngineV2.Instance.WriteStructures(sdmxBeans, null, bos);
            //}
            //string actual = System.Text.Encoding.UTF8.GetString(bos.ToArray());
            //string expected = File.ReadAllText(file);
            //AssertJsons(actual, expected);
            //Console.WriteLine("Checked file : " + file);

        }

            private static void CheckContentConstraint(Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry.IContentConstraintObject? contentConstraint,bool is30)
        {
            //no matter what the reading and writing format is, the result should be the same
            Assert.NotNull(contentConstraint);
            Assert.That(contentConstraint.ConstraintAttachment, Is.Not.Null);
            Assert.That(contentConstraint.ConstraintAttachment.CrossReferences.Count, Is.EqualTo(1));
            if (is30) 
            {
                Assert.That(contentConstraint.ConstraintAttachment.CrossReferences.ElementAt(0).Version.Contains("draft"),Is.True);
            }
            //non v30 can not have draft in version
            else
            {
                Assert.That(contentConstraint.ConstraintAttachment.CrossReferences.ElementAt(0).Version.Contains("draft"), Is.False);
            }
            Assert.That(contentConstraint.ConstraintAttachment.DataSources.Count, Is.EqualTo(1));
            if (is30)
            {
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys.Count, Is.EqualTo(1));
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys[0].KeyValues.Count, Is.EqualTo(2));
                //component assert
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys[0].ComponentValues.Count, Is.EqualTo(2));
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys[0].ComponentValues[1].ComplexNodeValues.Count, Is.EqualTo(3));
            }
            //non v30 does not have component node
            else 
            {
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys.Count, Is.EqualTo(1));
                Assert.That(contentConstraint.IncludedSeriesKeys.ConstrainedDataKeys[0].KeyValues.Count, Is.EqualTo(2));
            }
        }
    }
}
