// -----------------------------------------------------------------------
// <copyright file="TestCrossReferenceResolverEngineV20.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxApiTests
{
    using System.Collections;
    using System.Collections.Generic;
    using NUnit.Framework;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Datastructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;
    using Moq;
    using System.Linq;

   [TestFixture]
    public class TestCrossReferenceResolverEngineV20
    {

       private const string FileDataFlow = "tests/v20/ESTAT+SSTSCONS_PROD_M+2.0.xml";
       private const string FilekeyBean = "tests/v20/ESTAT+STS+2.0.xml";
       private const string FileMaintainableObject = "tests/v20/ESTAT+DEMOGRAPHY+2.1.xml";

        private IDataQueryParseManager dataQueryParseManager;
        private IStructureParsingManager parsingManager;
        private Mock<ISdmxObjectRetrievalManager> beanRetrivalManager;
        ISet<IMaintainableObject> maintainableObjectSet;
        IDataStructureObject dataStructureObject;

        [TestFixtureSetUp]
        public void Init()
        {

            IStructureWorkspace structureWorkspace;
            IDataflowObject dataflowObject;
            
          

            dataQueryParseManager = new DataQueryParseManager(SdmxSchemaEnumType.VersionTwo);
            parsingManager = new StructureParsingManager(SdmxSchemaEnumType.VersionTwo);
            beanRetrivalManager = new Mock<ISdmxObjectRetrievalManager>();

            using (var fileDataFlowReadableDataLocation = new FileReadableDataLocation(FileDataFlow))
            {
                structureWorkspace = parsingManager.ParseStructures(fileDataFlowReadableDataLocation);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                dataflowObject = structureBeans.Dataflows.First();
                Assert.IsNotNull(dataflowObject);

            }

            using (var fileKeybeanReadableDataLocation = new FileReadableDataLocation(FilekeyBean))
            {
                structureWorkspace = parsingManager.ParseStructures(fileKeybeanReadableDataLocation);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(false);
                dataStructureObject = structureBeans.DataStructures.First();
                Assert.IsNotNull(dataStructureObject);
            }

            using (var fileMaintainableObject = new FileReadableDataLocation(FileMaintainableObject))
            {
                structureWorkspace = parsingManager.ParseStructures(fileMaintainableObject);
                maintainableObjectSet = structureWorkspace.GetStructureObjects(true).GetAllMaintinables();
            }

            beanRetrivalManager.Setup(m => m.GetDataflow(It.IsAny<IMaintainableRefObject>())).Returns(dataflowObject);
            beanRetrivalManager.Setup(m => m.GetDataStructure(It.IsAny<IMaintainableRefObject>())).Returns(dataStructureObject);
        }

       [Test]
       [TestCase("tests/v20/ESTAT+STS+2.0.xml")]
       public void TestCrossReferenceResolverEngine(string file)
        {
            using (IReadableDataLocation fileReadableDataLocation = new FileReadableDataLocation(file))
            {
                ICrossReferenceResolverEngine crossReferenceResolverEngine = new CrossReferenceResolverEngineCore();
                IStructureWorkspace structureWorkspace = parsingManager.ParseStructures(fileReadableDataLocation);
                Assert.NotNull(structureWorkspace);
                ISdmxObjects structureBeans = structureWorkspace.GetStructureObjects(true);
                
                ICodelistObject immutableInstance = CreateSampleCodelist();
                var cross = new CrossReferenceImpl(immutableInstance, "urn:sdmx:org.sdmx.infomodel.datastructure.DataStructure=TFFS:CRED_EXT_DEBT(1.0)");

                var i = 0;

                foreach (var maintainableObject in maintainableObjectSet)
                {
                    beanRetrivalManager.Setup(m => m.GetMaintainable(It.IsAny<IStructureReference>())).Returns(maintainableObject);

                    IIdentifiableObject ret = crossReferenceResolverEngine.ResolveCrossReference(cross, beanRetrivalManager.Object);
                    Assert.IsNotNull(ret);
                    Assert.AreEqual(maintainableObject.Urn, ret.Urn);
                    
                    IDictionary<IIdentifiableObject, ISet<ICrossReference>> missingCrossRef = crossReferenceResolverEngine.GetMissingCrossReferences(structureBeans, 10, beanRetrivalManager.Object);
                    Assert.IsNotEmpty(missingCrossRef);
                    Assert.AreEqual(dataStructureObject.DimensionList.Dimensions[0].Urn, missingCrossRef.First().Key.Urn);
                    Assert.AreEqual(dataStructureObject.PrimaryMeasure.Urn, missingCrossRef.Skip(1).First().Key.Urn);
                    Assert.AreEqual(dataStructureObject.TimeDimension.Urn, missingCrossRef.Skip(2).First().Key.Urn);
                    i++;
                }
                IDictionary<string, ISet<IMaintainableObject>> missingAgencies = crossReferenceResolverEngine.GetMissingAgencies(structureBeans, beanRetrivalManager.Object);
                Assert.IsNotEmpty(missingAgencies);
            }
        }


       private static ICodelistObject CreateSampleCodelist()
       {
           ICodelistMutableObject codelist = new CodelistMutableCore();
           codelist.Id = "CL_3166A2";
           codelist.AgencyId = "ISO";
           codelist.AddName("en", "Test CL");
           ICodeMutableObject code = new CodeMutableCore();
           code.Id = "AR";
           code.AddName("en", "Code " + code.Id);
           codelist.AddItem(code);
           ICodelistObject immutableInstance = codelist.ImmutableInstance;
           return immutableInstance;
       }
    }
}
