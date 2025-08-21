// -----------------------------------------------------------------------
// <copyright file="AnnotationMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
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
    ///     The annotation mutable core.
    /// </summary>
    [Serializable]
    public class AnnotationMutableCore : MutableCore, IAnnotationMutableObject
    {
        /// <summary>
        ///     The id.
        /// </summary>
        private string _id;

        /// <summary>
        ///     The textValue.
        /// </summary>
        private IList<ITextTypeWrapperMutableObject> _text = new List<ITextTypeWrapperMutableObject>();

        /// <summary>
        ///     The title.
        /// </summary>
        private string _title;

        /// <summary>
        ///     The type.
        /// </summary>
        private string _type;

        /// <summary>
        ///     The url.
        /// </summary>
        private Uri _uri;

        /// <summary>
        ///     The annotation urls
        /// </summary>
        private readonly IList<IAnnotationUrlMutableObject> _urls = new List<IAnnotationUrlMutableObject>();

        /// <summary>
        ///     The value
        /// </summary>
        private string _value;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableCore" /> class.
        /// </summary>
        public AnnotationMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Annotation))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableCore" /> class.
        /// </summary>
        /// <param name="annotation">
        ///     The annotation.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="annotation"/> is <see langword="null" />.</exception>
        public AnnotationMutableCore(IAnnotation annotation)
            : base(annotation)
        {
            if (annotation == null)
            {
                throw new ArgumentNullException("annotation");
            }

            this._id = annotation.Id;
            this._title = annotation.Title;
            this._type = annotation.Type;
            this._value = annotation.Value;
            if (annotation.Uri != null)
            {
                this._uri = annotation.Uri;
            }

            if (annotation.Text != null)
            {
                foreach (ITextTypeWrapper currentTextType in annotation.Text)
                {
                    this._text.Add(new TextTypeWrapperMutableCore(currentTextType));
                }
            }

            if (annotation.Urls != null)
            {
                foreach (IAnnotationURL currentUrl in annotation.Urls)
                {
                    this._urls.Add(new AnnotationUrlMutableCore(currentUrl));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationMutableCore" /> class.
        /// </summary>
        /// <param name="reader">
        ///     The reader.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> is <see langword="null" />.</exception>
        public AnnotationMutableCore(ISdmxReader reader)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Annotation))
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            this._id = reader.GetAttributeValue("id", false);

            reader.MoveNextElement();
            while (this.ProcessReader(reader))
            {
                reader.MoveNextElement();
            }
        }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        public virtual string Id
        {
            get
            {
                return this._id;
            }

            set
            {
                this._id = value;
            }
        }

        /// <summary>
        ///     Gets the textValue.
        /// </summary>
        public virtual IList<ITextTypeWrapperMutableObject> Text
        {
            get
            {
                return this._text;
            }
        }

        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        public virtual string Title
        {
            get
            {
                return this._title;
            }

            set
            {
                this._title = value;
            }
        }

        /// <summary>
        ///     Gets or sets the type.
        /// </summary>
        public virtual string Type
        {
            get
            {
                return this._type;
            }

            set
            {
                this._type = value;
            }
        }

        /// <summary>
        ///     Gets or sets the url.
        /// </summary>
        public virtual Uri Uri
        {
            get
            {
                return this._uri;
            }

            set
            {
                this._uri = value;
            }
        }

        /// <inheritdoc/>
        public virtual string Value
        {
            get => this._value;
            set => this._value = value;
        }

        /// <summary>
        /// Gets or sets the system id of the artefact where the annotation refers to.
        /// </summary>
        public virtual long SysId { get; set; }

        /// <summary>
        ///     Gets the URLs.
        /// </summary>
        public virtual IList<IAnnotationUrlMutableObject> Urls => this._urls;

        /// <inheritdoc/>
        public virtual void AddUrl(IAnnotationUrlMutableObject annotationUrl)
        {
            this._urls.Add(annotationUrl);
        }

        /// <inheritdoc/>
        public virtual void AddUrl(string locale, Uri uri)
        {
            this._urls.Add(new AnnotationUrlMutableCore(locale, uri.ToString()));
        }

        /// <summary>
        ///     The add textValue.
        /// </summary>
        /// <param name="textType">
        ///     The textValue 0.
        /// </param>
        public virtual void AddText(ITextTypeWrapperMutableObject textType)
        {
            if (this._text == null)
            {
                this._text = new List<ITextTypeWrapperMutableObject>();
            }

            this._text.Add(textType);
        }

        /// <summary>
        ///     The add textValue.
        /// </summary>
        /// <param name="locale">
        ///     The locale.
        /// </param>
        /// <param name="textValue">
        ///     The textValue 0.
        /// </param>
        public void AddText(string locale, string textValue)
        {
            ITextTypeWrapperMutableObject tt = new TextTypeWrapperMutableCore();
            tt.Locale = locale;
            tt.Value = textValue;
            this._text.Add(tt);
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
        protected internal bool ProcessReader(ISdmxReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            if (reader.CurrentElement.Equals("AnnotationType"))
            {
                this._type = reader.CurrentElementValue;
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationTitle"))
            {
                this._title = reader.CurrentElementValue;
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationText"))
            {
                this.AddText(reader.GetAttributeValue("lang", false), reader.CurrentElementValue);
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationURL"))
            {
                this._uri = new Uri(reader.CurrentElementValue);
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationValue"))
            {
                this._value = reader.CurrentElementValue;
                return true;
            }

            return false;
        }
    }
}