// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxStructureRetrievalManager.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Retrieves SDMX Structures and writes the data to the Structure Writer
// </summary>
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