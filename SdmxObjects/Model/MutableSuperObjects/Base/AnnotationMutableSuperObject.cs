// -----------------------------------------------------------------------
// <copyright file="AnnotationMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     Annotation Mutable Super Object class
    /// </summary>
    public class AnnotationMutableSuperObject : IAnnotationMutableSuperObject
    {
        /// <summary>
        /// The texts
        /// </summary>
        private List<ITextTypeWrapperMutableObject> texts;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotationSuperObject annotation)
        {
            this.Title = annotation.Title;
            if (annotation.Url != null)
            {
                this.Url = annotation.Url;
            }

            this.Type = annotation.Type;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotation annotation)
        {
            this.Title = annotation.Title;
            if (annotation.Uri != null)
            {
                this.Url = annotation.Uri;
            }

            this.Type = annotation.Type;
            if (annotation.Text != null)
            {
                this.Texts = new List<ITextTypeWrapperMutableObject>();
                foreach (var text in annotation.Text)
                {
                    this.Texts.Add(new TextTypeWrapperMutableCore(text));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        public AnnotationMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the texts.
        /// </summary>
        public IList<ITextTypeWrapperMutableObject> Texts { get; private set; }

        /// <summary>
        /// Gets the title of the annotation
        /// </summary>
        public string Title { get; private set; }

        /// <summary>
        /// Gets the type of the annotation
        /// </summary>
        public string Type { get; private set; }

        /// <summary>
        /// Gets the Uri of the annotation
        /// </summary>
        public Uri Url { get; private set; }
    }
}