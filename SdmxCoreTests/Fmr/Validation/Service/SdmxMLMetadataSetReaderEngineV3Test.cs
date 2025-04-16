// -----------------------------------------------------------------------
// <copyright file="SdmxMLMetadataSetReaderEngineV3Test.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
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

using Io.Fmr.Validation.Service;
using Io.Fmr.Validation.Util;
using Io.Sdmx.Api.Sdmx.Model.Objects;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Util.Io;

namespace SdmxCoreTests.Fmr.Validation.Service
{
    [TestFixture]
    public class SdmxMLMetadataSetReaderEngineV3Test
    {
        private SdmxMLMetadataSetReaderEngineV3 _engine;


        [SetUp]
        public void SetUp()
        {

        }

        [OneTimeTearDown]
        public void TearDownClass()
        {
            string[] reports = { "./xmlParsingError-testGenericVersion.xml.json" };
            foreach (var report in reports)
            {
                try
                {
                    if (File.Exists(report))
                    {
                        File.Delete(report);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to delete file {report}: {ex.Message}");
                }
            }
        }

        [Test]
        public void TestParse_ReadableDataLocation()
        {          
            FileInfo file = new FileInfo("./Resources/Engine/Metadata/TestGenericContent.xml");
            IReadableDataLocation rdl = new ReadableDataLocationTmp(file);

            GenericMetadataException errHandler = new GenericMetadataException();
            SdmxMLMetadataSetReaderEngineV3 instance = new SdmxMLMetadataSetReaderEngineV3();
            IReferenceMetadataContainer res = instance.Parse(rdl, errHandler);
            Assert.Multiple(() =>
            {
                Assert.That(errHandler.HasErrors, Is.False);
                Assert.That(res, Is.Not.Null);
            });
            
            IReportedMetadataSetObject? referenceMetadata = res.ReferenceMetadata.FirstOrDefault();
            Assert.That(referenceMetadata, Is.Not.Null);
            IReportedMetadataSetObject mds = referenceMetadata;          
            Assert.Multiple(() =>
            {
                Assert.That(mds.Name, Is.EqualTo("DMBB_SIMS_A_DE_2023_0000"));
                Assert.That(mds.Targets, Is.Not.Null);
                Assert.That(mds.Targets.First().TargetUrn.AbsoluteUri, Is.EqualTo("urn:sdmx:org.sdmx.infomodel.datastructure.TimeDimension=ESTAT:SIMS_MSD(1.0).TIME_PERIOD"));
                Assert.That(mds.Attributes, Is.Not.Null);
                Assert.That(mds.Attributes.First().Id, Is.EqualTo("CONTACT"));
                Assert.That(mds.Targets.First().TargetUrn.AbsoluteUri, Is.EqualTo("urn:sdmx:org.sdmx.infomodel.datastructure.TimeDimension=ESTAT:SIMS_MSD(1.0).TIME_PERIOD"));
                Assert.That(mds.Attributes, Is.Not.Null);
                Assert.That(mds.Attributes.First().Id, Is.EqualTo("CONTACT"));
            });
       
            var firstRef = mds.CrossReferences.FirstOrDefault();
            Assert.That(firstRef, Is.Not.Null);     
            Assert.That(firstRef.TargetUrn.ToString(), Is.EqualTo("urn:sdmx:org.sdmx.infomodel.metadatastructure.Metadataflow=ESTAT:DMBB_SIMS_A(1.0)"));                 
        }

        //[Test]
        //public void ΤestParse_ReadableDataLocation_wrongVersion()
        //{
        //    string filename = "./Resources/Engine/Metadata/TestGenericVersion.xml";
        //    FileInfo testmds = new FileInfo(filename);
        //    IReadableDataLocation rdl = new ReadableDataLocationTmp(testmds);

        //    GenericMetadataException errHandler = new GenericMetadataException();
        //    errHandler.SetFilename(testmds.Name);
        //    SdmxMLMetadataSetReaderEngineV3 instance = new SdmxMLMetadataSetReaderEngineV3();
        //    instance.Parse(rdl, errHandler);

        //    //NOTE SDMXSOURCE_SDMXCORE CHANGE: why should this throw an invalid version error?
        //    Assert.That(errHandler.HasErrors, Is.True); 
        //    Assert.Equals("Version invalid : 1.0.0-draft", errHandler.Errors.First());
        //}
    }
}

