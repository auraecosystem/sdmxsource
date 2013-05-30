// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISDMXObject.cs" company="EUROSTAT">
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
//   An SdmxObject represents any SDMX structural artefact or metadata structure artefact
//   <p />
//   All classes which inherit from SdmxObject are immutable, meaning they can not have any of their contents modified.
//   Any collections returned as a result of a method call will be copies of collections ensuring the immutability of the
//   SdmxObject is preserved.  This 'copy paradigm' is also true of composite objects returned, which are mutable, for example any object
//   of type 'java.util.Date' will be a copy of the underlying Date object contained in the SDXMObject.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     An SdmxObject represents any SDMX structural artefact or metadata structure artefact
    ///     <p />
    ///     All classes which inherit from SdmxObject are immutable, meaning they can not have any of their contents modified.
    ///     Any collections returned as a result of a method call will be copies of collections ensuring the immutability of the
    ///     SdmxObject is preserved.  This 'copy paradigm' is also true of composite objects returned, which are mutable, for example any object
    ///     of type <see cref="IList{T}"/> will be a copy of the underlying Date object contained in the SDXMObject.
    /// </summary>
    public interface ISdmxObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a set of composite Objects to this sdmxObject
        /// </summary>
        ISet<ISdmxObject> Composites { get; }

        /// <summary>
        ///     Gets a set of cross references that are made by this sdmxObject, or by any composite sdmxObject of this sdmxObject
        /// </summary>
        ISet<ICrossReference> CrossReferences { get; }

        /// <summary>
        ///     Gets the parent that this SdmxObject belongs to
        ///     <p />
        ///     If this is a Maintainable Object, then there will be no parent to return, so will return a value of null
        /// </summary>
        ISdmxObject Parent { get; }

        /// <summary>
        ///     Gets the structure type of this component.
        /// </summary>
        /// <value> </value>
        SdmxStructureType StructureType { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a value indicating whether the SdmxObject equals the given sdmxObject in every respect (except for the validTo property of a maintainable artefact, this is not taken into consideration)
        ///     <p/>
        ///     This method calls deepEquals on any SdmxObject composites.
        /// </summary>
        /// <param name="sdmxObject">
        /// The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties);

        /// <summary>
        /// Gets any composites of this SdmxObject of the given type
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <typeparam name="T">
        /// Generic type parameter 
        /// </typeparam>
        /// <returns>
        /// The <see cref="ISet{T}"/>.
        /// </returns>
        ISet<T> GetComposites<T>(Type type);

        /// <summary>
        /// Visits all items up the parent hierarchy to return the first occurrence of parent of the given type that this SdmxObject belongs to
        ///     <p/>
        ///     If a parent of the given type does not exist in the hierarchy, null will be returned
        /// </summary>
        /// <typeparam name="T">
        /// Generic type parameter. 
        /// </typeparam>
        /// <param name="includeThisInSearch">
        /// if true then this type will be first checked to see if it is of the given type 
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        T GetParent<T>(bool includeThisInSearch) where T : class;

        #endregion
    }
}