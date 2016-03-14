// -----------------------------------------------------------------------
// <copyright file="AnnotableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     AnnotableSuperObject class
    /// </summary>
    public abstract class AnnotableSuperObject : SuperObject, IAnnotableSuperObject
    {
        /// <summary>
        /// The annotation by type
        /// </summary>
        private readonly IDictionary<string, IAnnotationSuperObject> annotationByType =
            new Dictionary<string, IAnnotationSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableSuperObject" /> class.
        /// </summary>
        /// <param name="annotableType">Type of the annotable.</param>
        public AnnotableSuperObject(IAnnotableObject annotableType)
            : base(annotableType)
        {
            if (annotableType != null && annotableType.Annotations != null)
            {
                Annotations = new HashSet<IAnnotationSuperObject>();
                foreach (var item in annotableType.Annotations)
                {
                    var annotation = new AnnotationSuperObject(item);
                    Annotations.Add(annotation);
                    if (ObjectUtil.ValidString(annotation.Type))
                    {
                        // TODO FIXME
                        // it is possible for annotations to have the same type
                        // so the original line of code
                        // annotationByType.Add(annotation.Type, annotation);
                        // throws a  "An item with the same key has already been added."
                        // if there are annotations with the same type
                        annotationByType[annotation.Type] = annotation;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets a list of annotations that exist for this Annotable Object
        /// </summary>
        public ISet<IAnnotationSuperObject> Annotations { get; set; }

        /// <summary>
        /// Gets an annotations with the given title, this returns null if no annotation exists with
        /// the given type
        /// </summary>
        /// <param name="title">The title.</param>
        /// <returns>
        /// The annotations with the given title, this returns null if no annotation exists with
        /// the given type
        /// </returns>
        public ISet<IAnnotationSuperObject> GetAnnotationByTitle(string title)
        {
            ISet<IAnnotationSuperObject> returnSet = new HashSet<IAnnotationSuperObject>();
            if (HasAnnotations())
            {
                foreach (var annotation in Annotations)
                {
                    if (annotation.Title != null && annotation.Title.Equals(title))
                    {
                        returnSet.Add(annotation);
                    }
                }
            }

            return returnSet;
        }

        /// <summary>
        /// Gets an annotation with the given type, this returns null if no annotation exists with
        /// the given type
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>
        /// The <see cref="IAnnotationSuperObject" /> .
        /// </returns>
        public IAnnotationSuperObject GetAnnotationByType(string type)
        {
            return annotationByType[type];
        }

        /// <summary>
        /// Gets an annotations with the given url, this returns null if no annotation exists with
        /// the given type
        /// </summary>
        /// <param name="url">The url.</param>
        /// <returns>
        /// The annotations with the given url, this returns null if no annotation exists with
        /// the given type
        /// </returns>
        public ISet<IAnnotationSuperObject> GetAnnotationByUrl(Uri url)
        {
            ISet<IAnnotationSuperObject> returnSet = new HashSet<IAnnotationSuperObject>();
            if (HasAnnotations())
            {
                foreach (var annotation in
                    Annotations.Where(
                        annotation => annotation.Url != null && annotation.Url.ToString().Equals(url.ToString())))
                {
                    returnSet.Add(annotation);
                }
            }

            return returnSet;
        }

        /// <summary>
        /// Gets a value indicating whether the annotations exist for this Annotable Object
        /// </summary>
        /// <returns>
        /// The <see cref="bool" /> .
        /// </returns>
        public bool HasAnnotations()
        {
            return Annotations != null && Annotations.Count > 0;
        }
    }
}