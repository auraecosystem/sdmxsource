// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AccessException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The access exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     The access exception.
    /// </summary>
    [Serializable]
    public class AccessException : BaseUncheckedException
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="exception">
        /// The exception.
        /// </param>
        public AccessException(string message, Exception exception)
            : base(message, exception)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        public AccessException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        /// <param name="exceptionCode">
        /// The exception code.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public AccessException(ExceptionCode exceptionCode, params object[] args)
            : base(exceptionCode, null, null, args)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        public AccessException(Exception exception)
            : base(null, exception)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public AccessException(string message)
            : base(message)
        {
        }

     
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessException"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <param name="context">
        /// The context.
        /// </param>
        protected AccessException(SerializationInfo info, StreamingContext context)
            : base(info, context)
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
                return "Security Exception";
            }
        }

        /// <summary>
        ///     Gets the sdmx error code.
        /// </summary>
        public override SdmxErrorCode SdmxErrorCode
        {
            get
            {
                return SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.Unauthorised);
            }
        }

        #endregion
    }
}