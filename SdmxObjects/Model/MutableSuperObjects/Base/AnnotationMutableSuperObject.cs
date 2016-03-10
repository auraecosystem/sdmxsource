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
    ///     AnnotationMutableSuperObject
    /// </summary>
    public class AnnotationMutableSuperObject : IAnnotationMutableSuperObject
    {
        private List<ITextTypeWrapperMutableObject> texts;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotationSuperObject annotation)
        {
            Title = annotation.Title;
            if (annotation.Url != null)
            {
                Url = annotation.Url;
            }

            Type = annotation.Type;

            // HACK This is a hack
            // 		if(annotation.getTexts() != null) {
            // 			for (TextTypeWrapper currentTextType : annotation.getTexts()) {
            // 				this.texts.add(new TextTypeWrapperMutableBeanImpl(currentTextType));
            // 			}
            // 		}
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotation annotation)
        {
            Title = annotation.Title;
            if (annotation.Uri != null)
            {
                Url = annotation.Uri;
            }

            Type = annotation.Type;
            if (annotation.Text != null)
            {
                Texts = new List<ITextTypeWrapperMutableObject>();
                foreach (var text in annotation.Text)
                {
                    Texts.Add(new TextTypeWrapperMutableCore(text));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableSuperObject" /> class.
        /// </summary>
        public AnnotationMutableSuperObject()
        {
        }

        public IList<ITextTypeWrapperMutableObject> Texts { get; private set; }

        public string Title { get; private set; }

        public string Type { get; private set; }

        public Uri Url { get; private set; }
    }
}