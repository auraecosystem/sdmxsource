// -----------------------------------------------------------------------
// <copyright file="IStructureSetObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Structure Set
    /// </summary>
    public interface IStructureSetObject : IMaintainableObject
    {
        /// <summary>
        ///     Gets the category scheme map list.
        /// </summary>
        IList<ICategorySchemeMapObject> CategorySchemeMapList { get; }

        /// <summary>
        ///     Gets the CodelistMap links a source and target codes from different
        ///     lists where there is a semantic equivalence between them.
        /// </summary>
        /// <value> </value>
        IList<ICodelistMapObject> CodelistMapList { get; }

        /// <summary>
        ///     Gets the ConceptSchemeMap links a source and target concepts from different schemes where there is a semantic
        ///     equivalence between them.
        /// </summary>
        /// <value> </value>
        IList<IConceptSchemeMapObject> ConceptSchemeMapList { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IStructureSetMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets the organisation scheme map list.
        /// </summary>
        IList<IOrganisationSchemeMapObject> OrganisationSchemeMapList { get; }

        /// <summary>
        ///     Gets the relatedStructures contains references to structures (key families and metadata structure definitions) and
        ///     structure usages (data flows and metadata flows) to indicate that a semantic relationship exist between them.
        ///     The details of these relationships can be found in the structure maps.
        /// </summary>
        /// <value> </value>
        IRelatedStructures RelatedStructures { get; }

        /// <summary>
        ///     Gets the StructureMap maps components from one structure to components to another structure,
        ///     and can describe how the value of the components are related.
        /// </summary>
        /// <value> </value>
        IList<IStructureMapObject> StructureMapList { get; }

        /// <summary>
        ///     Gets a stub reference of itself.
        ///     <p />
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        ///     The <see cref="IStructureSetObject" /> .
        /// </returns>
        /// <param name="actualLocation">
        ///     the Uri indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        ///     if true this Uri will be present on the serviceURL attribute, otherwise it will be treated as a structureURL
        ///     attribute
        /// </param>
        new IStructureSetObject GetStub(Uri actualLocation, bool isServiceUrl);
    }
}