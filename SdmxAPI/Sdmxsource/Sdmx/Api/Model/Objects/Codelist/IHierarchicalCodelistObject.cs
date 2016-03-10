// -----------------------------------------------------------------------
// <copyright file="IHierarchicalCodelistObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX IHierarchical Code List
    /// </summary>
    public interface IHierarchicalCodelistObject : IMaintainableObject
    {
        /// <summary>
        ///     Gets any CodelistRefObjects as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no ICodelistRef exist
        /// </summary>
        /// <value> </value>
        IList<ICodelistRef> CodelistRef { get; }

        /// <summary>
        ///     Gets any child hierarchies as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if no child hierarchies exist
        /// </summary>
        /// <value> </value>
        IList<IHierarchy> Hierarchies { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IHierarchicalCodelistMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets a stub reference of itself.
        ///     <p />
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <returns>
        ///     The <see cref="IHierarchicalCodelistObject" /> .
        /// </returns>
        /// <param name="actualLocation">
        ///     the Uri indicating where the full structure can be returned from
        /// </param>
        /// <param name="isServiceUrl">
        ///     if true this Uri will be present on the serviceURL attribute, otherwise it will be treated as a structureURL
        ///     attribute
        /// </param>
        new IHierarchicalCodelistObject GetStub(Uri actualLocation, bool isServiceUrl);
    }
}