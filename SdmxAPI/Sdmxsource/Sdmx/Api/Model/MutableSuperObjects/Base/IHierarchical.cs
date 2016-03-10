// -----------------------------------------------------------------------
// <copyright file="IHierarchical.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     A IHierarchical object is one which can contain a single hierarchy of objects,
    ///     the type of which is defined by generics.
    /// </summary>
    /// <typeparam name="T">
    ///     - the type of object in the hierarchy
    /// </typeparam>
    public interface IHierarchical<T>
    {
        /// <summary>
        ///     Gets any children of this object.  If there are no children
        ///     then a <c>null</c> will be returned.
        /// </summary>
        /// <value> child categories </value>
        IList<T> Children { get; }

        /// <summary>
        ///     Gets the parent Object of this object, a null object reference will be
        ///     returned if there is no parent
        /// </summary>
        /// <value> </value>
        T Parent { get; }

        /// <summary>
        ///     Gets <c>true</c> if this Object contains children,
        ///     if this is the case the method call <c>getChildren()</c> is
        ///     guaranteed to return a Set with length greater then 0.
        /// </summary>
        /// <returns> true if this IHierarchical Object contains children </returns>
        bool HasChildren();

        /// <summary>
        ///     Gets <c>true</c> if this Object has a parent, false otherwise.
        /// </summary>
        /// <returns> true if this Object has a parent </returns>
        bool HasParent();
    }
}