// -----------------------------------------------------------------------
// <copyright file="Utils.cs" company="EUROSTAT">
//   Date Created : 2016-02-22
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjectsTests.
//     SdmxObjectsTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjectsTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjectsTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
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
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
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
                return new MetadataObjectCore(GenericMetadata.Load("StructureReferences/Metadata.xml"));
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
                var readable = new FileReadableDataLocation("StructureReferences/" + fileName)
                )
            {
                var structureWorkspace = manager.ParseStructures(readable);
                return structureWorkspace.GetStructureObjects(true);
            }
        }

        public static IDataStructureMutableObject BuildTestDataStructureMutableBean(string version, bool isNotFinal)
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

        public static void AddDimensionFor(IDataStructureMutableObject dsd,string id,bool multilingual)
        {
            var dimension = new DimensionMutableCore();
            dimension.Id = id;
            var representation = new RepresentationMutableCore();
            representation.TextFormat = new TextFormatMutableCore();
            representation.TextFormat.Multilingual = TertiaryBool.ParseBoolean(multilingual);
            dimension.Representation = representation;
            dimension.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "UNIT");
            dsd.AddDimension(dimension);
        }

        public static void AddAttributeFor(IDataStructureMutableObject dsd, string id, bool multilingual)
        {
            var attribute = new AttributeMutableCore();
            attribute.Id = id;
            attribute.AttachmentLevel = AttributeAttachmentLevel.DataSet;
            var representation = new RepresentationMutableCore();
            representation.TextFormat = new TextFormatMutableCore();
            representation.TextFormat.Multilingual = TertiaryBool.ParseBoolean(multilingual);
            attribute.Representation = representation;
            attribute.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "UNIT");
            dsd.AddAttribute(attribute);
        }
    

        public static void AddMeasureFor(IDataStructureMutableObject dsd, string id, bool multilingual)
        {
            var measure = new MeasureMutableCore();
            measure.Id = id;
            var representation = new RepresentationMutableCore();
            representation.TextFormat = new TextFormatMutableCore();
            representation.TextFormat.Multilingual = TertiaryBool.ParseBoolean(multilingual);
            measure.Representation = representation;
            measure.ConceptRef = new StructureReferenceImpl("EXAMPLE", "TEST_CONCEPT_SCHEME", "1.0.0", SdmxStructureEnumType.Concept, "UNIT");
            dsd.AddMeasure(measure);
        }
    }
}
