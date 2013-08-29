// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxStructureRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion
   
    /// <summary>
    ///     Retrieves SDMX Structures and writes the data to the Structure Writer
    /// </summary>
    public interface ISdmxStructureRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Gets all known agencies
        /// </summary>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetAgencies(IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets the agency with the given Id
        /// </summary>
        /// <param name="id">Agency Id
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetAgency(string id, IStructureWriterEngine structureWriter);

        // FUNC 2.1 add AgencySchemeObject, IDataProviderScheme and IDataConsumerScheme here

        /// <summary>
        /// Gets a single Categorisation, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCategorisation(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets CategorisationObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCategorisationObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single CategoryScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCategoryScheme(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets CategorySchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCategorySchemeObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single CodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCodelist(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets CodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetCodelistObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single ConceptScheme , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetConceptScheme(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets ConceptSchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetConceptSchemeObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single KeyFamily , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetDataStructure(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets DataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetDataStructureObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single Dataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetDataflow(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets DataflowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetDataflowObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single HierarchicCodeList , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetHierarchicCodeList(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets HierarchicalCodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetHierarchicCodeListObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a set of maintainables which includes the maintainable being queried for, defined by the StructureQueryObject parameter.
        ///     <p/>
        ///     Expects only ONE maintainable to be returned from this query
        /// </summary>
        /// <param name="query">
        /// The query.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        /// <exception cref="CrossReferenceException">
        /// </exception>
        void GetMaintainable(IStructureReference query, IStructureWriterEngine structureWriter);

        ///// <summary>
        ///// Gets a set of maintainables which includes the maintainable(s) being queried for, defined by the StructureQueryObject parameter,
        /////     and all the objects that are cross referenced by either the returned maintainable or any other maintainable in the returned set.
        ///// </summary>
        ///// <param name="query">
        ///// - containing both the referenced structure type and the attributes for that structure
        ///// </param>
        ///// <param name="structureWriter">
        ///// The structure Writer.
        ///// </param>
        //void GetMaintainableWithReferences(IStructureReference query, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single MetadataStructure , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetMetadataStructure(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets MetadataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetMetadataStructureObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single Metadataflow , this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetMetadataflow(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets MetadataFlowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetMetadataflowObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a single organisation scheme, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetOrganisationScheme(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets OrganisationSchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all OrganisationSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetOrganisationSchemeObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a process @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetProcessObject(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets ProcessObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IProcessObject
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetProcessObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a reporting taxonomy @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetReportingTaxonomy(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets ReportingTaxonomyObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetReportingTaxonomyObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets a structure set @object, this expects the ref object either to contain
        ///     a URN or all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetStructureSet(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        /// <summary>
        /// Gets StructureSetObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        /// The xref.
        /// </param>
        /// <param name="structureWriter">
        /// The structure Writer.
        /// </param>
        void GetStructureSetObjects(IMaintainableRefObject xref, IStructureWriterEngine structureWriter);

        #endregion
    }
}