using System.Collections.Generic;
using System.Linq;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Metadata;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Util.Io;

namespace SdmxObjectsTests
{
    public class Utils
    {

        public static ICodelistObject Codelist
        {
            get { return GetStructures("Structures.xml").Codelists.FirstOrDefault(); }
        }

        public static IHierarchicalCodelistObject HierarchicalCodelist
        {
            get { return GetStructures("Structures.xml").HierarchicalCodelists.FirstOrDefault(); }
        }

        public static List<ICodelistObject> CodelistsForHierarchical
        {
            get { return GetStructures("CodelistsForHierarchical.xml").Codelists.ToList(); }
        }

        public static IDataStructureObject DataStructure
        {
            get
            {
                return GetStructures("Structures.xml").DataStructures.FirstOrDefault();
            }
        }


        public static IConceptSchemeObject ConceptScheme
        {
            get
            {
                return GetStructures("Structures.xml").ConceptSchemes.FirstOrDefault();
            }
        }

        public static IDataflowObject DataFlow
        {
            get
            {
                return GetStructures("Structures.xml").Dataflows.FirstOrDefault();
            }
        }

        public static IGroup Group
        {
            get
            {
                return GetStructures("Structures.xml").DataStructures.First().Groups.FirstOrDefault();
            }
        }

        public static ICategorisationObject Categorisation
        {
            get { return GetStructures("Structures.xml").Categorisations.FirstOrDefault(); }
        }

        public static ICategoryObject Category
        {
            get
            {
                return GetStructures("Structures.xml").CategorySchemes.FirstOrDefault().Items.FirstOrDefault();
            }
        }

        public static ICategorySchemeObject CategoryScheme
        {
            get { return GetStructures("Structures.xml").CategorySchemes.FirstOrDefault(); }
        }

        public static IProvisionAgreementObject ProvisionAgreement
        {
            get { return GetStructures("ProvisionAgreement.xml").ProvisionAgreements.FirstOrDefault(); }
        }

        public static IDataProvider DataProvider
        {
            get { return GetStructures("Structures.xml").DataProviderSchemes.First().Items.FirstOrDefault(); }
        }

        public static ISdmxObjects Structures
        {
            get { return GetStructures("Structures.xml"); }
        }

        public static IRegistrationObject Registration
        {
            get { return GetStructures("Registration.xml").Registrations.FirstOrDefault(); }
        }

        public static IProcessObject Process
        {
            get { return GetStructures("Process.xml").Processes.FirstOrDefault(); }
        }

        public static List<IProcessStepObject> ProcessSteps
        {
            get { return GetStructures("Process.xml").Processes.FirstOrDefault().ProcessSteps.ToList(); }
        }

        public static IMetadata Metadata
        {
            get
            {
                return new MetadataObjectCore(GenericMetadata.Load("../../StructureReferences/Metadata.xml"));
            }
        }

        public static ISdmxObjects StructuresForMetadata
        {
            get { return GetStructures("Metadata.xml"); }
        }

        private static ISdmxObjects GetStructures(string fileName)
        {
            IStructureParsingManager manager = new StructureParsingManager();
            using (
                var readable = new FileReadableDataLocation("../../StructureReferences/" + fileName)
                )
            {
                var structureWorkspace = manager.ParseStructures(readable);
                return structureWorkspace.GetStructureObjects(true);
            }
        }
    }
}