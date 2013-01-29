// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SDMXObjectValidationException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The sdmx object validation exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Exception
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    ///   The sdmx object validation exception.
    /// </summary>
    [Serializable]
    public class SdmxObjectValidationException : ValidationException
    {
        #region Fields

        /// <summary>
        ///   The imutable.
        /// </summary>
        private readonly IMutableObject mutableObject;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxObjectValidationException"/> class.
        /// </summary>
        /// <param name="mutableObject">
        /// The imutbale. 
        /// </param>
        /// <param name="code">
        /// The code. 
        /// </param>
        /// <param name="args">
        /// The args. 
        /// </param>
        public SdmxObjectValidationException(IMutableObject mutableObject, ExceptionCode code, params object[] args)
            : base(code, args)
        {
            this.mutableObject = mutableObject;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the i mutableObject object.
        /// </summary>
        public IMutableObject MutableObjectObject
        {
            get
            {
                return this.mutableObject;
            }
        }

        #endregion
    }
}