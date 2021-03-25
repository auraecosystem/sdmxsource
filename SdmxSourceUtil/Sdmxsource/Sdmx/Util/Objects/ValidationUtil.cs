// -----------------------------------------------------------------------
// <copyright file="ValidationUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    #region Using directives

    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The validation util.
    /// </summary>
    public static class ValidationUtil
    {
        /// <summary>
        ///     The _id pattern.
        /// </summary>
        private static readonly Regex _idPattern = new Regex(
            "^([A-Z]|[a-z])+([A-Z]|[a-z]|\\\\|\\*|@|[0-9]|_|\\$|\\-)*$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The _id pattern int allowed.
        /// </summary>
        private static readonly Regex _idPatternIntAllowed = new Regex(
            "^([A-Z]|[a-z]|\\\\|\\*|@|[0-9]|_|\\$|\\-)*$", 
            RegexOptions.Compiled);

        /// <summary>
        ///     The clean and validate id.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException
        /// </exception>
        public static string CleanAndValidateId(string id, bool startWithIntAllowed)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            string trimedId = id.Trim();
            Regex idPattern;

            if (startWithIntAllowed)
            {
                idPattern = _idPatternIntAllowed;
            }
            else
            {
                idPattern = _idPattern;
            }

            if (!idPattern.IsMatch(trimedId))
            {
                if (startWithIntAllowed)
                {
                    throw new SdmxSemmanticException(ExceptionCode.StructureInvalidId, trimedId);
                }

                throw new SdmxSemmanticException(ExceptionCode.StructureInvalidIdStartAlpha, trimedId);
            }

            return trimedId;
        }

        /// <summary>
        ///     Validates that the locale in the text type is unique
        /// </summary>
        /// <param name="textTypes">
        ///     List of text types
        /// </param>
        /// <param name="validPatternStr">
        ///     The valid Pattern Str.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException
        /// </exception>
        public static void ValidateTextType(IList<ITextTypeWrapper> textTypes, string validPatternStr)
        {
            Regex regex = null;

            if (!string.IsNullOrWhiteSpace(validPatternStr))
            {
                regex = new Regex(validPatternStr, RegexOptions.Compiled);
            }

            ISet<string> languages = new HashSet<string>();
            if (textTypes != null)
            {
                foreach (ITextTypeWrapper currentTextType in textTypes)
                {
                    if (regex != null)
                    {
                        if (!regex.IsMatch(currentTextType.Value))
                        {
                            throw new SdmxSemmanticException(
                                currentTextType.Value + " invalid with respect to allowed string : " + validPatternStr);
                        }
                    }

                    if (languages.Contains(currentTextType.Locale))
                    {
                        throw new SdmxSemmanticException(ExceptionCode.DuplicateLanguage, currentTextType.Locale);
                    }

                    languages.Add(currentTextType.Locale);
                }
            }
        }

        /// <summary>
        /// Cleans the partyId.
        /// </summary>
        /// <param name="partyId">The partyId.</param>
        /// <returns>The cleaned partyId.</returns>
        public static string CleanPartyId(string partyId)
        {
            return Regex.Replace(partyId, @"[^A-Za-z0-9_@$-]", "_");
        }
    }
}