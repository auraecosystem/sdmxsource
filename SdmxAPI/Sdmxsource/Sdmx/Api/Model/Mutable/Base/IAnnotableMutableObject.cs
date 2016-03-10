// -----------------------------------------------------------------------
// <copyright file="IAnnotableMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The AnnotableMutableObject interface.
    /// </summary>
    public interface IAnnotableMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets the annotations.
        /// </summary>
        IList<IAnnotationMutableObject> Annotations { get; }

        /// <summary>
        ///     The add annotation.
        /// </summary>
        /// <param name="annotation">
        ///     The annotation.
        /// </param>
        void AddAnnotation(IAnnotationMutableObject annotation);

        /// <summary>
        /// Adds an annotation and returns it
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="type">The type</param>
        /// <param name="url">The URL</param>
        /// <returns>The annotation mutable object</returns>
        IAnnotationMutableObject AddAnnotation(string title, string type, string url);
    }
}