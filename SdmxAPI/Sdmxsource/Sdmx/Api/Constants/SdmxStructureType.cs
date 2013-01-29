// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxStructureType.cs" company="Eurostat">
//   Date Created : 2012-10-03
//   //   Copyright (c) 2012 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The sdmx structure dic type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Constants
{

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    /// Defines all the structures that SDMX supports; includes methods to get urn prefix + is maintainable & identifiable
    /// </summary>
    public enum SdmxStructureEnumType
    {
        /// <summary>
        /// Null value. Can be used to check if the value is not set;
        /// </summary>
        Null = 0,
        //NON-IDENTIFIABLES
        Any, Annotation, CategoryId, Datasource, TextFormat, TextType, RelatedStructures, CodeListRef, Component, Dataset, ItemMap, LocalRepresentation, Computation, InputOutput, ConstrainedDataKey, ConstrainedDataKeySet, AttachmentConstraintAttachment, ContentConstraintAttachment, ReferencePeriod, ReleaseCalendar, TimeRange, KeyValues, CubeRegion, OrganisationScheme, MetadataDocument, MetadataSet, MetadataReport, MetadataReportTarget, MetadataReferenceValue, MetadataReportAttribute,

        //BASE
        AgencyScheme, Agency, DataProviderScheme, DataProvider, DataConsumerScheme, DataConsumer, OrganisationUnitScheme, OrganisationUnit,

        //CODELIST
        CodeList, Code, HierarchicalCodelist, Hierarchy, HierarchicalCode, Level,

        //CATEGORY SCHEME
        Categorisation, CategoryScheme, Category, ReportingTaxonomy, ReportingCategory,

        //CONCEPT SCHEME
        ConceptScheme, Concept,

        //DATA STRUCTURE
        Dsd, DataAttribute, AttributeDescriptor, Dataflow, Dimension, Group, CrossSectionalMeasure, DimensionDescriptor, MeasureDimension, MeasureDescriptor, PrimaryMeasure, TimeDimension,

        //METADATA STRUCTURE
        Msd, ReportStructure, MetadataAttribute, MetadataTarget, MetadataFlow, IdentifiableObjectTarget, DatasetTarget, ConstraintContentTarget,

        DimensionDescriptorValuesTarget, ReportPeriodTarget,

        //PROCESS
        Process, ProcessStep, Transition,

        //REGISTRY
        ProvisionAgreement, Registration, Subscription, AttachmentConstraint, ContentConstraint,

        //MAPPING
        StructureSet, StructureMap, ReportingTaxonomyMap, RepresentationMap, //IMPORTANT WHAT IS THE OBJECT CLASS HERE?
        CategoryMap, CategorySchemeMap, ConceptSchemeMap, CodeMap, CodeListMap, ComponentMap, ConceptMap, OrganisationMap, OrganisationSchemeMap, HybridCodelistMap, HybridCode
    }

    /// <summary>
    ///   The SDMX structure dictionary test type.
    /// </summary>
    public class SdmxStructureType : BaseConstantType<SdmxStructureEnumType>
    {
        #region Constants

        /// <summary>
        ///   The default version.
        /// </summary>
        private const string DefaultVersion = "1.0";

        #endregion

        #region Static Fields

        /// <summary>
        ///   The all instances.
        /// </summary>
        private static readonly Dictionary<SdmxStructureEnumType, SdmxStructureType> _instances =
            new Dictionary<SdmxStructureEnumType, SdmxStructureType>
                {
                    {
                        // NON-IDENTIFIABLES
                        SdmxStructureEnumType.Any, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Any, "Any")
                    }, 
                    {
                        SdmxStructureEnumType.Annotation, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Annotation, 
                        "Annotation")
                    }, 
                    {
                        SdmxStructureEnumType.CategoryId, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CategoryId, 
                        "Category ID")
                    }, 
                    {
                        SdmxStructureEnumType.Datasource, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Datasource, 
                        "DataSource")
                    }, 
                    {
                        SdmxStructureEnumType.TextFormat, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.TextFormat, 
                        "Text Format")
                    }, 
                    {
                        SdmxStructureEnumType.TextType, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.TextType, 
                        "Text Type")
                    }, 
                    {
                        SdmxStructureEnumType.RelatedStructures, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.RelatedStructures, 
                        "Related Structures")
                    }, 
                    {
                        SdmxStructureEnumType.CodeListRef, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CodeListRef, 
                        "CodelistRef")
                    }, 
                    {
                        SdmxStructureEnumType.Component, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Component, 
                        "Component")
                    }, 
                    {
                        SdmxStructureEnumType.Dataset, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Dataset, "DataSet")
                    }, 
                    {
                        SdmxStructureEnumType.ItemMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ItemMap, "Item Map")
                    }, 
                    {
                        SdmxStructureEnumType.LocalRepresentation, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.LocalRepresentation, 
                        "Local Representation")
                    }, 
                    {
                        SdmxStructureEnumType.Computation, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Computation, 
                        "Computation")
                    }, 
                    {
                        SdmxStructureEnumType.InputOutput, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.InputOutput, 
                        "Input/Output")
                    }, 
                    {
                        SdmxStructureEnumType.ConstrainedDataKey, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConstrainedDataKey, 
                        "Constrained Data Key")
                    }, 
                    {
                        SdmxStructureEnumType.ConstrainedDataKeySet, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConstrainedDataKeySet, 
                        "Data Key Set")
                    }, 
                    {
                        SdmxStructureEnumType.AttachmentConstraintAttachment, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.AttachmentConstraintAttachment, 
                        "Attachment Constraint Attachment")
                    }, 
                    {
                        // BASE
                        SdmxStructureEnumType.ContentConstraintAttachment, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ContentConstraintAttachment, 
                        "Content Constraint Attachment")
                    }, 
                    {
                        SdmxStructureEnumType.ReferencePeriod, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReferencePeriod, 
                        "Reference Period")
                    }, 
                    {
                        SdmxStructureEnumType.ReleaseCalendar, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReleaseCalendar, 
                        "Release Calendar")
                    }, 
                    {
                        SdmxStructureEnumType.TimeRange, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.TimeRange, 
                        "Time Range")
                    }, 
                    {
                        SdmxStructureEnumType.KeyValues, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.KeyValues, 
                        "Key Values")
                    }, 
                    {
                        SdmxStructureEnumType.CubeRegion, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CubeRegion, 
                        "Cube Region")
                    }, 
                    {
                        SdmxStructureEnumType.OrganisationScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.OrganisationScheme, 
                        "Organisation Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataDocument, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataDocument, 
                        "Metadata Document")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataSet, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataSet, 
                        "Metadata Set")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataReport, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataReport, 
                        "Metadata Report")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataReportTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataReportTarget, 
                        "Metadata Report Target")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataReferenceValue, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataReferenceValue, 
                        "Metadata Reference Value")
                    }, 
                    {
                        SdmxStructureEnumType.MetadataReportAttribute, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataReportAttribute, 
                        "Metadata Reported Attribute")
                    }, 
                    {
                        // BASE        
                        SdmxStructureEnumType.AgencyScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.AgencyScheme, 
                        "base", 
                        "AgencyScheme", 
                        "Agency Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.Agency, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Agency, 
                        "base", 
                        "Agency", 
                        "Agency", 
                        SdmxStructureEnumType.AgencyScheme)
                    }, 
                    {
                        SdmxStructureEnumType.DataProviderScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DataProviderScheme, 
                        "base", 
                        "DataProviderScheme", 
                        "Data Provider Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.DataProvider, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DataProvider, 
                        "base", 
                        "DataProvider", 
                        "Data Provider", 
                        SdmxStructureEnumType.DataProviderScheme)
                    }, 
                    {
                        SdmxStructureEnumType.DataConsumerScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DataConsumerScheme, 
                        "base", 
                        "DataConsumerScheme", 
                        "Data Consumer Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.DataConsumer, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DataConsumer, 
                        "base", 
                        "DataConsumer", 
                        "Data Consumer", 
                        SdmxStructureEnumType.DataConsumerScheme)
                    }, 
                    {
                        SdmxStructureEnumType.OrganisationUnitScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.OrganisationUnitScheme, 
                        "base", 
                        "OrganisationUnitScheme", 
                        "Organisation Unit Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.OrganisationUnit, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.OrganisationUnit, 
                        "base", 
                        "OrganisationUnit", 
                        "Organisation Unit", 
                        SdmxStructureEnumType.OrganisationUnitScheme)
                    }, 
                    {
                        // CODELIST        
                        SdmxStructureEnumType.CodeList, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CodeList, 
                        "codelist", 
                        "CodeList", 
                        "codelist", 
                        "Codelist", 
                        "Codelist")
                    }, 
                    {
                        SdmxStructureEnumType.Code, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Code, 
                        "codelist", 
                        "Code", 
                        "Code", 
                        SdmxStructureEnumType.CodeList)
                    }, 
                    {
                        SdmxStructureEnumType.HierarchicalCodelist, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.HierarchicalCodelist, 
                        "codelist", 
                        "HierarchicCodeList", 
                        "codelist", 
                        "HierarchicalCodelist", 
                        "Hierarchical Code List")
                    }, 
                    {
                        SdmxStructureEnumType.Hierarchy, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Hierarchy, 
                        "codelist", 
                        "Hierarchy", 
                        "Hierarchy", 
                        SdmxStructureEnumType.HierarchicalCodelist)
                    }, 
                    {
                        SdmxStructureEnumType.HierarchicalCode, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.HierarchicalCode, 
                        "codelist", 
                        "HierarchicalCode", 
                        "Hierarchical Code", 
                        SdmxStructureEnumType.Hierarchy)
                    }, 
                    {
                        SdmxStructureEnumType.Level, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Level, 
                        "codelist", 
                        "Level", 
                        "Level", 
                        SdmxStructureEnumType.Hierarchy)
                    }, 
                    {
                        // CATEGORY SCHEME        
                        SdmxStructureEnumType.Categorisation, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Categorisation, 
                        "categoryscheme", 
                        "Categorisation", 
                        "Categorisation")
                    }, 
                    {
                        SdmxStructureEnumType.CategoryScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CategoryScheme, 
                        "categoryscheme", 
                        "CategoryScheme", 
                        "Category Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.Category, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Category, 
                        "categoryscheme", 
                        "Category", 
                        "Category", 
                        SdmxStructureEnumType.CategoryScheme)
                    }, 
                    {
                        SdmxStructureEnumType.ReportingTaxonomy, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReportingTaxonomy, 
                        "categoryscheme", 
                        "ReportingTaxonomy", 
                        "Reporting Taxonomy")
                    }, 
                    {
                        SdmxStructureEnumType.ReportingCategory, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReportingCategory, 
                        "categoryscheme", 
                        "ReportingCategory", 
                        "Reporting Category", 
                        SdmxStructureEnumType.ReportingTaxonomy)
                    }, 
                    {
                        // CONCEPT SCHEME        
                        SdmxStructureEnumType.ConceptScheme, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConceptScheme, 
                        "conceptscheme", 
                        "ConceptScheme", 
                        "Concept Scheme")
                    }, 
                    {
                        SdmxStructureEnumType.Concept, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Concept, 
                        "conceptscheme", 
                        "Concept", 
                        "Concept", 
                        SdmxStructureEnumType.ConceptScheme)
                    }, 
                    {
                        // DATA STRUCTURE        
                        SdmxStructureEnumType.Dsd, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Dsd, 
                        "keyfamily", 
                        "KeyFamily", 
                        "datastructure", 
                        "DataStructure", 
                        "Data Structure Definition")
                    }, 
                    {
                        SdmxStructureEnumType.DataAttribute, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DataAttribute, 
                        "datastructure", 
                        "DataAttribute", 
                        "Data Attribute", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.AttributeDescriptor, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.AttributeDescriptor, 
                        "datastructure", 
                        "AttributeDescriptor", 
                        "Attribute Descriptor", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.Dataflow, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Dataflow, 
                        "keyfamily", 
                        "Dataflow", 
                        "datastructure", 
                        "Dataflow", 
                        "Dataflow")
                    }, 
                    {
                        SdmxStructureEnumType.Dimension, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Dimension, 
                        "datastructure", 
                        "Dimension", 
                        "Dimension", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.Group, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Group, 
                        "datastructure", 
                        "GroupDimensionDescriptor", 
                        "Group Dimension Descriptor", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.CrossSectionalMeasure, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CrossSectionalMeasure, 
                        "datastructure", 
                        "CrossSectionalMeasure", 
                        "Cross Sectional Measure", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.DimensionDescriptor, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DimensionDescriptor, 
                        "datastructure", 
                        "DimensionDescriptor", 
                        "Dimension Descriptor", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.MeasureDimension, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MeasureDimension, 
                        "datastructure", 
                        "MeasureDimension", 
                        "Measure Dimension", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.MeasureDescriptor, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MeasureDescriptor, 
                        "datastructure", 
                        "MeasureDescriptor", 
                        "Measure Descriptor", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.PrimaryMeasure, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.PrimaryMeasure, 
                        "datastructure", 
                        "PrimaryMeasure", 
                        "Primary Measure", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        SdmxStructureEnumType.TimeDimension, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.TimeDimension, 
                        "datastructure", 
                        "TimeDimension", 
                        "Time Dimension", 
                        SdmxStructureEnumType.Dsd)
                    }, 
                    {
                        // METADATA STRUCTURE        
                        SdmxStructureEnumType.Msd, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Msd, 
                        "metadatastructure", 
                        "MetadataStructure", 
                        "Metadata Structure")
                    }, 
                    {
                        SdmxStructureEnumType.ReportStructure, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReportStructure, 
                        "metadatastructure", 
                        "ReportStructure", 
                        "Report Structure", 
                        SdmxStructureEnumType.Msd)
                    }, 
                    {
                        SdmxStructureEnumType.MetadataAttribute, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataAttribute, 
                        "metadatastructure", 
                        "MetadataAttribute", 
                        "Metadata Attribute", 
                        SdmxStructureEnumType.ReportStructure)
                    }, 
                    {
                        SdmxStructureEnumType.MetadataTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataTarget, 
                        "metadatastructure", 
                        "MetadataTarget", 
                        "Metadata Target", 
                        SdmxStructureEnumType.Msd)
                    }, 
                    {
                        SdmxStructureEnumType.MetadataFlow, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.MetadataFlow, 
                        "metadatastructure", 
                        "Metadataflow", 
                        "Metadataflow")
                    },
                    {
                        SdmxStructureEnumType.IdentifiableObjectTarget, new SdmxStructureType(
                        SdmxStructureEnumType.IdentifiableObjectTarget, 
                        "metadatastructure", 
                        "IdentifiableObjectTarget", 
                        "Identifiable Object Target", 
                        SdmxStructureEnumType.MetadataTarget)
                    }, 
                    {
                        SdmxStructureEnumType.DatasetTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DatasetTarget, 
                        "metadatastructure", 
                        "DataSetTarget", 
                        "Data Set Target", 
                        SdmxStructureEnumType.MetadataTarget)
                    }, 
                    {
                        SdmxStructureEnumType.ConstraintContentTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConstraintContentTarget, 
                        "metadatastructure", 
                        "ConstraintContentTarget", 
                        "Constraint Content Set Target", 
                        SdmxStructureEnumType.MetadataTarget)
                    }, 
                    {
                        SdmxStructureEnumType.DimensionDescriptorValuesTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.DimensionDescriptorValuesTarget, 
                        "metadatastructure", 
                        "DimensionDescriptorValuesTarget", 
                        "Dimension Descriptor Values Target", 
                        SdmxStructureEnumType.MetadataTarget)
                    }, 
                    {
                        SdmxStructureEnumType.ReportPeriodTarget, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReportPeriodTarget, 
                        "metadatastructure", 
                        "ReportPeriodTarget", 
                        "Report Period Target", 
                        SdmxStructureEnumType.MetadataTarget)
                    }, 
                    {
                        // PROCESS        
                        SdmxStructureEnumType.Process, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Process, 
                        "process", 
                        "Process", 
                        "Process")
                    }, 
                    {
                        SdmxStructureEnumType.ProcessStep, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ProcessStep, 
                        "process", 
                        "ProcessStep", 
                        "Process Step", 
                        SdmxStructureEnumType.Process)
                    }, 
                    {
                        SdmxStructureEnumType.Transition, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Transition, 
                        "process", 
                        "Transition", 
                        "Transition", 
                        SdmxStructureEnumType.ProcessStep)
                    }, 
                    {
                        // REGISTRY        
                        SdmxStructureEnumType.ProvisionAgreement, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ProvisionAgreement, 
                        "registry", 
                        "ProvisionAgreement", 
                        "Provision Agreement")
                    }, 
                    {
                        SdmxStructureEnumType.Registration, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Registration, 
                        "registry", 
                        "Registration", 
                        "Registration")
                    }, 
                    {
                        SdmxStructureEnumType.Subscription, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.Subscription, 
                        "registry", 
                        "Subscription", 
                        "Subscription")
                    }, 
                    {
                        SdmxStructureEnumType.AttachmentConstraint, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.AttachmentConstraint, 
                        "registry", 
                        "AttachmentConstraint", 
                        "Attachment Constraint")
                    }, 
                    {
                        SdmxStructureEnumType.ContentConstraint, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ContentConstraint, 
                        "registry", 
                        "ContentConstraint", 
                        "Content Constraint")
                    }, 
                    {
                        // MAPPING        
                        SdmxStructureEnumType.StructureSet, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.StructureSet, 
                        "mapping", 
                        "StructureSet", 
                        "Structure Set")
                    }, 
                    {
                        SdmxStructureEnumType.StructureMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.StructureMap, 
                        "mapping", 
                        "StructureMap", 
                        "Structure Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.ReportingTaxonomyMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ReportingTaxonomyMap, 
                        "mapping", 
                        "ReportingTaxonomyMap", 
                        "Reporting Taxonomy Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.RepresentationMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.RepresentationMap, 
                        "mapping", 
                        "RepresentationMap", 
                        "Representation Map", 
                        SdmxStructureEnumType.StructureSet, 
                        false)
                    }, 
                    {
                        // IMPORTANT WHAT IS THE OBJECT CLASS HERE        
                        SdmxStructureEnumType.CategoryMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CategoryMap, 
                        "mapping", 
                        "CategoryMap", 
                        "Category Map", 
                        SdmxStructureEnumType.StructureSet, 
                        false)
                    }, 
                    {
                        SdmxStructureEnumType.CategorySchemeMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CategorySchemeMap, 
                        "mapping", 
                        "CategorySchemeMap", 
                        "Category Scheme Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.ConceptSchemeMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConceptSchemeMap, 
                        "mapping", 
                        "ConceptSchemeMap", 
                        "Concept Scheme Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.CodeMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CodeMap, 
                        "mapping", 
                        "CodeMap", 
                        "Code Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.CodeListMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.CodeListMap, 
                        "mapping", 
                        "CodelistMap", 
                        "CodelistMap", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.ComponentMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ComponentMap, 
                        "mapping", 
                        "ComponentMap", 
                        "Component Map", 
                        SdmxStructureEnumType.StructureSet, 
                        false)
                    }, 
                    {
                        SdmxStructureEnumType.ConceptMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.ConceptMap, 
                        "mapping", 
                        "ConceptMap", 
                        "Concept Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.OrganisationMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.OrganisationMap, 
                        "mapping", 
                        "OrganisationMap", 
                        "Organisation Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.OrganisationSchemeMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.OrganisationSchemeMap, 
                        "mapping", 
                        "OrganisationSchemeMap", 
                        "Organisation Scheme Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.HybridCodelistMap, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.HybridCodelistMap, 
                        "mapping", 
                        "HybridCodeListMap", 
                        "Hybrid Code List Map", 
                        SdmxStructureEnumType.StructureSet)
                    }, 
                    {
                        SdmxStructureEnumType.HybridCode, 
                        new SdmxStructureType(
                        SdmxStructureEnumType.HybridCode, 
                        "mapping", 
                        "HybridCodeMap", 
                        "Hybrid Code Map", 
                        SdmxStructureEnumType.StructureSet)
                    }
                };

        /// <summary>
        ///   The _maintainable types.
        /// </summary>
        private static readonly IList<SdmxStructureType> _maintainableTypes =
            (from v in _instances.Values where v.IsMaintainable select v).ToList();

        #endregion

        #region Fields

        /// <summary>
        ///   The _is identifiable.
        /// </summary>
        private readonly bool _isIdentifiable;

        /// <summary>
        ///   The _is maintainable.
        /// </summary>
        private readonly bool _isMaintainable;

        /// <summary>
        ///   The parent structure as a <see cref="SdmxStructureEnumType" />
        /// </summary>
        private readonly SdmxStructureEnumType _parentStructureEnumType;

        /// <summary>
        ///   The _type.
        /// </summary>
        private readonly string _type;

        /// <summary>
        ///   The _urn class.
        /// </summary>
        private readonly string _urnClass;

        /// <summary>
        ///   The _urn package.
        /// </summary>
        private readonly string _urnPackage;

        /// <summary>
        ///   The _urn prefix.
        /// </summary>
        private readonly string _urnPrefix;

        /// <summary>
        ///   The _v2 class.
        /// </summary>
        private readonly string _version2Class;

        /// <summary>
        ///   The _v2 package.
        /// </summary>
        private readonly string _version2Package;

        /// <summary>
        ///   The _version 2 urn prefix.
        /// </summary>
        private readonly string _version2UrnPrefix;

        /// <summary>
        ///   The _parent structure type.
        /// </summary>
        private SdmxStructureType _parentStructureType;

        #endregion

        /* !!! */
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <see cref="SdmxStructureEnumType"/> type. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        private SdmxStructureType(SdmxStructureEnumType enumType, string type) : base(enumType)
        {
            this._type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <see cref="SdmxStructureEnumType"/> type.
        /// </param>
        /// <param name="urnPackage">
        /// The urn package. 
        /// </param>
        /// <param name="urnClass">
        /// The urn class. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        private SdmxStructureType(SdmxStructureEnumType enumType, string urnPackage, string urnClass, string type)
            : this(enumType, urnClass, urnClass, type, SdmxStructureEnumType.Null)
        {
            this._urnPackage = urnPackage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <see cref="SdmxStructureEnumType"/> type.
        /// </param>
        /// <param name="version2Package">
        /// The version 2 package. 
        /// </param>
        /// <param name="version2Class">
        /// The version 2 class. 
        /// </param>
        /// <param name="urnPackage">
        /// The urn package. 
        /// </param>
        /// <param name="urnClass">
        /// The urn class. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        private SdmxStructureType(
            SdmxStructureEnumType enumType, 
            string version2Package, 
            string version2Class, 
            string urnPackage, 
            string urnClass, 
            string type)
            : this(enumType, urnPackage, urnClass, type, SdmxStructureEnumType.Null)
        {
            this._version2Class = version2Class;
            this._version2Package = version2Package;
            this._version2UrnPrefix = "urn:sdmx:org.sdmx.infomodel." + version2Package + "." + version2Class + "=";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <see cref="SdmxStructureEnumType"/> type. 
        /// </param>
        /// <param name="urnPackage">
        /// The urn package. 
        /// </param>
        /// <param name="urnClass">
        /// The urn class. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        /// <param name="parentStructureType">
        /// The parent structure type. 
        /// </param>
        private SdmxStructureType(
            SdmxStructureEnumType enumType, 
            string urnPackage, 
            string urnClass, 
            string type, 
            SdmxStructureEnumType parentStructureType) : base(enumType)
        {
            this._urnPackage = urnPackage;
            this._urnClass = urnClass;
            this._type = type;
            this._isMaintainable = parentStructureType == SdmxStructureEnumType.Null;
            this._parentStructureEnumType = parentStructureType;
            this._isIdentifiable = true;
            this._urnPrefix = "urn:sdmx:org.sdmx.infomodel." + urnPackage + "." + urnClass + "=";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxStructureType"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <see cref="SdmxStructureEnumType"/> type.
        /// </param>
        /// <param name="urnPackage">
        /// The urn package. 
        /// </param>
        /// <param name="urnClass">
        /// The urn class. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        /// <param name="parentStructureType">
        /// The parent structure type. 
        /// </param>
        /// <param name="isIdentifiable">
        /// The is identifiable. 
        /// </param>
        private SdmxStructureType(
            SdmxStructureEnumType enumType, 
            string urnPackage, 
            string urnClass, 
            string type, 
            SdmxStructureEnumType parentStructureType, 
            bool isIdentifiable)
            : this(enumType, urnPackage, urnClass, type, parentStructureType)
        {
            this._isIdentifiable = isIdentifiable;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the maintainable structure types.
        /// </summary>
        public static IList<SdmxStructureType> MaintainableStructureTypes
        {
            get
            {
                return new List<SdmxStructureType>(_maintainableTypes);
            }
        }

        /// <summary>
        ///   Gets the values.
        /// </summary>
        public static IEnumerable<SdmxStructureType> Values
        {
            get
            {
                return _instances.Values;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether is identifiable.
        /// </summary>
        public bool IsIdentifiable
        {
            get
            {
                return this._isIdentifiable;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether is maintainable.
        /// </summary>
        public bool IsMaintainable
        {
            get
            {
                return this._isMaintainable;
            }
        }

        /// <summary>
        ///   Gets the minimum nested depth this structure is from the maintainable parent, 0 indexed
        /// </summary>
        public int NestedDepth
        {
            get
            {
                SdmxStructureType currentParent = this.ParentStructureType;
                int i = 0;
                if (currentParent != null)
                {
                    while (!currentParent.IsMaintainable)
                    {
                        i++;
                        currentParent = currentParent.ParentStructureType;
                    }
                }

                return i;
            }
        }

        /// <summary>
        ///   Gets the parent structure type.
        /// </summary>
        public SdmxStructureType ParentStructureType
        {
            get
            {
                SdmxStructureType parentType;
                if (this._parentStructureEnumType != SdmxStructureEnumType.Null && this._parentStructureType == null
                    && _instances.TryGetValue(this._parentStructureEnumType, out parentType))
                {
                    this._parentStructureType = parentType;
                }

                return this._parentStructureType;
            }
        }

        /// <summary>
        ///   Gets the type.
        /// </summary>
        public string Type
        {
            get
            {
                return this._type;
            }
        }

        /// <summary>
        ///   Gets the urn class.
        /// </summary>
        public string UrnClass
        {
            get
            {
                return this._urnClass;
            }
        }

        /// <summary>
        ///   Gets the urn package.
        /// </summary>
        public string UrnPackage
        {
            get
            {
                return this._urnPackage;
            }
        }

        /// <summary>
        ///   Gets the urn prefix.
        /// </summary>
        public string UrnPrefix
        {
            get
            {
                return this._urnPrefix;
            }
        }

        /// <summary>
        ///   Gets the version 2 class.
        /// </summary>
        public string V2Class
        {
            get
            {
                return this._version2Class;
            }
        }

        /// <summary>
        ///   Gets the version 2 package.
        /// </summary>
        public string V2Package
        {
            get
            {
                return this._version2Package;
            }
        }

        /// <summary>
        ///   Gets the version 2 urn prefix.
        /// </summary>
        public string V2UrnPrefix
        {
            get
            {
                return this._version2UrnPrefix;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a <see cref="SdmxStructureType"/> from the specified <paramref name="sdmxStructure"/>
        /// </summary>
        /// <param name="sdmxStructure">
        /// The <see cref="SdmxStructureEnumType"/> 
        /// </param>
        /// <returns>
        /// a <see cref="SdmxStructureType"/> from the specified <paramref name="sdmxStructure"/> 
        /// </returns>
        public static SdmxStructureType GetFromEnum(SdmxStructureEnumType sdmxStructure)
        {
            SdmxStructureType sdmxStructureType;
            if (_instances.TryGetValue(sdmxStructure, out sdmxStructureType))
            {
                return sdmxStructureType;
            }

            return null;
        }

        /// <summary>
        /// Parses a string representation of the Object Class (ignores case) to return the Structure Type.  
        ///   Accepts SDMX v2.0 Class and 2.1 Class
        ///   Example : <c>Metadataflow</c> would return <see cref="SdmxStructureEnumType.MetadataFlow"/>
        /// </summary>
        /// <param name="structureClass">
        /// The Structure Class
        /// </param>
        /// <returns>
        /// The <see cref="SdmxStructureType"/> . 
        /// </returns>
        public static SdmxStructureType ParseClass(string structureClass)
        {
            foreach (SdmxStructureType currentType in Values)
            {
                if (currentType.IsIdentifiable)
                {
                    if (currentType.UrnClass.Equals(structureClass, StringComparison.OrdinalIgnoreCase))
                    {
                        return currentType;
                    }

                    if (currentType.V2Class != null
                        && currentType.V2Class.Equals(structureClass, StringComparison.OrdinalIgnoreCase))
                    {
                        return currentType;
                    }
                }
            }

            throw new ArgumentException("Could not find structure type with class '" + structureClass + "'");
        }

        /// <summary>
        /// Parses a string representation of the Object Class (ignores case) and package (ignores case) to return the Structure Type.  
        ///   Accepts SDMX v2.0 and 2.1 package and class
        /// </summary>
        /// <param name="structurePackage">
        /// </param>
        /// <param name="structureClass">
        /// </param>
        /// <returns>
        /// The <see cref="SdmxStructureType"/> . 
        /// </returns>
        public static SdmxStructureType ParsePackageAndClass(string structurePackage, string structureClass)
        {
            foreach (SdmxStructureType currentType in Values)
            {
                if (currentType.IsIdentifiable)
                {
                    if (currentType.UrnClass.Equals(structureClass) && currentType.UrnPackage.Equals(structurePackage))
                    {
                        return currentType;
                    }

                    if (currentType.V2Class != null && currentType.V2Package != null)
                    {
                        if (currentType.V2Class.Equals(structureClass) && currentType.V2Package.Equals(structurePackage))
                        {
                            return currentType;
                        }
                    }
                }
            }

            throw new ArgumentException(
                "Could not find structure type with package '" + structurePackage + "' and class '" + structureClass
                + "'");
        }

        /// <summary>
        /// Parses a URN prefix (ignores case) to return the STRUCTURE_TYPE, throws an exception if the prefix does not belong to a structure type
        ///   Accepts SDMX v2.0 prefixes and 2.1 prefixes
        /// </summary>
        /// <param name="prefix">
        /// The URN prefix
        /// </param>
        /// <returns>
        /// The <see cref="SdmxStructureType"/> . 
        /// </returns>
        public static SdmxStructureType ParsePrefix(string prefix)
        {
            if (!prefix.EndsWith("=", StringComparison.Ordinal))
            {
                prefix += "=";
            }

            foreach (SdmxStructureType currentType in Values)
            {
                if (currentType.UrnPrefix != null)
                {
                    if (currentType.UrnPrefix.Equals(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return currentType;
                    }
                }
            }

            foreach (SdmxStructureType currentType in Values)
            {
                if (currentType.V2UrnPrefix != null)
                {
                    if (currentType.V2UrnPrefix.Equals(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        return currentType;
                    }
                }
            }

            throw new StructureException(ExceptionCode.StructureUrnMalformedUnkownPrefix, prefix);
        }

        /// <summary>
        /// Generates a URN with the given agencyId, maintainable Id, and version, and additional identifiers (if this is not a maintainable type)
        /// </summary>
        /// <param name="agencyId">
        /// the agency Id required 
        /// </param>
        /// <param name="maintId">
        /// The maintainable Id required 
        /// </param>
        /// <param name="version">
        /// version defaults to MaintainableBean.DEFAULT_VERSION 
        /// </param>
        /// <param name="identifiableIds">
        /// identifiableIds required if this is an identifiable structure, otherwise not required 
        /// </param>
        /// <returns>
        /// SDMX urn 
        /// </returns>
        public string GenerateUrn(string agencyId, string maintId, string version, params string[] identifiableIds)
        {
            if (string.IsNullOrEmpty(agencyId))
            {
                throw new ArgumentNullException("agencyId");
            }

            if (string.IsNullOrEmpty(maintId))
            {
                throw new ArgumentNullException("maintId");
            }

            if (string.IsNullOrEmpty(version))
            {
                // %%% Hardcoded the 1.0  as we cannot have const on interfaces 
                // %%% version = IMaintainableObject.DEFAULT_VERSION;
                version = DefaultVersion;
            }

            if (identifiableIds != null && identifiableIds.Length > 0)
            {
                if (this.IsMaintainable)
                {
                    throw new ArgumentException(
                        "Generate maintainable URN given too many args (given identifiable ids) ");
                }
            }

            if (!this.IsMaintainable)
            {
                if (identifiableIds == null || identifiableIds.Length == 0)
                {
                    throw new ArgumentException("Generate identifiable URN missing required identifiable id");
                }
            }

            string returnString = string.Format(
                CultureInfo.InvariantCulture, "{0}{1}:{2}({3})", this._urnPrefix, agencyId, maintId, version);
            if (identifiableIds != null)
            {
                returnString = identifiableIds.Aggregate(
                    returnString, 
                    (current, currentIdentId) =>
                    string.Format(CultureInfo.InvariantCulture, "{0}.{1}", current, currentIdentId));
            }

            return returnString;
        }

        /// <summary>
        ///   Returns a <see cref="T:System.String" /> that represents the current <see cref="SdmxStructureType" />.
        /// </summary>
        /// <returns> A <see cref="T:System.String" /> that represents the current <see cref="SdmxStructureType" /> . </returns>
        /// <filterpriority>2</filterpriority>
        public override string ToString()
        {
            return this._type;
        }

        #endregion
    }
}