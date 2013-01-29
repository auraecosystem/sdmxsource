// --------------------------------------------------------------------------------------------------------------------
// <copyright file="UnsupportedException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The unsupported exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     The unsupported exception.
    /// </summary>
    [Serializable]
    public class UnsupportedException : BaseUncheckedException
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedException"/> class.
        /// </summary>
        /// <param name="code">
        /// The code.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public UnsupportedException(ExceptionCode code, params object[] args)
            : base(code, null, null, args)
        {
        }

        public UnsupportedException(string message)
            :base(message)
        {
            
        }

        public UnsupportedException(ExceptionCode code, string message)
            :base(code, message, null, null)
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedException"/> class.
        /// </summary>
        /// <param name="args">
        /// The args.
        /// </param>
        public UnsupportedException(params object[] args)
            : base(ExceptionCode.Unsupported, null, null, args)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedException"/> class.
        /// </summary>
        /// <param name="th">
        /// The th.
        /// </param>
        public UnsupportedException(Exception th)
            : this(th, null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnsupportedException"/> class.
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
        public UnsupportedException(Exception e, ExceptionCode code, params object[] args)
            : base(code, null, e, args)
        {
        }

        #endregion

        // $$$ public virtual override SDMX_ERROR_CODE SWSdmxErrorCode {
        #region Public Properties

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Unsupported Exception";
            }
        }

        /// <summary>
        ///     Gets the sdmx error code.
        /// </summary>
        public override SdmxErrorCode SdmxErrorCode
        {
            get
            {
                return SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented);
            }
        }

        #endregion
    }
}