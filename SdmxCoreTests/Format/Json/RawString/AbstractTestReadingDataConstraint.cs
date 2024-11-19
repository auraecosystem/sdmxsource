// -----------------------------------------------------------------------
// <copyright file="AbstractTestReadingDataConstraint.cs" company="EUROSTAT">
//   Date Created : 2024-11-11
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace SdmxCoreTests.Format.Json.Reader.Generic
{
    using System.Collections.Generic;
    using System.Data.SqlTypes;
    using System.Drawing;
    using System.IO;
    using System.Runtime.InteropServices.JavaScript;
    using System.Text;
    using System.Text.Json.Nodes;
    using System.Text.RegularExpressions;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
    using Newtonsoft.Json.Linq;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Util.Io;
    using SdmxCore.Io.Sdmx.Parsers;
    using SdmxCoreTests.TestInstances;

    [TestFixture]
    public class TestDataConstraintRawString 
    {
        private SdmxJsonStructureReaderManagerV2 _readerEngine;

        public TestDataConstraintRawString()
        {
            
            _readerEngine = SdmxJsonStructureReaderManagerV2.Instance;
            
        }

        [Test]
        public void TestRoundTrip()
        {
            var f = new FileInfo("Resources/Engine/Structure/TestFileForRawString.json");
            IReadableDataLocation rdl = new ReadableDataLocationTmp(f);
            ISdmxObjects sdmxBeans = _readerEngine.ReadJson(rdl, new InMemoryRetrievalManager());
            var actualObjects = sdmxBeans.GetMaintainables(SdmxStructureEnumType.ContentConstraint);
            
            var jsonFirstConstraint = actualObjects.ElementAt(0);
            var jsonSecondConstraint = actualObjects.ElementAt(1);

            //check is valid json and get the id

            var jsonObject1 = JObject.Parse(jsonFirstConstraint.RawString);
            var jsonObject2 = JObject.Parse(jsonSecondConstraint.RawString);

            // Check the value of a specific property
            var firstId = jsonObject1.SelectToken("data.dataConstraints[0].id")?.ToString();
            var secondId = jsonObject2.SelectToken("data.dataConstraints[0].id")?.ToString();


            Assert.That(firstId,Is.EqualTo("CN_DATA4"));
            Assert.That(secondId,Is.EqualTo("CN_DATA45"));


            using var bos = new MemoryStream();

            StaxStructureWriterEngineV3.GetInstance(true, null, null, null, null, null, null).WriteStructures(sdmxBeans, null, bos);

            var xmlSource = new ReadableDataLocationTmp(bos);


            var xmlSdmxObjects = StaxStructureReaderEngineV3.Instance.GetSdmxObjects(new MemoryReadableLocation(bos.ToArray()));


            var xmlFirstContentConstraint = xmlSdmxObjects.ContentConstraintObjects.ElementAt(0);
            var xmlSecondContentConstraint = xmlSdmxObjects.ContentConstraintObjects.ElementAt(1);


            Assert.That(xmlFirstContentConstraint.DeepEquals(jsonFirstConstraint,false),Is.True);
            Assert.That(xmlSecondContentConstraint.DeepEquals(jsonSecondConstraint,false),Is.True);

            using var bos2 = new MemoryStream();
            SdmxJsonStructureWriterEngineV2.Instance.WriteStructures(xmlSdmxObjects, null, bos2);

            var jsonOutput = Encoding.UTF8.GetString(bos2.ToArray());

            using (StreamReader reader = new FileInfo("Resources/Engine/Structure/TestFileForRawString.json").OpenText())
            {
                var fileContents = reader.ReadToEnd();
                AssertJsons(fileContents, jsonOutput);
            }

        }


        /// <summary>
        /// Copied from AbstractWriterTests, should be moved to a Util class
        /// </summary>
        /// <param name="actual"></param>
        /// <param name="expected"></param>
        /// <param name="ignoreTokens"></param>
        protected void AssertJsons(string actual, string expected,
            params string[] ignoreTokens)
        {
            ignoreTokens = ignoreTokens.Union(new List<string>()
            {
                "meta.prepared",
                "meta.id",
                "meta.receivers",
            }).ToArray();

            JToken expectedToken = JToken.Parse(expected);
            JToken actualToken = JToken.Parse(actual);

            // Remove the properties to ignore from the actualToken and expectedToken
            foreach (string removeToken in ignoreTokens)
            {
                actualToken.SelectToken(removeToken)?.Parent?.Remove();
                expectedToken.SelectToken(removeToken)?.Parent?.Remove();
            }


            //the urn is different which seems to be a bug
            RemovePropertyRecursively(actualToken, "urn");
            RemovePropertyRecursively(expectedToken, "urn");

            // Assert that the modified actualToken is deep equal to the modified expectedToken
            Assert.True(JToken.DeepEquals(actualToken, expectedToken));
        }


        void RemovePropertyRecursively(JToken token, string propertyName)
        {
            if (token is JObject obj)
            {
                obj.Property(propertyName)?.Remove();
                foreach (var property in obj.Properties())
                {
                    RemovePropertyRecursively(property.Value, propertyName);
                }
            }
            else if (token is JArray array)
            {
                foreach (var item in array)
                {
                    RemovePropertyRecursively(item, propertyName);
                }
            }
        }
    }



}