// -----------------------------------------------------------------------
// <copyright file="IStructureSetMutableObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;

    #endregion

    /// <summary>
    ///     The StructureSetMutableObject interface.
    /// </summary>
    public interface IStructureSetMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets the category scheme map list.
        /// </summary>
        IList<ICategorySchemeMapMutableObject> CategorySchemeMapList { get; }

        /// <summary>
        ///     Gets the codelist map list.
        /// </summary>
        IList<ICodelistMapMutableObject> CodelistMapList { get; }

        /// <summary>
        ///     Gets the concept scheme map list.
        /// </summary>
        IList<IConceptSchemeMapMutableObject> ConceptSchemeMapList { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IStructureSetObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets the organisation scheme map list.
        /// </summary>
        IList<IOrganisationSchemeMapMutableObject> OrganisationSchemeMapList { get; }

        /// <summary>
        ///     Gets or sets the related structures.
        /// </summary>
        IRelatedStructuresMutableObject RelatedStructures { get; set; }

        /// <summary>
        ///     Gets the structure map list.
        /// </summary>
        IList<IStructureMapMutableObject> StructureMapList { get; }

        /// <summary>
        ///     The add category scheme map.
        /// </summary>
        /// <param name="categorySchemeMap">
        ///     The category scheme map.
        /// </param>
        void AddCategorySchemeMap(ICategorySchemeMapMutableObject categorySchemeMap);

        /// <summary>
        ///     The add codelist map.
        /// </summary>
        /// <param name="codelistMap">
        ///     The codelist map.
        /// </param>
        void AddCodelistMap(ICodelistMapMutableObject codelistMap);

        /// <summary>
        ///     The add concept scheme map.
        /// </summary>
        /// <param name="conceptSchemeMap">
        ///     The concept scheme map.
        /// </param>
        void AddConceptSchemeMap(IConceptSchemeMapMutableObject conceptSchemeMap);

        /// <summary>
        ///     The add organisation scheme map.
        /// </summary>
        /// <param name="organisationSchemeMap">
        ///     The organisation scheme map.
        /// </param>
        void AddOrganisationSchemeMap(IOrganisationSchemeMapMutableObject organisationSchemeMap);

        /// <summary>
        ///     The add structure map.
        /// </summary>
        /// <param name="structureMap">
        ///     The structure map.
        /// </param>
        void AddStructureMap(IStructureMapMutableObject structureMap);
    }
}