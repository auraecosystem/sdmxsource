// -----------------------------------------------------------------------
// <copyright file="TextTypeWrapperMutableCore.cs" company="EUROSTAT">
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
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///     The text type wrapper mutable core.
    /// It also implements the immutable <see cref="ITextTypeWrapper"/> for performance reasons
    /// </summary>
    [Serializable]
    public class TextTypeWrapperMutableCore : MutableCore, ITextTypeWrapperMutableObject, ITextTypeWrapper
    {
        /// <summary>
        ///     The locale.
        /// </summary>
        private string _locale;

        /// <summary>
        /// The default locale
        /// </summary>
        private static readonly string _defaultLocale = CultureInfo.CreateSpecificCulture("en").TwoLetterISOLanguageName;

        /// <summary>
        ///     The valueren.
        /// </summary>
        private string _valueren;

        private ISdmxObject _parent;
        [NonSerialized]
        private string _iso639Language = null;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        public TextTypeWrapperMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TextType))
        {
        }
        /// <summary>
        ///  Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        /// <param name="textType"></param>
        /// <param name="parent"></param>
        public TextTypeWrapperMutableCore(ITextTypeWrapper textType, IMutableObject parent):base(textType,parent)
        {
            _locale = textType.Locale;
            this._valueren = textType.Value;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        /// <param name="locale">The locale.</param>
        /// <param name="value">The value.</param>
        public TextTypeWrapperMutableCore(string locale, string value)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TextType))
        {
            this._locale = locale;
            this._valueren = value;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextTypeWrapperMutableCore" /> class.
        /// </summary>
        /// <param name="textType">
        ///     The text type.
        /// </param>
        public TextTypeWrapperMutableCore(ITextTypeWrapper textType)
            : base(textType)
        {
            this._locale = textType.Locale;
            this._valueren = textType.Value;
        }

        /// <summary>
        ///     Gets or sets the locale.
        /// </summary>
        public virtual string Locale
        {
            get
            {
                return this._locale;
            }

            set
            {
                this._locale = value;
            }
        }

        /// <summary>
        ///     Gets or sets the value.
        /// </summary>
        public virtual string Value
        {
            get
            {
                return this._valueren;
            }

            set
            {
                this._valueren = value;
            }
        }

        bool ITextTypeWrapper.Html => false;

        string ITextTypeWrapper.ISO639Language
        {
            get
            {
                if (_iso639Language == null)
                {
                    _iso639Language = new CultureInfo(_locale).TwoLetterISOLanguageName;
                }
                return _iso639Language;
            }
        }

        ISet<ISdmxObject> ISdmxObject.Composites => System.Collections.Immutable.ImmutableHashSet<ISdmxObject>.Empty;

        ISet<ICrossReference> ISdmxObject.CrossReferences => System.Collections.Immutable.ImmutableHashSet<ICrossReference>.Empty;

        IList<ICrossReference> ISdmxObject.AllCrossReferences => Array.Empty<ICrossReference>();

        ISdmxObject ISdmxObject.Parent => _parent;

        string ISdmxObject.BeanKey => null;

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(this._locale))
            {
                // Default to english
                this._locale = _defaultLocale;
            }
            else 
            {
                if (_locale.Length > 4)
                {
                    // Java workaround
                    this._locale = this._locale.Replace("_", "-");
                }

                if (!LocaleConstants.ValidLocaleSet.Contains(this._locale))
                {
                    throw new SdmxSemmanticException("Illegal Locale: " + this._locale);
                }
            }

            if (string.IsNullOrWhiteSpace(this._valueren))
            {
                throw new SdmxSemmanticException("Text Type can not have an empty string value");
            }
            _valueren = _valueren.Trim();
        }

        /// <summary>
        ///  Get a new Instance of the object
        /// </summary>
        /// <param name="locale"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static TextTypeWrapperMutableCore GetInstance(string locale, string value)
        {
            return new TextTypeWrapperMutableCore(locale, value);
        }

        bool ISdmxObject.DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            return ((ISdmxObject)this).DeepEquals(sdmxObject, includeFinalProperties, null);
        }

        bool ISdmxObject.DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport report)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (ReferenceEquals(this, sdmxObject))
            {
                return true;   
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (ITextTypeWrapper)sdmxObject;
                if (!string.Equals(this._locale, that.Locale, StringComparison.OrdinalIgnoreCase))
                {
                    report?.AddDiff(this, "Locale", this._locale, that.Locale);
                    return false;
                }

                if (!string.Equals(this._valueren, that.Value, StringComparison.Ordinal))
                {
                    report?.AddDiff(this, "Value", this._valueren, that.Value);
                    return false;
                }

                return true;
            }

            return false;
        }

        ISet<T> ISdmxObject.GetComposites<T>(Type type)
        {
            return new HashSet<T>();
        }

        T ISdmxObject.GetParent<T>(bool includeThisInSearch)
        {
            Type type = typeof(T);
            if (this._parent != null)
            {
                if (type.IsInstanceOfType(this._parent))
                {
                    var returnObj = (T)this._parent;
                    return returnObj;
                }

                return this._parent.GetParent<T>(false);
            }

            if (includeThisInSearch)
            {
                if (type.IsInstanceOfType(this))
                {
                    return this as T;
                }
            }

            return null; // $$$default(T)/* was: null */;
        }

        IReadOnlyList<string> ISdmxObject.GetSupportedLanguages()
        {
            return Array.Empty<string>();
        }

        /// <summary>
        /// Create an immutable instance of the same same class for performance reasons
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        public ITextTypeWrapper CreateImmutable(ISdmxObject parent)
        {
            this._parent = parent;
            Validate();
            return this;
        }
        /// <summary>
        /// Override to print locale and value
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return _locale + " : " + _valueren;
        }

    }
}