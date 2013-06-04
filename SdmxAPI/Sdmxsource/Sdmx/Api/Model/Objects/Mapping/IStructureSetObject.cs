// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureSetObject.cs" company="EUROSTAT">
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
//   Represents an SDMX Structure Set
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        #region Public Properties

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
        ///     Gets the ConceptSchemeMap links a source and target concepts from different schemes where there is a semantic equivalence between them.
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

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a stub reference of itself.
        ///     <p/>
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        /// The <see cref="IStructureSetObject"/> .
        /// </returns>
        /// <param name="actualLocation">
        /// the Uri indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        /// if true this Uri will be present on the serviceURL attribute, otherwise it will be treated as a structureURL attribute
        /// </param>
        new IStructureSetObject GetStub(Uri actualLocation, bool isServiceUrl);

        #endregion
    }
}