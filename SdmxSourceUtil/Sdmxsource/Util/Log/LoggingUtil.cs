// -----------------------------------------------------------------------
// <copyright file="LoggingUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Log
{
    using log4net;

    /// <summary>
    ///     The logging util.
    /// </summary>
    /// TODO remove this as direct use of log4net is better.
    public class LoggingUtil
    {
        /// <summary>
        ///     The debug.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="message">
        ///     The message.
        /// </param>
        public static void Debug(ILog log, string message)
        {
            if (log != null && log.IsDebugEnabled)
            {
                log.Debug(message);
            }
        }

        /// <summary>
        ///     The error.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="message">
        ///     The message.
        /// </param>
        public static void Error(ILog log, string message)
        {
            if (log != null)
            {
                log.Error(message);
            }
        }

        /// <summary>
        ///     The info.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="message">
        ///     The message.
        /// </param>
        public static void Info(ILog log, string message)
        {
            if (log != null && log.IsInfoEnabled)
            {
                log.Info(message);
            }
        }

        /// <summary>
        ///     The warn.
        /// </summary>
        /// <param name="log">
        ///     The log.
        /// </param>
        /// <param name="message">
        ///     The message.
        /// </param>
        public static void Warn(ILog log, string message)
        {
            if (log != null)
            {
                log.Warn(message);
            }
        }
    }
}