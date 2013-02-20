// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReferenceException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The reference exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The reference exception.
    /// </summary>
    [Serializable]
    public class ReferenceException : BaseUncheckedException
    {
        #region Fields

        /// <summary>
        ///     The _cross reference.
        /// </summary>
        private readonly ICrossReference _crossReference;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        public ReferenceException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="exception">
        /// The exception.
        /// </param>
        public ReferenceException(string message, Exception exception)
            : base(message, exception)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        ///     Creates a reference exception from a cross reference that could not be resolved in the system
        /// </summary>
        /// <param name="crossReference">
        /// Cross reference object
        /// </param>
        public ReferenceException(ICrossReference crossReference)
            : this(ExceptionCode.ReferenceErrorUnresolvable, crossReference.TargetReference.GetType() + crossReference.ToString())
        {
            this._crossReference = crossReference;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        public ReferenceException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        /// <param name="code">
        /// The code.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public ReferenceException(ExceptionCode code, params object[] args)
            : base(code, null, null, args)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        public ReferenceException(Exception exception)
            : this(exception, null, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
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
        public ReferenceException(Exception e, ExceptionCode code, params object[] args)
            : base(code, null, e, args)
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <param name="message"></param>
        public ReferenceException(Exception e, string message) :base(message, e)
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceException"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <param name="context">
        /// The context.
        /// </param>
        protected ReferenceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the cross reference that could not be resolved
        /// </summary>
        public ICrossReference CrossReference
        {
            get
            {
                return this._crossReference;
            }
        }

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Reference Exception";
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

        #region Public Methods and Operators

        /// <summary>
        /// The get object data.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <param name="context">
        /// The context.
        /// </param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("CrossReference", this._crossReference.MaintainableUrn);
        }

        #endregion
    }
}