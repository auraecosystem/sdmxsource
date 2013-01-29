// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModelException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Model exceptions are thrown by Java Model objects to denote that something
//   went wrong with either creating the object, or by accessing one of the object's properties
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Exception
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    /// <summary>
    ///   Model exceptions are thrown by Java Model objects to denote that something
    ///   went wrong with either creating the object, or by accessing one of the object's properties
    /// </summary>
    [Serializable]
    public class ModelException : BaseUncheckedException
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelException"/> class.
        /// </summary>
        /// <param name="exceptionCode">
        /// The innerException code. 
        /// </param>
        /// <param name="args">
        /// The args. 
        /// </param>
        public ModelException(ExceptionCode exceptionCode, params object[] args)
            : base(exceptionCode, null, null, args)
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Model Exception";
            }
        }

        #endregion
    }
}