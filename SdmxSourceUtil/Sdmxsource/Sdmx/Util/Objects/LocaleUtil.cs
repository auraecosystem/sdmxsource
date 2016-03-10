// -----------------------------------------------------------------------
// <copyright file="LocaleUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The locale util.
    /// </summary>
    //// TODO Not used anywhere. Do we need this ?
    public class LocaleUtil
    {
        /// <summary>
        ///     The default locales.
        /// </summary>
        private static IList<CultureInfo> _defaultLocales = new List<CultureInfo> { CultureInfo.GetCultureInfo("en") };

        /// <summary>
        ///     Gets the default locales.
        /// </summary>
        public static IList<CultureInfo> DefaultLocales
        {
            get
            {
                return _defaultLocales;
            }
        }

        /// <summary>
        ///     The build local map.
        /// </summary>
        /// <param name="textTypes">
        ///     The text types.
        /// </param>
        /// <returns>
        ///     The local map
        /// </returns>
        public static IDictionary<CultureInfo, string> BuildLocalMap(IList<ITextTypeWrapper> textTypes)
        {
            if (textTypes == null)
            {
                return null;
            }

            IDictionary<CultureInfo, string> buildLocalMap = new Dictionary<CultureInfo, string>();

            /* foreach */
            foreach (ITextTypeWrapper currentTextType in textTypes)
            {
                string lang = currentTextType.Locale;
                string valueRen = currentTextType.Value;
                var loc = new CultureInfo(lang);
                buildLocalMap.Add(loc, valueRen);
            }

            return buildLocalMap;
        }

        /// <summary>
        ///     The get string by default locale.
        /// </summary>
        /// <param name="localToStringMap">
        ///     The local to string map.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        /// <exception cref="ArgumentException">
        ///     Throws ArgumentException
        /// </exception>
        public static string GetStringByDefaultLocale(IDictionary<CultureInfo, string> localToStringMap)
        {
            if (!ObjectUtil.ValidCollection(DefaultLocales))
            {
                throw new ArgumentException("No Default Locale found");
            }

            /* foreach */
            foreach (CultureInfo currentLocale in DefaultLocales)
            {
                string str;
                if (localToStringMap.TryGetValue(currentLocale, out str))
                {
                    if (string.IsNullOrWhiteSpace(str))
                    {
                        return str;
                    }
                }
            }

            return null;
        }

        /// <summary>
        ///     The set default locale.
        /// </summary>
        /// <param name="defaultLocales0">
        ///     The default locales_0.
        /// </param>
        public void SetDefaultLocale(IList<CultureInfo> defaultLocales0)
        {
            _defaultLocales = defaultLocales0;
        }

        // TODO should this be user defined?
    }
}