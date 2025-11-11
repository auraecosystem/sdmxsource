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
using System;
using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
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

            _id = annotation.Id;
            _title = annotation.Title;
            _type = annotation.Type;
            _value = annotation.Value;
            if (annotation.Uri != null)
            {
                _uri = annotation.Uri;
            }

            if (annotation.Text != null)
            {
                foreach (ITextTypeWrapper currentTextType in annotation.Text)
                {
                    _text.Add(new TextTypeWrapperMutableCore(currentTextType));
                }
            }

            if (annotation.Urls != null)
            {
                foreach (IAnnotationURL currentUrl in annotation.Urls)
                {
                    _urls.Add(new AnnotationUrlMutableCore(currentUrl));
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

            _id = reader.GetAttributeValue("id", false);

            reader.MoveNextElement();
            while (ProcessReader(reader))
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
                return _id;
            }

            set
            {
                _id = value;
            }
        }

        /// <summary>
        ///     Gets the textValue.
        /// </summary>
        public virtual IList<ITextTypeWrapperMutableObject> Text
        {
            get
            {
                return _text;
            }
        }

        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        public virtual string Title
        {
            get
            {
                return _title;
            }

            set
            {
                _title = value;
            }
        }

        /// <summary>
        ///     Gets or sets the type.
        /// </summary>
        public virtual string Type
        {
            get
            {
                return _type;
            }

            set
            {
                _type = value;
            }
        }

        /// <summary>
        ///     Gets or sets the url.
        /// </summary>
        public virtual Uri Uri
        {
            get
            {
                return _uri;
            }

            set
            {
                _uri = value;
            }
        }

        /// <inheritdoc/>
        public virtual string Value
        {
            get => _value;
            set => _value = value;
        }

        /// <summary>
        /// Gets or sets the system id of the artefact where the annotation refers to.
        /// </summary>
        public virtual long SysId { get; set; }

        /// <summary>
        ///     Gets the URLs.
        /// </summary>
        public virtual IList<IAnnotationUrlMutableObject> Urls => _urls;

        /// <inheritdoc/>
        public virtual void AddUrl(IAnnotationUrlMutableObject annotationUrl)
        {
            _urls.Add(annotationUrl);
        }

        /// <inheritdoc/>
        public virtual void AddUrl(string locale, Uri uri)
        {
            _urls.Add(new AnnotationUrlMutableCore(locale, uri.ToString()));
        }

        /// <summary>
        ///     The add textValue.
        /// </summary>
        /// <param name="textType">
        ///     The textValue 0.
        /// </param>
        public virtual void AddText(ITextTypeWrapperMutableObject textType)
        {
            if (_text == null)
            {
                _text = new List<ITextTypeWrapperMutableObject>();
            }

            _text.Add(textType);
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
            _text.Add(tt);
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
                _type = reader.CurrentElementValue;
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationTitle"))
            {
                _title = reader.CurrentElementValue;
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationText"))
            {
                AddText(reader.GetAttributeValue("lang", false), reader.CurrentElementValue);
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationURL"))
            {
                _uri = new Uri(reader.CurrentElementValue);
                return true;
            }

            if (reader.CurrentElement.Equals("AnnotationValue"))
            {
                _value = reader.CurrentElementValue;
                return true;
            }

            return false;
        }
    }
}