// -----------------------------------------------------------------------
// <copyright file="TextTypeUtil.cs" company="EUROSTAT">
//   Date Created : 2024-04-23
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Io;
    using TextType = Org.Sdmxsource.Sdmx.Api.Constants.TextType;

    /// <summary>
    ///     The text type util.
    /// </summary>
    public static class TextTypeUtil
    {
        public static readonly string _localeFilter = "restrict-locale";

        /// <summary>
        ///  Gets the locale on the ThreadLocal for the user, this locale will be used as a way to filter out other locales when writing structures
        /// </summary>
        public static ITextTypeWrapper LocaleFilter => (ITextTypeWrapper)ThreadLocalUtil.RetrieveFromThread(_localeFilter);

        /// <summary>
        ///  Returns true if there is a locale filter set
        /// </summary>
        public static bool HasLocaleFilter => ThreadLocalUtil.Contains(_localeFilter);

        /// <summary>
        ///     The get default locale.
        /// </summary>
        /// <param name="textTypes">
        ///     The text types.
        /// </param>
        /// <returns>
        ///     The <see cref="ITextTypeWrapper" /> .
        /// </returns>
        public static ITextTypeWrapper GetDefaultLocale(IList<ITextTypeWrapper> textTypes)
        {
            // FUNC This only returns the first locale
            if (ObjectUtil.ValidCollection(textTypes))
            {
                string twoLetterIsoLanguageName = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
                ITextTypeWrapper firstLocale = null;
                foreach (ITextTypeWrapper tt in textTypes)
                {
                    if (firstLocale == null || "en".Equals(tt.Locale))
                    {
                        firstLocale = tt;
                    }

                    if (twoLetterIsoLanguageName.Equals(tt.Locale))
                    {
                        return tt;
                    }
                }

                return firstLocale;
            }

            return null;
        }

        /// <summary>
        ///    Returns the same input list unless the ThreadLocal contains a restriction on the locale, in which case the list is filtered
        ///    to return only the text with the given locale, or if no text with the specified locale exists, then the list will use whatever
        ///    the next best default is, based on the method getDefaultLocale.
        /// </summary>
        /// <param name="tt"></param>
        /// <returns></returns>
        public static List<ITextTypeWrapper> OptionalFilterOnTextType(List<ITextTypeWrapper> tt)
        {
            if (HasLocaleFilter)
            {
                string langFilter = LocaleFilter.Locale;
                List<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();
                foreach (var currentTT in tt)
                {
                    if (!string.IsNullOrEmpty(langFilter) && langFilter.Equals(currentTT.ISO639Language))
                    {
                        returnList.Add(currentTT);
                        return returnList;
                    }
                }
                ITextTypeWrapper defaultTT = GetDefaultLocale(tt);
                if (defaultTT != null)
                {
                    returnList.Add(defaultTT);
                }
                return returnList;
            }
            return tt;
        }

        /// <summary>
        ///     The get text type.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        /// <returns>
        ///     The <see cref="Api.Constants.TextType" /> .
        /// </returns>
        /// ///
        /// <exception cref="SdmxNotImplementedException">
        ///     <paramref name="type"/> is not supported.
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "This is OK. Big switch statement")]
        public static TextType GetTextType(string type)
        {
            if (type == null)
            {
                return default(TextType);
            }

            switch (type)
            {
                case DataTypeConstants.Alpha:
                    return TextType.GetFromEnum(TextEnumType.Alpha);
                case DataTypeConstants.AlphaNumeric:
                    return TextType.GetFromEnum(TextEnumType.Alphanumeric);
                case DataTypeConstants.BasicTimePeriod:
                    return TextType.GetFromEnum(TextEnumType.BasicTimePeriod);
                case DataTypeConstants.BigInteger:
                    return TextType.GetFromEnum(TextEnumType.BigInteger);
                case DataTypeConstants.Boolean:
                    return TextType.GetFromEnum(TextEnumType.Boolean);
                case DataTypeConstants.Count:
                    return TextType.GetFromEnum(TextEnumType.Count);
                case DataTypeConstants.DataSetReference:
                    return TextType.GetFromEnum(TextEnumType.DataSetReference);
                case DataTypeConstants.DateTime:
                    return TextType.GetFromEnum(TextEnumType.DateTime);
                case DataTypeConstants.Day:
                    return TextType.GetFromEnum(TextEnumType.Day);
                case DataTypeConstants.Decimal:
                    return TextType.GetFromEnum(TextEnumType.Decimal);
                case DataTypeConstants.Double:
                    return TextType.GetFromEnum(TextEnumType.Double);
                case DataTypeConstants.Duration:
                    return TextType.GetFromEnum(TextEnumType.Duration);
                case DataTypeConstants.ExclusiveValueRange:
                    return TextType.GetFromEnum(TextEnumType.ExclusiveValueRange);
                case DataTypeConstants.Float:
                    return TextType.GetFromEnum(TextEnumType.Float);
                case DataTypeConstants.GregorianDay:
                    return TextType.GetFromEnum(TextEnumType.GregorianDay);
                case DataTypeConstants.GregorianTimePeriod:
                    return TextType.GetFromEnum(TextEnumType.GregorianTimePeriod);
                case DataTypeConstants.GregorianYear:
                    return TextType.GetFromEnum(TextEnumType.GregorianYear);
                case DataTypeConstants.GregorianYearMonth:
                    return TextType.GetFromEnum(TextEnumType.GregorianYearMonth);
                case DataTypeConstants.IdentifiableReference:
                    return TextType.GetFromEnum(TextEnumType.IdentifiableReference);
                case DataTypeConstants.InclusiveValueRange:
                    return TextType.GetFromEnum(TextEnumType.InclusiveValueRange);
                case DataTypeConstants.Incremental:
                    return TextType.GetFromEnum(TextEnumType.Incremental);
                case DataTypeConstants.Integer:
                    return TextType.GetFromEnum(TextEnumType.Integer);
                case DataTypeConstants.KeyValues:
                    return TextType.GetFromEnum(TextEnumType.KeyValues);
                case DataTypeConstants.Long:
                    return TextType.GetFromEnum(TextEnumType.Long);
                case DataTypeConstants.Month:
                    return TextType.GetFromEnum(TextEnumType.Month);
                case DataTypeConstants.MonthDay:
                    return TextType.GetFromEnum(TextEnumType.MonthDay);
                case DataTypeConstants.Numeric:
                    return TextType.GetFromEnum(TextEnumType.Numeric);
                case DataTypeConstants.ObservationalTimePeriod:
                    return TextType.GetFromEnum(TextEnumType.ObservationalTimePeriod);
                case DataTypeConstants.ReportingDay:
                    return TextType.GetFromEnum(TextEnumType.ReportingDay);
                case DataTypeConstants.ReportingMonth:
                    return TextType.GetFromEnum(TextEnumType.ReportingMonth);
                case DataTypeConstants.ReportingQuarter:
                    return TextType.GetFromEnum(TextEnumType.ReportingQuarter);
                case DataTypeConstants.ReportingSemester:
                    return TextType.GetFromEnum(TextEnumType.ReportingSemester);
                case DataTypeConstants.ReportingTimePeriod:
                    return TextType.GetFromEnum(TextEnumType.ReportingTimePeriod);
                case DataTypeConstants.ReportingTrimester:
                    return TextType.GetFromEnum(TextEnumType.ReportingTrimester);
                case DataTypeConstants.ReportingWeek:
                    return TextType.GetFromEnum(TextEnumType.ReportingWeek);
                case DataTypeConstants.ReportingYear:
                    return TextType.GetFromEnum(TextEnumType.ReportingYear);
                case DataTypeConstants.Short:
                    return TextType.GetFromEnum(TextEnumType.Short);
                case DataTypeConstants.StandardTimePeriod:
                    return TextType.GetFromEnum(TextEnumType.StandardTimePeriod);
                case DataTypeConstants.String:
                    return TextType.GetFromEnum(TextEnumType.String);
                case DataTypeConstants.Time:
                    return TextType.GetFromEnum(TextEnumType.Time);
                case DataTypeConstants.TimeRange:
                    return TextType.GetFromEnum(TextEnumType.TimesRange);
                case DataTypeConstants.URI:
                    return TextType.GetFromEnum(TextEnumType.Uri);
                case DataTypeConstants.XHTML:
                    return TextType.GetFromEnum(TextEnumType.Xhtml);

                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, type);
            }
        }

        /// <summary>
        ///     The unwrap text type.
        /// </summary>
        /// <param name="text">
        ///     The text.
        /// </param>
        /// <returns>
        ///     The <see cref="TextType" /> array.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null" />.</exception>
        public static Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType[] UnwrapTextType(
            IList<ITextTypeWrapper> text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            var textType = new Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType[text.Count];
            for (int i = 0; i < text.Count; i++)
            {
                ITextTypeWrapper currentWrapper = text[i];
                var type = new Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType(); // $$$ null ???
                type.lang = currentWrapper.Locale;
                type.TypedValue = currentWrapper.Value;
                textType[i] = type;
            }

            return textType;
        }

        /// <summary>
        ///     The wrap text type v 1.
        /// </summary>
        /// <param name="textTypeList">
        ///     The text type list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{ITextTypeWrapper}" /> .
        /// </returns>
        public static IList<ITextTypeWrapper> WrapTextTypeV1(
            IEnumerable<Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType> textTypeList, 
            ISdmxObject parent)
        {
            IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();

            if (textTypeList != null)
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V10.Common.TextType currentTextType in textTypeList)
                {
                    if (!string.IsNullOrWhiteSpace(currentTextType.TypedValue))
                    {
                        returnList.Add(new TextTypeWrapperImpl(currentTextType, parent));
                    }
                }
            }

            return returnList;
        }

        /// <summary>
        ///     The wrap text type v 2.
        /// </summary>
        /// <param name="textTypeList">
        ///     The text type list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{ITextTypeWrapper}" /> .
        /// </returns>
        public static IList<ITextTypeWrapper> WrapTextTypeV2(
            IList<Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType> textTypeList, 
            ISdmxObject parent)
        {
            IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();

            if (textTypeList != null)
            {
                foreach (Org.Sdmx.Resources.SdmxMl.Schemas.V20.Common.TextType currentTextType in textTypeList)
                {
                    if (!string.IsNullOrWhiteSpace(currentTextType.TypedValue))
                    {
                        returnList.Add(new TextTypeWrapperImpl(currentTextType, parent));
                    }
                }
            }

            return returnList;
        }

        /// <summary>
        ///     The wrap text type v 21.
        /// </summary>
        /// <param name="textTypeList">
        ///     The text type list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <typeparam name="T">
        ///     Generic type param of type TextType
        /// </typeparam>
        /// <returns>
        ///     The <see cref="IList{ITextTypeWrapper}" /> .
        /// </returns>
        public static IList<ITextTypeWrapper> WrapTextTypeV21<T>(IEnumerable<T> textTypeList, ISdmxObject parent)
            where T : Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.TextType
        {
            IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();

            if (textTypeList != null)
            {
                foreach (T currentTextType in textTypeList)
                {
                    if (!string.IsNullOrWhiteSpace(currentTextType.TypedValue))
                    {
                        returnList.Add(new TextTypeWrapperImpl(currentTextType, parent));
                    }
                }
            }

            return returnList;
        }

        /// <summary>
        ///     The wrap text type v 21.
        /// </summary>
        /// <param name="textTypeList">
        ///     The text type list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{ITextTypeWrapper}" /> .
        /// </returns>
        public static IList<ITextTypeWrapper> WrapTextTypeV21(IEnumerable<Name> textTypeList, ISdmxObject parent)
        {
            IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();

            if (textTypeList != null)
            {
                foreach (Name currentTextType in textTypeList)
                {
                    if (!string.IsNullOrWhiteSpace(currentTextType.TypedValue))
                    {
                        returnList.Add(new TextTypeWrapperImpl(currentTextType, parent));
                    }
                }
            }

            return returnList;
        }

        /// <summary>
        ///     The wrap text type v 21.
        /// </summary>
        /// <param name="textTypeList">
        ///     The text type list.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{ITextTypeWrapper}" /> .
        /// </returns>
        public static IList<ITextTypeWrapper> WrapTextTypeV21(IEnumerable<Description> textTypeList, ISdmxObject parent)
        {
            IList<ITextTypeWrapper> returnList = new List<ITextTypeWrapper>();

            if (textTypeList != null)
            {
                foreach (Description currentTextType in textTypeList)
                {
                    if (!string.IsNullOrWhiteSpace(currentTextType.TypedValue))
                    {
                        returnList.Add(new TextTypeWrapperImpl(currentTextType, parent));
                    }
                }
            }

            return returnList;
        }
    }
}