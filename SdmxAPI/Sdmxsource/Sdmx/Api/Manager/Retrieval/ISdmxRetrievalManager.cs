// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxObjectRetrievalManager.cs" company="EUROSTAT">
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
//   Manages the retrieval of structures and returns the responses as SDMX Objects.
//   <p />
//   The SdmxObjectRetrievalManager contains the means to return sdmxObjects by simple search criteria, based on a reference structure,
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the retrieval of structures and returns the responses as SDMX Objects.
    ///     <p />
    ///     The SdmxObjectRetrievalManager contains the means to return sdmxObjects by simple search criteria, based on a reference structure,
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="ISdmxObjectRetrievalManager" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface ISdmxObjectRetrievalManager
    {
        // IMPORTANT PUT REGISTARION AND SUBSCRIPTION ONTO THIS INTERFACE, THIS MAKES THE REGISTRATION RETRIEVAL OBSOLETEE 
        #region Public Methods and Operators

        /// <summary>
        /// Gets the agency with the given Id
        /// </summary>
        /// <param name="id">
        /// The id parameter. 
        /// </param>
        /// <returns>
        /// The <see cref="IAgency"/> .
        /// </returns>
        IAgency GetAgency(string id);

        /// <summary>
        /// Gets a single agency scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/> .
        /// </returns>
        IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single agency scheme , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IAgencyScheme"/> .
        /// </returns>
	    IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets IAgencyScheme that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IAgencyScheme
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns AgencySchemeObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all AgencySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets a single attachment constraint, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IAttachmentConstraintObject"/> .
        /// </returns>
        IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single attachment constraint, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IAttachmentConstraintObject"/> .
        /// </returns>
	    IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets AttachmentConstraintObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref);

        /// <summary>
        /// Returns AttachmentConstraintBeans that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub);
        
        /// <summary>
        /// Gets a single Categorisation, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/> .
        /// </returns>
        ICategorisationObject GetCategorisation(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single Categorisation, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="ICategorisationObject"/> .
        /// </returns>
	    ICategorisationObject GetCategorisation(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets CategorisationObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns CategorisationObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets a single CategoryScheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeObject"/> .
        /// </returns>
        ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single CategoryScheme , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="ICategorySchemeObject"/> .
        /// </returns>
	    ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets CategorySchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns CategorySchemeObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single CodeList , this expects the reference object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObject"/> .
        /// </returns>
        ICodelistObject GetCodelist(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single CodeList , this expects the reference object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObject"/> .
        /// </returns>
	    ICodelistObject GetCodelist(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets CodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns CodelistObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single ConceptScheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeObject"/> .
        /// </returns>
        IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single ConceptScheme , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IConceptSchemeObject"/> .
        /// </returns>
	    IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets ConceptSchemeObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ConceptSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single content constraint, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/> .
        /// </returns>
        IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single content constraint, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IContentConstraintObject"/> .
        /// </returns>
	    IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets IContentConstraintObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ContentConstraintObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref, bool returnLatest, bool returnStub);
 
        /// <summary>
        /// Gets a single data consumer scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/> .
        /// </returns>
        IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single data consumer scheme , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IDataConsumerScheme"/> .
        /// </returns>
        IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets IDataConsumerScheme that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IDataConsumerScheme
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns DataConsumerSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataConsumerSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets a single data provider scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/> .
        /// </returns>
        IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single data provider scheme , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IDataProviderScheme"/> .
        /// </returns>
	    IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets IDataProviderScheme that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IDataProviderScheme
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns DataProviderSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataProviderSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets a single DataStructure.
        ///     This expects the ref object to contain all the attributes required to uniquely identify the object.
        ///     If version information is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureObject"/> .
        /// </returns>
        IDataStructureObject GetDataStructure(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single DataStructure.
        /// This expects the ref object to contain all the attributes required to uniquely identify the object.
        /// If version information is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureObject"/> .
        /// </returns>
	    IDataStructureObject GetDataStructure(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets DataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns DataStructureObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single Dataflow , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowObject"/> .
        /// </returns>
        IDataflowObject GetDataflow(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single Dataflow , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IDataflowObject"/> .
        /// </returns>
	    IDataflowObject GetDataflow(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets DataflowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns DataflowObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single HierarchicCodeList , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistObject"/> .
        /// </returns>
        IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single HierarchicCodeList , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IHierarchicalCodelistObject"/> .
        /// </returns>
	    IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets HierarchicalCodelistObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns HierarchicalCodelistObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a maintainable defined by the StructureQueryObject parameter.
        ///     <p/>
        ///     Expects only ONE maintainable to be returned from this query
        /// </summary>
        /// <param name="sRref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one MaintainableObject
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IMaintainableObject"/> .
        /// </returns>
        IMaintainableObject GetMaintainable(IStructureReference sRref, bool returnStub);

        ///// <summary>
        ///// Gets a set of maintainable objects which includes the maintainable(s) being queried for, defined by the StructureQueryObject parameter,
        /////     and all the objects that are cross referenced by either the returned maintainable or any other maintainable in the returned set.
        ///// </summary>
        ///// <param name="query">
        ///// - containing both the referenced structure type and the attributes for that structure
        ///// </param>
        ///// <returns>
        ///// The <see cref="ISet{IMaintainableObject}"/> .
        ///// </returns>
        //ISet<IMaintainableObject> GetMaintainableWithReferences(IStructureReference query);

        /// <summary>
        /// Gets a single MetadataStructure , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionObject"/> .
        /// </returns>
        IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single MetadataStructure , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataStructureDefinitionObject"/> .
        /// </returns>
	    IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref, bool returnStub);
       
        /// <summary>
        /// Gets MetadataStructureObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns MetadataStructureObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single Metadataflow , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlow"/> .
        /// </returns>
        IMetadataFlow GetMetadataflow(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single Metadataflow , this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IMetadataFlow"/> .
        /// </returns>
	    IMetadataFlow GetMetadataflow(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets MetadataFlowObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns MetadataFlowObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a single organisation unit scheme, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeObject"/> .
        /// </returns>
        IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a single organisation unit scheme, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IOrganisationUnitSchemeObject"/> .
        /// </returns>
	    IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets IOrganisationUnitSchemeObject that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IOrganisationUnitSchemeObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns OrganisationUnitSchemeObjects that match the parameters in the ref object.  If the ref object is null or 
        /// has no attributes set, then this will be interpreted as a search for all OrganisationUnitSchemeObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a process @object, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/> .
        /// </returns>
        IProcessObject GetProcessObject(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a process bean, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IProcessObject"/> .
        /// </returns>
        IProcessObject GetProcessObject(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets ProcessObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IProcessObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ProcessObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all ProcessObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a provision agreement @object, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/> .
        /// </returns>
        IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a provision agreement bean, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IProvisionAgreementObject"/> .
        /// </returns>
        IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets ProvisionAgreementObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all IProcessObject
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ProvisionAgreementObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all ProvisionAgreementObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a reporting taxonomy @object, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/> .
        /// </returns>
        IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a reporting taxonomy bean, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///  If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IReportingTaxonomyObject"/> .
        /// </returns>
        IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets ReportingTaxonomyObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns ReportingTaxonomyObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        /// <summary>
        /// Gets a structure set @object, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetObject"/> .
        /// </returns>
        IStructureSetObject GetStructureSet(IMaintainableRefObject xref);

        /// <summary>
        /// Returns a structure set bean, this expects the ref object to contain
        /// all the attributes required to uniquely identify the object.  If version information
        /// is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// The <see cref="IStructureSetObject"/> .
        /// </returns>
        IStructureSetObject GetStructureSet(IMaintainableRefObject xref, bool returnStub);

        /// <summary>
        /// Gets StructureSetObjects that match the parameters in the ref @object.  If the ref @object is null or
        ///     has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        /// The maintainable reference.
        /// </param>
        /// <returns>
        /// set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref);

        /// <summary>
        /// Returns StructureSetObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        /// The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        /// If true then the latest versions of the structures that match the query will be returned.  If version information is supplied
        /// then it will be ignored
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref, bool returnLatest, bool returnStub);

        #endregion
    }
}