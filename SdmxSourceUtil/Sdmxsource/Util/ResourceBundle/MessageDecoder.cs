// -----------------------------------------------------------------------
// <copyright file="MessageDecoder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.ResourceBundle
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Resources;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    /// MessageDecoder class
    /// </summary>
    public class MessageDecoder : IMessageResolver
    {
        /// <summary>
        /// The _log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(MessageDecoder));

        /// <summary>
        /// The _loc
        /// </summary>
        private static readonly CultureInfo _loc = new CultureInfo("en");

        /// <summary>
        /// The _message source
        /// </summary>
        private static ResourceManager _messageSource;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MessageDecoder" /> class
        /// </summary>
        public MessageDecoder()
        {
            SdmxException.SetMessageResolver(this);

            _messageSource = ExceptionMessages.ResourceManager;
        }

        /// <summary>
        /// Gets the message source.
        /// </summary>
        /// <value>
        /// The message source.
        /// </value>
        public static ResourceManager MessageSource
        {
            get
            {
                return _messageSource;
            }
        }

        /// <summary>
        ///     Add a new base name
        /// </summary>
        /// <param name="baseName">
        ///     The base name
        /// </param>
        public static void AddBaseName(string baseName)
        {
        }

        /// <summary>
        /// Decodes the message.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="args">The arguments.</param>
        /// <returns>The decoded message</returns>
        public static string DecodeMessage(string id, params object[] args)
        {
            if (_messageSource == null)
            {
                return id;
            }

            return string.Format(GetString(id, _loc), args);
        }

        /// <summary>
        /// Decodes the message default locale.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="args">The arguments.</param>
        /// <returns>The decoded message</returns>
        public static string DecodeMessageDefaultLocale(string id, params object[] args)
        {
            return string.Format(GetString(id, _loc), args);
        }

        /// <summary>
        /// Decodes the message given locale.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="lang">The language.</param>
        /// <param name="args">The arguments.</param>
        /// <returns>The decoded message</returns>
        public static string DecodeMessageGivenLocale(string id, string lang, params object[] args)
        {
            if (_messageSource == null)
            {
                return id;
            }

            var format = GetString(id, _loc);
            return string.Format(format, args);
        }

        /// <summary>
        /// Resolves the message against a resource which contains code-&gt;string mappings, inserting any args
        /// where there are placeholders.  If there is no resource found, or no mapping could be found
        /// for the messageCode, then the original messageCode will be returned.
        /// </summary>
        /// <param name="messageCode">The message Code.</param>
        /// <param name="locale">- the locale to resolve the message in</param>
        /// <param name="args">The args.</param>
        /// <returns>
        /// the resolved message, or the original if could not be resolved
        /// </returns>
        public string ResolveMessage(string messageCode, CultureInfo locale, params object[] args)
        {
            string format = null;
            try
            {
                format = GetString(messageCode, locale);
                if (args != null && args.Length > 0)
                {
                    if (format != null)
                    {
                        return string.Format(format, args);
                    }

                    return messageCode + " - "
                           + string.Join(" - ", args.Where(o => o != null).Select(o => o.ToString()));
                }

                if (format != null)
                {
                    return format;
                }

                return messageCode;
            }
            catch (FormatException th)
            {
                _log.ErrorFormat(
                    CultureInfo.InvariantCulture, 
                    "{0} - {1} - {2} - {3}", 
                    messageCode, 
                    format, 
                    locale, 
                    args);
                _log.Error("While ResolveMessage", th);
                return string.Format("{0} - {1}", messageCode, format ?? string.Empty);
            }
            catch (Exception th)
            {
                _log.ErrorFormat(
                    CultureInfo.InvariantCulture, 
                    "{0} - {1} - {2} - {3}", 
                    messageCode, 
                    format, 
                    locale, 
                    args);
                _log.Error("While ResolveMessage", th);
                return messageCode;
            }
        }

        /// <summary>
        ///     Add new basenames in the basename list
        /// </summary>
        /// <param name="basenames">
        ///     The base names
        /// </param>
        public void SetBasenames(ISet<string> basenames)
        {
        }

        /// <summary>
        ///     Gets the string.
        /// </summary>
        /// <param name="messageCode">The message code.</param>
        /// <param name="locale">The locale.</param>
        /// <returns>the message for this locale;otherwise null.</returns>
        private static string GetString(string messageCode, CultureInfo locale)
        {
            var name = "ID" + messageCode;
            if (locale == null)
            {
                return ExceptionMessages.ResourceManager.GetString(name);
            }

            return ExceptionMessages.ResourceManager.GetString(name, locale);
        }
    }
}