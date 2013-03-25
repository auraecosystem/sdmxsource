// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SchemaValidationException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The schema validation exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Exception
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    /// The schema validation exception.
    /// </summary>
    [Serializable]
    public class SchemaValidationException : ValidationException
    {
        #region Constants

        /// <summary>
        /// The serial version1 uid.
        /// </summary>
        private const long SerialVersionUid = 1L;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SchemaValidationException"/> class.
        /// </summary>
        /// <param name="args">
        /// The args.
        /// </param>
        public SchemaValidationException(Exception args)
            : base(args)
        {
        }


        #endregion
    }
}