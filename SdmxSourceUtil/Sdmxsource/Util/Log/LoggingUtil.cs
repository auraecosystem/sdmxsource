// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoggingUtil.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The logging util.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Log
{
    using log4net;

    /// <summary>
    ///     The logging util.
    /// </summary>
    /// TODO remove this as direct use of log4net is better.
    public class LoggingUtil
    {
        #region Public Methods and Operators

        /// <summary>
        /// The debug.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        public static void Debug(ILog log, string message)
        {
            if (log != null && log.IsDebugEnabled)
            {
                log.Debug(message);
            }
        }

        /// <summary>
        /// The error.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        public static void Error(ILog log, string message)
        {
            if (log != null)
            {
                log.Error(message);
            }
        }

        /// <summary>
        /// The info.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        public static void Info(ILog log, string message)
        {
            if (log != null && log.IsInfoEnabled)
            {
                log.Info(message);
            }
        }

        /// <summary>
        /// The warn.
        /// </summary>
        /// <param name="log">
        /// The log.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        public static void Warn(ILog log, string message)
        {
            if (log != null)
            {
                log.Warn(message);
            }
        }

        #endregion
    }
}