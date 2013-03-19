// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BuilderException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   These exceptions are thrown if there is a problem with building an object
//   from another object
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     These exceptions are thrown if there is a problem with building an object
    ///     from another object
    /// </summary>
    [Serializable]
    public class BuilderException : BaseUncheckedException
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public BuilderException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="code">
        /// The code.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public BuilderException(ExceptionCode code, params object[] args)
            : base(code, null, null, args)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        public BuilderException(Exception exception)
            : this(exception, null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        /// <param name="errorMessage">
        /// The error message.
        /// </param>
        public BuilderException(Exception exception, string errorMessage)
            : base(errorMessage, exception)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderException"/> class.
        /// </summary>
        /// <param name="e">
        /// The e.
        /// </param>
        /// <param name="code">
        /// The code.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public BuilderException(Exception e, ExceptionCode code, params object[] args)
            : base(code, null, e, args)
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Builder Exception";
            }
        }

        public override SdmxErrorCode SdmxErrorCode
        {
            get
            {
                return SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.InternalServerError);
            }
        }

        #endregion
    }
}