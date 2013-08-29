// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MessageDecoder.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.ResourceBundle
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Resources;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    /// TODO
    /// </summary>
    public class MessageDecoder : IMessageResolver
    {
        #region Static Fields

        private static ResourceManager _messageSource;

        private static CultureInfo _loc = new CultureInfo("en");

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageDecoder"/> class
        /// </summary>
        public MessageDecoder() 
        {
            SdmxException.SetMessageResolver(this);

            _messageSource = ExceptionMessages.ResourceManager;

        }

        #endregion


        #region Public Properties

        /// <summary>
        /// The _messageSource
        /// </summary>
        public static ResourceManager MessageSource
        {
            get
            {
                return _messageSource;
            }
        }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Add a new base name
        /// </summary>
        /// <param name="baseName">
        /// The base name
        /// </param>
        public static void AddBaseName(string baseName) 
        {
        }	

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="id">
        /// The id
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        /// <returns>
        /// The message
        /// </returns>
        public static string DecodeMessage(string id, params object[] args) 
        {

            if(_messageSource == null) 
            {
                return id;
            }

            return string.Format(ExceptionMessages.ResourceManager.GetString(id, _loc), args);
        }

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="id">
        /// The id
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        /// <returns>
        /// The message
        /// </returns>
        public static string DecodeMessageDefaultLocale(string id, params object[] args) 
        {
            return string.Format(ExceptionMessages.ResourceManager.GetString(id, _loc), args);
        }

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="id">
        /// The id
        /// </param>
        /// <param name="lang">
        /// The lang
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        /// <returns>
        /// The message
        /// </returns>
        public static string DecodeMessageGivenLocale(string id, string lang, params object[] args) 
        {

            if(_messageSource == null) 
            {
                return id;
            }

            return string.Format(ExceptionMessages.ResourceManager.GetString(id, _loc), args);
        }

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="messageCode">
        /// The message code
        /// </param>
        /// <param name="locale">
        /// The locale
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        /// <returns>
        /// The message
        /// </returns>
        public string ResolveMessage(string messageCode, CultureInfo locale, params object[] args) {
            try 
            {
                return string.Format(ExceptionMessages.ResourceManager.GetString(messageCode, locale), args);
            } 
            catch(Exception th) 
            {
                return messageCode;
            }
        }

        /// <summary>
        /// Add new basenames in the basename list
        /// </summary>
        /// <param name="basenames">
        /// The base names
        /// </param>
        public void SetBasenames(ISet<string> basenames) 
        {
        }

        #endregion
        
    }
}

