using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Common;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Common;
using Org.Sdmxsource.Sdmx.SdmxObjects.TestUtils;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Extension;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;

namespace SdmxObjectsTests
{
    //you can find more details about the documentation at https://github.com/sdmx-twg/sdmx-rest/blob/v2.1.0/doc/querying_versions.md
    [TestFixture]
    public class VersionTests
    {

        [TestCase("1.0.0-alpha.1")]
        [TestCase("1~.2.0")]
        [TestCase("1.2.1*")]
        [TestCase("1.2~")]
        [TestCase("1.2.1~")]
        public void TestVersion(string input)
        {
            string regexPattern = @"^(\+|~(\.0){0,2}|\*(\.0){0,2}|(0|[1-9]\d*)(\.(0|[1-9]\d*))?|(0|[1-9]\d*)(\.(0|[1-9]\d*)){2}(-(([A-Za-z-][A-Za-z0-9-]*)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*)|(0|[1-9][0-9]*))(\.(([A-Za-z-][A-Za-z0-9-]*)|([A-Za-z0-9-]+[A-Za-z-][A-Za-z0-9-]*)|(0|[1-9][0-9]*)))*)?|\+\.0\.0|[1-9]\d*(\.\+\.0|\+(\.(0|[1-9]\d*)){2}|\.(0|[1-9]\d*)(\.\+|\+\.(0|[1-9]\d*)|\.(0|[1-9]\d*)\+))|(0|[1-9]\d*)((\*|~)(\.(0|[1-9]\d*)){1,2}|\.(\*|~)(\.0)?|\.(0|[1-9]\d*)((\*|~)(\.(0|[1-9]\d*))?|\.(0|[1-9]\d*)?(\*|~))))$";

            bool isMatch = Regex.IsMatch(input, regexPattern);

            Assert.IsTrue(isMatch);
        }
        [TestCase("1.0.0-beta")]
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

        [Test]
        [TestCaseSource(nameof(VersionAndFinalFlagArguments))]
        public void CreateObjectWithFinalFlag(
            string version, TertiaryBoolEnumType? configuredFinalFlag, TertiaryBoolEnumType expectedFinalFlag, string expectedVersion = null)
        {
            IDataStructureMutableObject dsd = SampleObjectsBuilder.BuildDataStructureMutableObject();
            dsd.Version = version;
            dsd.FinalStructure = configuredFinalFlag == null ? null : TertiaryBool.GetFromEnum(configuredFinalFlag.Value);

            IDataStructureObject immutable = dsd.ImmutableInstance;
            Assert.AreEqual(expectedVersion ?? version, immutable.Version);
            Assert.AreEqual(expectedFinalFlag, immutable.IsFinal.EnumType);
        }
        [TestCase("2.4.0-draft", TertiaryBoolEnumType.False)]
        [TestCase("2.4.0-draft", TertiaryBoolEnumType.Unset)]
        [TestCase("2.4.0", TertiaryBoolEnumType.False)]
        [TestCase("2.4.0", TertiaryBoolEnumType.Unset)]
        public void CreateNonFinalObjectAnd3PartVersion(string version, TertiaryBoolEnumType configuredFinalFlag)
        {
            IDataStructureMutableObject dsd = SampleObjectsBuilder.BuildDataStructureMutableObject();
            dsd.Version = version;
            dsd.FinalStructure = TertiaryBool.GetFromEnum(configuredFinalFlag);
            IDataStructureObject immutable = dsd.ImmutableInstance;
            Assert.False(immutable.IsFinal.IsTrue);
            Assert.False(VersionableUtil.IsFinal(immutable.Version));
        }


        [TestCase("2.4.0-draft", true)]
        [TestCase("2.4.0", true)]
        [TestCase("2.4", false)]
        [TestCase("2.4+.0", false)] // no wildcards in artefact version
        [TestCase("1.202009", false)]
        [TestCase("10.202009", false)]
        [TestCase("10.202009.22222", true)]
        public void ShouldCheckArtefactSemanticVersion(string version, bool expected)
        {
            Assert.That(VersionableUtil.IsSemanticArtefactVersion(version), Is.EqualTo(expected));
        }
        [Test]
        [TestCase("2.4.0-draft", TertiaryBoolEnumType.True)]
        [TestCase("1.0.0-alpha.1", TertiaryBoolEnumType.True)]
        public void CreateObjectWithInvalidSetFinalFlag(string version, TertiaryBoolEnumType configuredFinalFlag)
        {
            IDataStructureMutableObject dsd = SampleObjectsBuilder.BuildDataStructureMutableObject();
            dsd.Version = version;
            dsd.FinalStructure = TertiaryBool.GetFromEnum(configuredFinalFlag);

            Assert.Throws<SdmxSemmanticException>(() => { var immutable = dsd.ImmutableInstance; });
        }

        [TestCase("1.0.0-alpha.1")]
        [TestCase("2.4.0")]
        public void CreateObjectWithSemanticVersioning(string version)
        {
            var mutableDsd = Utils.BuildTestDataStructureMutableBean(version,version.Contains("-"));
            var dsd = new DataStructureObjectCore(mutableDsd);

            Assert.That(dsd.Version, Is.EqualTo(version));
        }

        [TestCase("1.0.0-alpha.1")]
        [TestCase("2+.4.0")]
        public void CreateStructureRefereceWithSemanticVersion(string version)
        {
            var structureReference = new StructureReferenceImpl("test", "id", version, SdmxStructureEnumType.ActualConstraint);
            Assert.That(structureReference.Version, Is.EqualTo(version));
        }

        [TestCase("2+.4.0")]
        [TestCase("2.4+.0")]
        [TestCase("2.4.0+")]
        [TestCase("2~.4.0")]
        [TestCase("2*.4.0")]
        public void TestWildcardVersions(string version)
        {
            var structureReference = new StructureReferenceImpl("test", "id", version, SdmxStructureEnumType.ActualConstraint);
            IDataStructureMutableObject dsd = SampleObjectsBuilder.BuildDataStructureMutableObject();

            Assert.That(structureReference.Version, Is.EqualTo(version)); // is valid for structure references
            Assert.Throws<ArgumentException>(() => { dsd.Version = version; }); // is invalid for actual structures
        }

        //old implementation
        [TestCase("1.0.0","1.0.0",true)]
        [TestCase("1.0.0", "1.1.0", false)]
        //>=2.4.0 and <3.0.0 or >=2.4.0-draft and <3.0.0-draft
        [TestCase("2.4+.0", "2.6.0-draft",false)]
        [TestCase("2.4+.0", "3.1.0-draft", false)]
        //>=2.4.0 and <3.0.0
        [TestCase("2.4+.0","2.7.3",true)]
        [TestCase("2.4+.0", "3.7.3", false)]
        //>=2.4.0 and <2.5.0
        [TestCase("2.4.0+","2.4.1",true)]
        [TestCase("2.4.0+", "2.5.1", false)]
        //>=2.4.0
        [TestCase("2+.4.0","3.1.1",true)]
        [TestCase("2+.4.0", "1.1.1", false)]
        
        //test more complex semantic version
        [TestCase("1.0.0+","1.0.0-alpha.1",false)]
        public void TestMatchVersions(string wildcardVersion,string matchingVersion,bool isMatch)
        {
            Assert.AreEqual(VersionableUtil.IsMatch(wildcardVersion, matchingVersion), isMatch);
        }

        //old implementation
        [TestCase("1.0.0", "1.0.0", true)]
        [TestCase("1.0.0", "1.1.0", false)]
        //>=2.4.0 and <3.0.0 or >=2.4.0-draft and <3.0.0-draft
        [TestCase("2.4+.0", "2.6.0-draft", false)]
        [TestCase("2.4+.0", "3.1.0-draft", false)]
        //>=2.4.0 and <3.0.0
        [TestCase("2.4+.0", "2.7.3", true)]
        [TestCase("2.4+.0", "3.7.3", false)]
        //>=2.4.0 and <2.5.0
        [TestCase("2.4.0+", "2.4.1", true)]
        [TestCase("2.4.0+", "2.5.1", false)]

        //>=2.4.0 latest stable (semantic) version
        [TestCase("2+.4.0", "3.1.1", true)]
        [TestCase("2+.4.0", "1.1.1", false)]
        [TestCase("2+.4.0", "3.1.1-ext", false)]

        //>=2.4.0 latest possibly unstable version
        [TestCase("2~.4.0", "3.1.1", true)]
        [TestCase("2~.4.0", "3.1.1-ext", true)]
        [TestCase("2~.4.0", "1.1.1", false)]

        //>=2.4.0 all versions
        [TestCase("2*.4.0", "3.1.1", true)]
        [TestCase("2*.4.0", "3.1.1-ext", true)]
        [TestCase("2*.4.0", "1.1.1", false)]

        //test all versions
        [TestCase("~", "3.1", true)]
        [TestCase("*", "1.1.1-ext", true)]
        [TestCase("+", "1", true)]

        //test more complex semantic version
        [TestCase("1.0.0+", "1.0.0-alpha.1", false)]
        public void TestStructureReferenceUsesMatchVersions(string wildcardVersion, string matchingVersion, bool isMatch)
        {
            IDataStructureMutableObject dsd = SampleObjectsBuilder.BuildDataStructureMutableObject();
            dsd.Version = matchingVersion;
            var dataflowReference = new StructureReferenceImpl("EXAMPLE", "TEST_ID", wildcardVersion, SdmxStructureEnumType.Dsd);

            Assert.AreEqual(dataflowReference.GetMatch(dsd.ImmutableInstance)!=null,isMatch);
        }

        [TestCaseSource(nameof(VerionsRequestTestSource))]
        public void TestVersionRequest(string version, DummyVersionRequest expectedRequest)
        {
            var testRequest = new VersionRequestCore(version);
            
            Assert.AreEqual(expectedRequest.SpecifiesVersion, testRequest.SpecifiesVersion);
            Assert.AreEqual(expectedRequest.VersionQueryType, testRequest.VersionQueryType);
            Assert.AreEqual(expectedRequest.Extension, testRequest.Extension);
            Assert.AreEqual(expectedRequest.Major, testRequest.Major);
            Assert.AreEqual(expectedRequest.Minor, testRequest.Minor);
            Assert.AreEqual(expectedRequest.Patch, testRequest.Patch);
            Assert.AreEqual(expectedRequest.WildCard?.WildcardType, testRequest.WildCard?.WildcardType);
            Assert.AreEqual(expectedRequest.WildCard?.WildcardPosition, testRequest.WildCard?.WildcardPosition);
        }

        /// <summary>
        /// A dummy class to hold control data for tests.
        /// </summary>
        public class DummyVersionRequest : IVersionRequest
        {
            public bool SpecifiesVersion { get; set; }

            public VersionQueryTypeEnum VersionQueryType { get; set; }

            public string Extension { get; set; }

            public int? Major { get; set; }

            public int? Minor { get; set; }

            public int? Patch { get; set; }

            public IVersionWildcard WildCard { get; set; }

            public int? VersionPart(VersionPosition position)
            {
                throw new NotImplementedException();
            }
        }

        // These are test cases that test the VersionRequestCore.
        // In the documentation it is written:
        // 1. MAJOR, MINOR or PATCH version parts in SDMX 3.0 artefact references CAN be wildcarded using "+" as extension.
        // 2. For references to non-dependent artefacts, MAJOR, MINOR or PATCH version parts in SDMX 3.0 artefact references
        // CAN alternatively be wildcarded using "*" as replacement: * means all available versions.
        // So we have different rules according to whether the the version request targets dependent or non-dependent artefacts.
        // Maybe we should include that distinction in the VersionRequestCore.
        private static object[] VerionsRequestTestSource()
        {
            return new object[]
            {
                new object[]{"2.4.0",
                    new DummyVersionRequest()
                    {
                        Major = 2, Minor = 4, Patch = 0,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.AllStable,
                        Extension = null,
                        WildCard = null
                    }
                },
                new object[]{"*", // this fails
                    new DummyVersionRequest()
                    {
                        Major = null, Minor = null, Patch = null,
                        SpecifiesVersion = false,
                        VersionQueryType = VersionQueryTypeEnum.All,
                        Extension = null,
                        WildCard = null
                    }
                },
                new object[]{"2.4.*-draft-ext",
                    new DummyVersionRequest()
                    {
                        Major = 2, Minor = 4, Patch = 0,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.All,
                        Extension = "draft-ext",
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.All, VersionPosition.Patch)
                    }
                },
                new object[]{"+.4.1-ext", // is that valid?
                    new DummyVersionRequest()
                    {
                        Major = 0, Minor = 4, Patch = 1,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.LatestStable,
                        Extension = "ext",
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.LatestStable, VersionPosition.Major)
                    }
                },
                new object[]{"2.4+.1-ext",
                    new DummyVersionRequest()
                    {
                        Major = 2, Minor = 4, Patch = 1,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.LatestStable,
                        Extension = "ext",
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.LatestStable, VersionPosition.Minor)
                    }
                },
                new object[]{"4.5.6+",
                    new DummyVersionRequest()
                    {
                        Major =4, Minor = 5, Patch = 6,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.LatestStable,
                        Extension = null,
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.LatestStable,VersionPosition.Patch)
                    }
                },
                //X.~.0 This matches the latest available version of an artefact in form of X.y.z or X.y.z-ext. It is equivalent to querying for:X.0~.0
                new object[]{"3.~.0",
                    new DummyVersionRequest()
                    {
                        Major =3, Minor = 0, Patch = 0,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.Latest,
                        Extension = null,
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.Latest,VersionPosition.Minor)
                    }
                },
                //X~.Y.Z This matches the latest available version of an artefact in form of x.y.z or x.y.z-ext where x.y.z >= X.Y.Z.
                new object[]{"1~.2.3",
                    new DummyVersionRequest()
                    {
                        Major =1, Minor = 2, Patch = 3,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.Latest,
                        Extension = null,
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.Latest,VersionPosition.Major)
                    }
                },

                //X*.Y.Z This matches all versions of an artefact in form of x.y.z or x.y.z-ext where x.y.z >= X.Y.Z.
                new object[]{"1*.2.3",
                    new DummyVersionRequest()
                    {
                        Major =1, Minor = 2, Patch = 3,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.All,
                        Extension = null,
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.All,VersionPosition.Major)
                    }
                },

                //X.*.0 This matches all versions of an artefact in form of X.y.z or X.y.z-ext. It is equivalent to querying for
                new object[]{"1.*.0",
                    new DummyVersionRequest()
                    {
                        Major =1, Minor = 0, Patch = 0,
                        SpecifiesVersion = true,
                        VersionQueryType = VersionQueryTypeEnum.All,
                        Extension = null,
                        WildCard = new VersionWildcardCore(VersionQueryTypeEnum.All,VersionPosition.Minor)
                    }
                },

            };
        }

        private static object[] VersionAndFinalFlagArguments()
        {
            // 1st argument: test version
            // 2nd argument: set mutable IsFinal value
            // 3rd argument: expected immutable IsFinal value
            return new object[] 
            {
                // these examples fall under 3.0 schema . There is no final in 3.0 so it is always NULL
                new object[] { "2.4.0"      , null                      , TertiaryBoolEnumType.True, null },
                new object[] { "2.4.0-draft", null                      , TertiaryBoolEnumType.False, null},
                new object[] { "2.4"        , null                      , TertiaryBoolEnumType.Unset, null},
                new object[] { "2.4.0-draft", TertiaryBoolEnumType.False, TertiaryBoolEnumType.False, null},
                new object[] { "2.4.0-draft", TertiaryBoolEnumType.Unset, TertiaryBoolEnumType.False, null},
                // Conflicts with business rules. Unset == False. 
                // new object[] { "2.4.0"      , TertiaryBoolEnumType.Unset, TertiaryBoolEnumType.True, null},
                // these examples fall under 2.x schema Important: Unset == False
                new object[] { "2.4.0"      , TertiaryBoolEnumType.True , TertiaryBoolEnumType.True, null},
                new object[] { "2.4.0"      , TertiaryBoolEnumType.False, TertiaryBoolEnumType.False, "2.4.0-draft" },
                new object[] { "2.4"        , TertiaryBoolEnumType.Unset, TertiaryBoolEnumType.Unset, null }
            };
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
