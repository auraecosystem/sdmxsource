// -----------------------------------------------------------------------
// <copyright file="NameableMutableCore.cs" company="EUROSTAT">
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
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util.Attributes;

    /// <summary>
    ///     The nameable mutable core.
    /// </summary>
    [Serializable]
    public abstract class NameableMutableCore : IdentifiableMutableCore, INameableMutableObject
    {
        /// <summary>
        ///     The _description.
        /// </summary>
        private IList<ITextTypeWrapperMutableObject> _descriptions = new List<ITextTypeWrapperMutableObject>();

        /// <summary>
        ///     The _name.
        /// </summary>
        private IList<ITextTypeWrapperMutableObject> _names = new List<ITextTypeWrapperMutableObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableMutableCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        protected NameableMutableCore(SdmxStructureType structureType)
            : base(structureType)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        protected NameableMutableCore([ValidatedNotNull]INameableObject objTarget)
            : base(objTarget)
        {
            if (objTarget.Name != null)
            {
                foreach (ITextTypeWrapper currentTextType in objTarget.Names)
                {
                    this._names.Add(new TextTypeWrapperMutableCore(currentTextType));
                }
            }

            if (objTarget.Description != null)
            {
                foreach (ITextTypeWrapper currentTextType0 in objTarget.Descriptions)
                {
                    this._descriptions.Add(new TextTypeWrapperMutableCore(currentTextType0));
                }
            }
        }

        /// <summary>
        ///     Gets the description.
        /// </summary>
        public virtual IList<ITextTypeWrapperMutableObject> Descriptions
        {
            get
            {
                return this._descriptions;
            }
        }

        /// <summary>
        ///     Gets the name.
        /// </summary>
        public virtual IList<ITextTypeWrapperMutableObject> Names
        {
            get
            {
                return this._names;
            }
        }

        /// <summary>
        ///     The add description.
        /// </summary>
        /// <param name="locale">
        ///     The locale.
        /// </param>
        /// <param name="name">
        ///     The name 0.
        /// </param>
        public virtual void AddDescription(string locale, string name)
        {
            foreach (ITextTypeWrapperMutableObject textType in this._descriptions)
            {
                if (textType.Locale.Equals(locale))
                {
                    textType.Value = name;
                    return;
                }
            }

            ITextTypeWrapperMutableObject tt = new TextTypeWrapperMutableCore();
            tt.Locale = locale;
            tt.Value = name;
            this._descriptions.Add(tt);
        }

        /// <summary>
        ///     The add name.
        /// </summary>
        /// <param name="locale">
        ///     The locale.
        /// </param>
        /// <param name="name">
        ///     The name 0.
        /// </param>
        public virtual void AddName(string locale, string name)
        {
            foreach (ITextTypeWrapperMutableObject textType in this._names)
            {
                if (textType.Locale.Equals(locale))
                {
                    textType.Value = name;
                    return;
                }
            }

            ITextTypeWrapperMutableObject tt = new TextTypeWrapperMutableCore();
            tt.Locale = locale;
            tt.Value = name;
            this._names.Add(tt);
        }

        /// <summary>
        ///     The get name.
        /// </summary>
        /// <param name="defaultIfNull">
        ///     The default if null.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        public virtual string GetName(bool defaultIfNull)
        {
            // HACK This does not work properly
            foreach (ITextTypeWrapperMutableObject mutable in this._names)
            {
                return mutable.Value;
            }

            return null;
        }
        private Func<ITextTypeWrapperMutableObject, bool> GetLocaleFromStream(string locale)
        {
            string localeStr = locale != null ? locale.Trim() : null;
            return streamValue => !streamValue.Locale.Equals(localeStr);
        }


        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="locale"></param>
        public void RemoveDescription(string locale)
        {
            if (_descriptions == null)
            {
                return;
            }
            var predicate = GetLocaleFromStream(locale);
            this._descriptions = _descriptions.Where(predicate).ToList();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="locale"></param>
        public void RemoveName(string locale)
        {
            if (_names == null)
            {
                return;
            }
            var predicate = GetLocaleFromStream(locale);
            this._names = _names.Where(predicate).ToList();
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
        protected internal bool ProcessReaderNameable([ValidatedNotNull]ISdmxReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }

            if (this.ProcessReaderAnnotable(reader))
            {
                return true;
            }

            if (reader.CurrentElement.Equals("Name"))
            {
                string lang = reader.GetAttributeValue("lang", false);
                this.AddName(lang, reader.CurrentElementValue);
                return true;
            }

            if (reader.CurrentElement.Equals("Description"))
            {
                string lang0 = reader.GetAttributeValue("lang", false);
                this.AddDescription(lang0, reader.CurrentElementValue);
                return true;
            }

            return false;
        }
    }
}