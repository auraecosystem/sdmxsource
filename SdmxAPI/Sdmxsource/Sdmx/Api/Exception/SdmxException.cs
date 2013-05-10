// -----------------------------------------------------------------------
// <copyright file="SdmxException.cs" company="Microsoft">
//////////// TODO: Update copyright text.
//////////// </copyright>
//////////// -----------------------------------------------------------------------

//////////namespace Org.Sdmxsource.Sdmx.Api.Exception
//////////{
//////////    using System;
//////////    using System.Collections.Generic;
//////////    using System.Linq;
//////////    using System.Text;

//////////    using Org.Sdmxsource.Sdmx.Api.Constants;

//////////    /// <summary>
//////////    /// TODO: Update summary.
//////////    /// </summary>
//////////    public class SdmxException : BaseUncheckedException
//////////    {
//////////        private string serverErrorCode;

//////////        public SdmxException(string errorMessage, string errorCode) :base(errorMessage)
//////////        {
//////////            this.serverErrorCode = errorCode;
//////////        }

//////////        public SdmxException(String errorMessage, SdmxErrorCode errorCode)
//////////            : base(errorMessage)
//////////        {
            
//////////            this.ErrorCode = errorCode;
//////////        }

//////////        public string ServerErrorCode
//////////        {
//////////            get { return serverErrorCode; }
//////////        }

//////////        public override string ErrorType
//////////        {
//////////            get
//////////            {
//////////                return "SdmxException";
//////////            }
//////////        }
//////////    }
//////////}



// -----------------------------------------------------------------------
// <copyright file="SdmxException.cs" company="Microsoft">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Globalization;

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class SdmxException : Exception
    {
        #region Static Fields

        /// <summary>
        ///     The default locale.
        /// </summary>
        private static readonly CultureInfo _defaultLocale = CultureInfo.CreateSpecificCulture("en");

        #endregion


        #region Fields

        private static IMessageResolver _messageResolver;
        private readonly ExceptionCode _code;
        private readonly string _codeStr;
        private readonly object[] _args;
        private readonly Exception _exception;
        private readonly SdmxErrorCode _errorCode;

        #endregion


        #region Constructors and Destructors

	        /// <summary>
	        /// Creates Exception from an error String and an Error code
	        /// </summary>
	        /// <param name="errorMessage">
	        /// The error message
	        /// </param>
	        public SdmxException(string errorMessage)
	            : this(null, null, errorMessage)
	        {
	            
	        }
	
	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
	        /// <param name="code">
	        /// The exception code
	        /// </param>
	        public SdmxException(ExceptionCode code)
                : this(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.InternalServerError), code, null)
            {
	        }
	
	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
	        /// <param name="errorMessage">
	        /// The error message
	        /// </param>
	        /// <param name="errorCode">
	        /// The error code
	        /// </param>
            public SdmxException(string errorMessage, SdmxErrorCode errorCode)
                : this(null, errorCode, errorMessage)
            {
	        }
	
	        /// <summary>
            /// Creates an exception from a Throwable, if the Throwable is a SdmxException - then the
            /// error code wil be used, if it is not, then InternalServerError will be used
	        /// </summary>
            /// <param name="exception">
	        /// The exception
	        /// </param>
	        /// <param name="str">
	        /// the string
	        /// </param>
            public SdmxException(Exception exception, string str)
                : this(exception, null, str)
            {
	        }
	
	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
            /// <param name="nestedException">
	        /// The exception
	        /// </param>
	        /// <param name="errorCode">
	        /// The error code
	        /// </param>
	        /// <param name="message">
	        /// the message
	        /// </param>
	        public SdmxException(Exception nestedException, SdmxErrorCode errorCode, string message)
                : base(message, nestedException)
            {
		        this._exception = nestedException;
		        if(errorCode != null) {
			        this._errorCode = errorCode;
		        }
		        if(nestedException != null) {
                    Console.Error.WriteLine(nestedException.StackTrace);
			        if(errorCode == null) {

                        var exception = nestedException as SdmxException;
                        if (exception != null)
                        {
                            SdmxException ex = exception;
                            this._errorCode = ((SdmxException) nestedException).SdmxErrorCode;
                        }
			        }
		        } else {
                    Console.Error.WriteLine(base.StackTrace);
		        }
	        }


	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
            /// <param name="exception">
            /// The exception
	        /// </param>
	        /// <param name="code">
            /// The exception code
	        /// </param>
	        /// <param name="args">
            /// The arguments
	        /// </param>
            public SdmxException(Exception exception, ExceptionCode code, object[] args)
                : this(exception, null, code, args)
            {
	        }
	
	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
	        /// <param name="errorCode">
            /// The error code
	        /// </param>
	        /// <param name="code">
            /// The exception code
	        /// </param>
	        /// <param name="args">
            /// The arguments
	        /// </param>
            public SdmxException(SdmxErrorCode errorCode, ExceptionCode code, object[] args)
                : this(null, errorCode, code, args)
            {
	        }
	
	        /// <summary>
            /// Creates Exception from an error String and an Error code
	        /// </summary>
            /// <param name="nestedException">
	        /// The exception
	        /// </param>
	        /// <param name="errorCode">
	        /// The error code
	        /// </param>
	        /// <param name="code">
	        /// The exception code
	        /// </param>
	        /// <param name="args">
	        /// The arguments
	        /// </param>
	        public SdmxException(Exception nestedException, SdmxErrorCode errorCode, ExceptionCode code, object[] args)
                : base(nestedException != null ? nestedException.Message : null, nestedException)
            {
		        this._exception = nestedException;
		        this._errorCode = errorCode;
		        this._args = args;
                if (nestedException != null)
                {
                    Console.Error.WriteLine(nestedException.StackTrace);
			        if(errorCode == null) {

                        var exception = nestedException as SdmxException;
                        if (exception != null)
                        {
                            SdmxException ex = exception;
                            this._errorCode = ((SdmxException) nestedException).SdmxErrorCode;
                        }
			        }
		        } else {
                    Console.Error.WriteLine(base.StackTrace);
		        }
		        if(code != null) {
			        this._code = code;
			        this._codeStr = code.Code;
		        }
	        }

        #endregion


        #region Public Properties

            /// <summary>
            /// Get the error code
            /// </summary>
            public SdmxErrorCode SdmxErrorCode
            {
                get
                {
                    return this._errorCode;
                }
            }

            /// <summary>
            /// Get the http REST error code
            /// </summary>
            public int HttpRestErrorCode
            {
                get
                {
                    return this._errorCode.HttpRestErrorCode;
                }
            }


            /// <summary>
            ///     Gets the message.
            /// </summary>
            public override string Message
            {
                get
                {
                    if (this._codeStr == null)
                    {
                        return base.Message;
                    }

                    return this.GetMessage(this._exception, this._codeStr, this._args);
                }
            }



            /// <summary>
            ///     Gets the full message.
            /// </summary>
            public string FullMessage
            {
                get
                {
                    if (this._codeStr == null)
                    {
                        var sb = new StringBuilder();
                        if (this.InnerException != null)
                        {
                            sb.Append(InnerException.Message);
                            sb.AppendLine("  - caused by ");
                            var exception = this.InnerException as SdmxException;
                            sb.Append(exception != null ? exception.FullMessage : base.Message);
                        }
                        return sb.ToString();
                    }

                    return this.GetFullMessage(this._exception, this._codeStr, this._args);
                }
            }


            /// <summary>
            ///     Gets the code.
            /// </summary>
            public ExceptionCode Code
            {
                get
                {
                    var exception = this._exception as SdmxException;
                    if (this._code == null && exception != null)
                    {
                        return exception.Code;
                    }

                    return this._code;
                }
            }


            /// <summary>
            /// Gets the error type.
            /// </summary>
            //TODO virtual
            public string ErrorType
            {
                get
                {
                    return "SdmxException";
                }
            }

        #endregion


        #region Public Methods and Operators

            /// <summary>
            /// The get full message.
            /// </summary>
            /// <param name="nestedException">
            /// The nestedException.
            /// </param>
            /// <param name="code">
            /// The code.
            /// </param>
            /// <param name="args">
            /// The args.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public string GetFullMessage(Exception nestedException, string code, object[] args)
            {
                string nestedMessage = string.Empty;
                if (nestedException != null)
                {
                    var exception = nestedException as SdmxException;
                    if (exception != null)
                    {
                        SdmxException ex = exception;
                        nestedMessage = "Nested Message : " + ex.FullMessage;
                    }
                    else
                    {
                        nestedMessage = "Nested Message : " + nestedException.Message;
                    }
                }

                if (code == null)
                {
                    return nestedMessage;
                }

                return nestedMessage.Length > 0
                           ? string.Format(
                               CultureInfo.InvariantCulture,
                               "{0}\n\n{1}",
                               this.ResolveMessage(code, args, CultureInfo.InvariantCulture),
                               nestedMessage)
                           : this.ResolveMessage(code, args, CultureInfo.InvariantCulture);
            }

            /// <summary>
            /// Returns the message.
            /// </summary>
            /// <param name="loc">
            /// The locale.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public string GetMessage(CultureInfo loc)
            {
                return this.GetMessage(this._exception, this._codeStr, this._args, loc);
            }


            /// <summary>
            /// Returns the exception message
            /// </summary>
            /// <param name="nestedException">
            /// The nested Exception.
            /// </param>
            /// <param name="code">
            /// The code.
            /// </param>
            /// <param name="args">
            /// The args.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public string GetMessage(Exception nestedException, string code, object[] args)
            {
                string nestedMessage = nestedException != null ? nestedException.Message : string.Empty;

                // if(th != null) {
                // nestedMessage = "Nested Message : " + th.getMessage();
                // }
                if (code == null)
                {
                    return nestedMessage;
                }

                // if(ObjectUtil.validString(nestedMessage)) {
                // return resolveMessage(code, args) + "\n\n" + nestedMessage;
                // }
                return this.ResolveMessage(code, args, _defaultLocale);
            }


            /// <summary>
            /// Returns the message.
            /// </summary>
            /// <param name="nestedException">
            /// The nestedException.
            /// </param>
            /// <param name="code">
            /// The code.
            /// </param>
            /// <param name="args">
            /// The args.
            /// </param>
            /// <param name="loc">
            /// The locale.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public string GetMessage(Exception nestedException, string code, object[] args, CultureInfo loc)
            {
                string nestedMessage = string.Empty;
                if (nestedException != null)
                {
                    var exception = nestedException as SdmxException;
                    nestedMessage = exception != null ? exception.GetMessage(loc) : nestedException.Message;
                }

                if (code == null)
                {
                    return nestedMessage;
                }

                if (nestedMessage.Length > 0)
                {
                    return this.ResolveMessage(code, args, loc) + "\n\n" + nestedMessage;
                }

                return this.ResolveMessage(code, args, loc);
            }


            /// <summary>
            /// The resolve message.
            /// </summary>
            /// <param name="code0">
            /// The code 0.
            /// </param>
            /// <param name="args1">
            /// The args 1.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public virtual string ResolveMessage(string code0, object[] args1)
            {
                if (_messageResolver == null)
                {
                    return code0;
                }

                var sb = new StringBuilder();

                // Try preferred locale first
                CultureInfo myLoc = CultureInfo.CreateSpecificCulture("en");

                sb.Append(myLoc);
                sb.Append("\n\n");
                string message = _messageResolver.ResolveMessage(code0, myLoc, args1);
                if (!string.IsNullOrEmpty(message))
                {
                    return message;
                }

                return "Exception message could not be resolved for code : " + code0
                       + " the following locales were checked: " + sb;
            }

            /// <summary>
            /// The resolve message.
            /// </summary>
            /// <param name="code0">
            /// The code 0.
            /// </param>
            /// <param name="args1">
            /// The args 1.
            /// </param>
            /// <param name="loc">
            /// The locale.
            /// </param>
            /// <returns>
            /// The <see cref="string"/> .
            /// </returns>
            public virtual string ResolveMessage(string code0, object[] args1, CultureInfo loc)
            {
                if (_messageResolver == null)
                {
                    return code0;
                }

                string message = _messageResolver.ResolveMessage(code0, loc, args1);
                if (!string.IsNullOrEmpty(message))
                {
                    return message;
                }

                return "Exception message could not be resolved for code : " + code0 + " for the following locale " + loc;
            }

        #endregion

        #region Public Static Methods and Operators
            
            /// <summary>
            /// 
            /// </summary>
            /// <param name="messageResolver">
            /// The Message resolver
            /// </param>
            public static void SetMessageResolver(IMessageResolver messageResolver)
            {
                SdmxException._messageResolver = messageResolver;
            }

        #endregion
    }
}

