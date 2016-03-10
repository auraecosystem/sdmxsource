// -----------------------------------------------------------------------
// <copyright file="ICategorySchemeObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Category Scheme
    /// </summary>
    public interface ICategorySchemeObject : IItemSchemeObject<ICategoryObject>
    {
        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new ICategorySchemeMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets the category with the given id, additional ids are used to represent the categories parents if it is in a
        ///     hierarchy.
        ///     <p />
        ///     Gets null if the category can not be found with the given id
        /// </summary>
        /// <param name="id">
        ///     Category id array
        /// </param>
        /// <returns>
        ///     The <see cref="ICategoryObject" /> .
        /// </returns>
        ICategoryObject GetCategory(params string[] id);

        /// <summary>
        ///     Gets a stub reference of itself.
        ///     <p />
        ///     A stub @object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual Location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is Service Uri.
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorySchemeObject" /> .
        /// </returns>
        new ICategorySchemeObject GetStub(Uri actualLocation, bool isServiceUrl);
    }
}