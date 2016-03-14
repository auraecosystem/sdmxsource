// -----------------------------------------------------------------------
// <copyright file="AnnotableMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The annotable mutable core.
    /// </summary>
    [Serializable]
    public abstract class AnnotableMutableCore : MutableCore, IAnnotableMutableObject
    {
        /// <summary>
        ///     The annotations.
        /// </summary>
        private IList<IAnnotationMutableObject> _annotations;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableMutableCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        protected AnnotableMutableCore(SdmxStructureType structureType)
            : base(structureType)
        {
            this._annotations = new List<IAnnotationMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        protected AnnotableMutableCore(IAnnotableObject objTarget)
            : base(objTarget)
        {
            this._annotations = new List<IAnnotationMutableObject>();
            if (objTarget.Annotations != null)
            {
                foreach (IAnnotation annotation in objTarget.Annotations)
                {
                    this._annotations.Add(new AnnotationMutableCore(annotation));
                }
            }
        }

        /// <summary>
        ///     Gets the annotations.
        /// </summary>
        public virtual IList<IAnnotationMutableObject> Annotations
        {
            get
            {
                return this._annotations;
            }
        }

        /// <summary>
        ///     The add annotation.
        /// </summary>
        /// <param name="annotation">
        ///     The annotation.
        /// </param>
        public virtual void AddAnnotation(IAnnotationMutableObject annotation)
        {
            if (annotation == null)
            {
                _annotations = new List<IAnnotationMutableObject>();
            }

            this._annotations.Add(annotation);
        }

        /// <summary>
        /// Adds an annotation and returns it
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="type">The type</param>
        /// <param name="url">The URL</param>
        /// <returns>
        /// The annotation mutable object
        /// </returns>
        public IAnnotationMutableObject AddAnnotation(string title, string type, string url)
        {
            IAnnotationMutableObject mutable = new AnnotationMutableCore();
            mutable.Title = title;
            mutable.Type = type;
            mutable.Uri = new Uri(url);
            AddAnnotation(mutable);
            return mutable;
        }

        /// <summary>
        ///     The process reader.
        /// </summary>
        /// <param name="reader">
        ///     The reader.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        protected internal virtual bool ProcessReader(ISdmxReader reader)
        {
            if (reader.CurrentElement.Equals("Annotations"))
            {
                reader.MoveNextElement();
                while (reader.CurrentElement.Equals("Annotation"))
                {
                    this.AddAnnotation(new AnnotationMutableCore(reader));
                }
            }

            return false;
        }
    }
}