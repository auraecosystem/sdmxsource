// -----------------------------------------------------------------------
// <copyright file="IAnnotableSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An Annotable Object is one which can hold annotations against it.
    /// </summary>
    public interface IAnnotableSuperObject : ISuperObject
    {
        /// <summary>
        ///     Gets a list of annotations that exist for this Annotable Object
        /// </summary>
        /// <value> </value>
        ISet<IAnnotationSuperObject> Annotations { get; }

        /// <summary>
        ///     Gets an annotations with the given title, this returns null if no annotation exists with
        ///     the given type
        /// </summary>
        /// <param name="title">
        ///     The title.
        /// </param>
        /// <returns>
        ///     The annotations with the given title, this returns null if no annotation exists with
        ///     the given type
        /// </returns>
        ISet<IAnnotationSuperObject> GetAnnotationByTitle(string title);

        /// <summary>
        ///     Gets an annotation with the given type, this returns null if no annotation exists with
        ///     the given type
        /// </summary>
        /// <param name="type">The type. </param>
        /// <returns>
        ///     The <see cref="IAnnotationSuperObject" /> .
        /// </returns>
        IAnnotationSuperObject GetAnnotationByType(string type);

        /// <summary>
        ///     Gets an annotations with the given url, this returns null if no annotation exists with
        ///     the given type
        /// </summary>
        /// <param name="url">
        ///     The url.
        /// </param>
        /// <returns>
        ///     The annotations with the given url, this returns null if no annotation exists with
        ///     the given type
        /// </returns>
        ISet<IAnnotationSuperObject> GetAnnotationByUrl(Uri url);

        /// <summary>
        ///     Gets a value indicating whether the annotations exist for this Annotable Object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasAnnotations();
    }
}