// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Structure exceptions are thrown when the state of a SDMX-ML structure is incorrect
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Structure exceptions are thrown when the state of a SDMX-ML structure is incorrect
    /// </summary>
    [Serializable]
    public class StructureException : BaseUncheckedException
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureException"/> class.
        /// </summary>
        /// <param name="exceptionCode">
        /// The exception code.
        /// </param>
        /// <param name="args">
        /// The error args.
        /// </param>
        public StructureException(ExceptionCode exceptionCode, params object[] args)
            : base(exceptionCode, null, null, args)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureException"/> class.
        /// </summary>
        /// <param name="e">
        /// The e.
        /// </param>
        /// <param name="code">
        /// The code.
        /// </param>
        /// <param name="message">
        /// The error message.
        /// </param>
        /// <param name="args"> The args. </param>
        public StructureException(Exception e, ExceptionCode code, params object[] args)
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
                return "Structure Exception";
            }
        }

        #endregion
    }
}