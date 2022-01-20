using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace SdmxObjectsTests
{
    [TestFixture]
    public class VersionTests
    {
        [TestCase("1.0.0-beta+exp.sha.5114f85")]
        public void CheckSettingSemanticVersioning(string version)
        {
            IMaintainableObject[] maintainables = GetSdmxObjects().ToArray();

            foreach(var maintainable in maintainables)
            {
                if (maintainable.StructureType != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AgencyScheme)
                 && maintainable.StructureType != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataConsumerScheme)
                 && maintainable.StructureType != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProviderScheme)
                 && maintainable.StructureType != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd))
                {
                    
                        var mutable = maintainable.MutableInstance;
                        mutable.Version = version;
                        if (!maintainable.IsFinal.IsTrue)
                        { 
                            Assert.That(mutable.ImmutableInstance.Version, Is.EqualTo(version)); 
                        }
                    
                }
            }
        }

        [TestCase("1.0.0-beta+exp.sha.5114f85")]
        [TestCase("2.4.0")]
        [TestCase("2.0.4-draft")]
        public void CheckSettingIsFinal(string version)
        {
            IMaintainableObject[] maintainables = GetSdmxObjects().Where(x=>x.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList)).ToArray();

            foreach (var maintainable in maintainables)
            {
               var mutable = maintainable.MutableInstance;
               mutable.Version = version;
               if (version.Contains("-")) {
                    try
                    {
                        var isFinal = mutable.ImmutableInstance.IsFinal.IsTrue;
                    } 
                    catch(Exception e)
                    {
                        Assert.That(e, Is.TypeOf(typeof(SdmxSemmanticException)));
                    }
               }
                //else
                //{
                //    Assert.That(mutable.ImmutableInstance.IsFinal.IsTrue, Is.EqualTo(!version.Contains("-")));
                //}
                               
            }
        }

        [TestCase("1.0.0-beta+exp.sha.5114f85")]
        [TestCase("2.4.0")]
        public void CreateObjectWithSemanticVersioning(string version)
        {
            var mutableDsd = BuildTestDataStructureMutableBean(version,version.Contains("-"));
            var dsd = new DataStructureObjectCore(mutableDsd);

            Assert.That(dsd.Version, Is.EqualTo(version));
        }

        [TestCase("1.0.0-beta+exp.sha.5114f85")]
        [TestCase("2+.4.0")]
        public void CreateStructureRefereceWithSemanticVersion(string version)
        {
           var structureReference = new StructureReferenceImpl("test", "id", version, SdmxStructureEnumType.ActualConstraint);
            Assert.That(structureReference.Version, Is.EqualTo(version));
        }

        private IDataStructureMutableObject BuildTestDataStructureMutableBean(string version,bool isNotFinal)
        {
            IDataStructureMutableObject dsd = new DataStructureMutableCore();
            // Mandatory information
            // agency
            dsd.AgencyId = "EXAMPLE";
            // id
            dsd.Id = "TEST_ID";
            // version
            dsd.Version = version;
            dsd.FinalStructure = TertiaryBool.ParseBoolean(!isNotFinal);
            // a name
            dsd.AddName("en", "Mandatory name");
            // a dimension
            dsd.AddDimension(
                new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "FREQ"),
                new StructureReferenceImpl("EXAMPLE", "CL_FREQ", "1.0.0", SdmxStructureEnumType.CodeList)
                );

            return dsd;
        }


        private static IList<IMaintainableObject> GetSdmxObjects()
        {
            IStructureParsingManager parsingManager = new StructureParsingManager();
            DirectoryInfo testDir = new DirectoryInfo("tests/v21/Structure");
            if (!testDir.Exists)
            {
                Trace.WriteLine(string.Format("Test directory '{0}' not found ", testDir.FullName));
            }

            var files = testDir.GetFiles("*.xml");
            List<IMaintainableObject> maintainableObjects = new List<IMaintainableObject>();
            foreach (var file in files)
            {
                ISdmxObjects sdmxObjects;
                try
                {
                    sdmxObjects = file.GetSdmxObjects(parsingManager);
                }
                catch (Exception e)
                {
                    Trace.WriteLine(e.ToString());
                    continue;
                }

                maintainableObjects.AddRange(sdmxObjects.GetAllMaintainables());
            }

            return maintainableObjects;
        }
    }
}
