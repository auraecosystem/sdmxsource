// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BaseUncheckedException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Abstract class to be sub-classed by all custom Exceptions in the system.
//   <p />
//   If the exceptions are multi-lingual, this class provides the means
//   for retrieving exception messages in different languages.
//   <p />
//   The Exceptions that sub-class this are all Checked Exceptions
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;
    using System.Globalization;
    using System.Runtime.Serialization;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

     [Serializable]
    public abstract class BaseUncheckedException : Exception
    {
        #region private

        /// <summary>
         ///     The default locale.
         /// </summary>
         private static readonly CultureInfo _defaultLocale = CultureInfo.CreateSpecificCulture("en");

         /// <summary>
         ///  The _message resolver.
         /// </summary>
         private static IMessageResolver _messageResolver;

         /// <summary>
         /// The _args.
         /// </summary>
         private readonly object[] _args;

         /// <summary>
         /// The _code.
         /// </summary>
         private readonly ExceptionCode _code;

         /// <summary>
         ///  The _error code.
         /// </summary>
         private SdmxErrorCode _errorCode;

        #endregion

        #region Properties

         /// <summary>
         ///     Gets or sets the message resolver.
         /// </summary>
         public static IMessageResolver MessageResolver
         {
             get
             {
                 return _messageResolver;
             }

             set
             {
                 _messageResolver = value;
             }
         }

         /// <summary>
         ///     Gets the code.
         /// </summary>
         public ExceptionCode Code
         {
             get
             {
                 var ex = InnerException as BaseUncheckedException;
                 if (ex != null && this._code == null)
                 {
                     return ex.Code;
                 }

                 return this._code;
             }
         }

         /// <summary>
         /// Gets the error type.
         /// </summary>
         public abstract string ErrorType { get; }

         /// <summary>
         ///     Gets the full message.
         /// </summary>
         public string FullMessage
         {
             get
             {
                 if (this.Code == null)
                 {
                     var sb = new StringBuilder();
                     if (this.InnerException != null)
                     {
                         sb.Append(InnerException.Message);
                         sb.AppendLine("  - caused by ");
                         var exception = this.InnerException as BaseUncheckedException;
                         sb.Append(exception != null ? exception.FullMessage : base.Message);
                     }
                     return sb.ToString();
                 }

                 //return this.GetFullMessage(this._exception, this._codeStr, this._args);
                 return this.GetFullMessage();
             }
         }

         /// <summary>
         ///     Gets the message.
         /// </summary>
         public override string Message
         {
             get
             {
                 if (this.Code == null)
                 {
                     return base.Message;
                 }

                 return this.GetMessage();
             }
         }

         /// <summary>
         ///     Gets the sdmx error code.
         /// </summary>
         public virtual SdmxErrorCode SdmxErrorCode
         {
             get
             {
                 return this._errorCode;
             }
         }

         protected SdmxErrorCode ErrorCode
         {
             get
             {
                 return this._errorCode;
             }

             set
             {
                 this._errorCode = value;
             }
         }

        #endregion

        #region Public Methods and Operators

         /// <summary>
         /// The get full message.
         /// </summary>
         /// <param name="th0">
         /// The exception.
         /// </param>
         /// <param name="code1">
         /// The code 1.
         /// </param>
         /// <param name="args2">
         /// The args 2.
         /// </param>
         /// <returns>
         /// The <see cref="string"/> .
         /// </returns>
         public string GetFullMessage()
         {
             string nestedMessage = string.Empty;
             var exception = InnerException as BaseUncheckedException;
    
                if (exception != null)
                {
                    BaseUncheckedException ex = exception;
                    nestedMessage = "Nested Message : " + ex.FullMessage;
                }
                else if(InnerException != null)
                {
                    nestedMessage = "Nested Message : " + base.Message;
                }

             if (nestedMessage.Length > 0 && this.Code != null)
             {
                 return this.Code.Code + "\n\n" + nestedMessage;
             }

             return nestedMessage;
         }

         /// <summary>
         /// Gets the message.
         /// </summary>
         /// <param name="sourceException">
         /// The exception.
         /// </param>
         /// <param name="code1">
         /// The code
         /// </param>
         /// <param name="locale">
         /// The locale.
         /// </param>
         /// <returns>
         /// The <see cref="string"/> .
         /// </returns>
         public virtual string GetMessage()
         {
             var exception = InnerException as BaseUncheckedException;
             string nestedMessage = exception != null ? exception.GetMessage() : base.Message;
             
             if (this.Code == null)
             {
                 return nestedMessage;
             }

             if (nestedMessage.Length > 0 && this.Code != null)
             {
                 return this.Code.Code + "\n\n" + nestedMessage;
             }

             return nestedMessage;
         }

        #endregion

        #region Ctors

         protected BaseUncheckedException(string message) 
             : this(message, null)
         {
             
         }

         protected BaseUncheckedException(string message, Exception innerException) 
             : this(null, message, innerException, null)
         {
             
         }

         protected BaseUncheckedException(ExceptionCode exceptionCode, string message, Exception innerException, object[] args)
             : base(message, innerException)
         {
             _errorCode = SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.InternalServerError);
             _args = args;
             _code = exceptionCode;
         }

         /// <summary>
         /// Initializes a new instance of the <see cref="BaseUncheckedException"/> class.
         /// </summary>
         /// <param name="info">
         /// The info.
         /// </param>
         /// <param name="context">
         /// The context.
         /// </param>
         protected BaseUncheckedException(SerializationInfo info, StreamingContext context)
             : base(info, context)
         {
         }

         /// <summary>
         /// Initializes a new instance of the <see cref="BaseUncheckedException"/> class.
         /// </summary>
         protected BaseUncheckedException()
         {
         }

        #endregion

    }


   
}