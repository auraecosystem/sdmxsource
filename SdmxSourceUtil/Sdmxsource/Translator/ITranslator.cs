// -----------------------------------------------------------------------
// <copyright file="ITranslator.cs" company="EUROSTAT">
//   Date Created : 2016-07-01
//   Copyright (c) 2012, 2016 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtil.
// 
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Translator
{
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// Translator interface.
    /// </summary>
    public interface ITranslator
    {
        /// <summary>
        /// Gets the selected language.
        /// </summary>
        CultureInfo SelectedLanguage { get; }

        /// <summary>
        /// Getst the selected languages.
        /// </summary>
        IEnumerable<string> SelectedLanguages { get; }

        /// <summary>
        /// Gets the list of preferred languages provided to the translator
        /// </summary>
        IReadOnlyList<CultureInfo> PreferredLanguages
        {
            get;
        }

        /// <summary>
        /// Gets the list of languages actually used by the translator when matching localisations
        /// </summary>
        IReadOnlyList<string> UsedLanguages
        {
            get; 
        }

        /// <summary>
        /// Gets the default language.
        /// </summary>
        CultureInfo DefaultLanguage { get; }

        /// <summary>
        /// Gets the translation using the selected or default language.
        /// </summary>
        /// <param name="textTypeWrapperList">
        /// The textTypeWrapper list.
        /// </param>
        /// <returns>
        /// The translation.
        /// </returns>
        string GetTranslation(IList<ITextTypeWrapper> textTypeWrapperList);

        /// <summary>
        /// Get the translation using the preferred languages or the default language
        /// </summary>
        /// <param name="translationDictionary"></param>
        /// <param name="provideAtLeastOneItem"></param>
        /// <returns></returns>
        IList<KeyValuePair<string, string>> GetSelectedTextInPreferredLanguages(IDictionary<CultureInfo, string> translationDictionary, bool provideAtLeastOneItem = false);

        /// <summary>
        /// Get the translation using the preferred languages or the default language
        /// </summary>
        /// <param name="textTypeWrapperList"></param>
        /// <param name="provideAtLeastOneItem"></param>
        /// <returns></returns>
        IList<ITextTypeWrapper> GetSelectedTextInPreferredLanguages(IList<ITextTypeWrapper> textTypeWrapperList, bool provideAtLeastOneItem = false);

        /// <summary>
        /// Gets the translation using the selected or default language.
        /// </summary>
        /// <param name="translationDictionary">
        /// The translation dictionary.
        /// </param>
        /// <returns>
        /// The translation.
        /// </returns>
        string GetTranslation(IDictionary<CultureInfo, string> translationDictionary);

        /// <summary>
        /// Get the Text in the seleted lang
        /// </summary>
        /// <param name="textTypeWrapperList"></param>
        /// <returns></returns>
        ITextTypeWrapper GetSelectedText(IList<ITextTypeWrapper> textTypeWrapperList);

        /// <summary>
        /// Get the Text in the seleted lang
        /// </summary>
        /// <param name="translationDictionary"></param>
        /// <returns></returns>
        KeyValuePair<string, string> GetSelectedText(IDictionary<CultureInfo, string> translationDictionary);
    }
}