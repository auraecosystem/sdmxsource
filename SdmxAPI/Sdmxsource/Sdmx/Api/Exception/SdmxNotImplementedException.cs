// -----------------------------------------------------------------------
// <copyright file="SdmxNotImplementedException.cs" company="EUROSTAT">
//   Date Created : 2013-05-10
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Access exception is a specialized form of SdmxException which
    ///     has a fixed SDMX not implemented Exception types
    /// </summary>
    [Serializable]
    public class SdmxNotImplementedException : SdmxException
    {
        /// <summary>
        ///     The SDMX error code.
        /// </summary>
        private static readonly SdmxErrorCode _sdmxErrorCode =
            SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented);

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        /// </summary>
        public SdmxNotImplementedException()
            : base(_sdmxErrorCode.ErrorString, _sdmxErrorCode)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message
        /// </param>
        public SdmxNotImplementedException(string errorMessage)
            : base(errorMessage, _sdmxErrorCode)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Creates Exception from an Error code and some arguments
        /// </summary>
        /// <param name="code">
        ///     The Exception code
        /// </param>
        /// <param name="args">
        ///     The arguments
        /// </param>
        public SdmxNotImplementedException(ExceptionCode code, params object[] args)
            : this(null, code, args)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Creates Exception from some arguments
        /// </summary>
        /// <param name="args">
        ///     The arguments
        /// </param>
        public SdmxNotImplementedException(params object[] args)
            : this(null, ExceptionCode.Unsupported, args)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Creates Exception from an Exception
        /// </summary>
        /// <param name="exception">
        ///     The exception
        /// </param>
        public SdmxNotImplementedException(Exception exception)
            : this(exception, null, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Creates Exception from an Exception, an Exception code and some arguments
        /// </summary>
        /// <param name="exception">
        ///     The exception
        /// </param>
        /// <param name="code">
        ///     The exception code
        /// </param>
        /// <param name="args">
        ///     The arguments
        /// </param>
        public SdmxNotImplementedException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, _sdmxErrorCode, code, args)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     If the <paramref name="innerException" /> is a SdmxException - then the
        ///     error code will be used, if it is not, then InternalServerError will be used
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message that explains the reason for the exception.
        /// </param>
        /// <param name="innerException">
        ///     The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner
        ///     exception is specified.
        /// </param>
        public SdmxNotImplementedException(string errorMessage, Exception innerException)
            : base(innerException, _sdmxErrorCode, errorMessage)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxNotImplementedException" /> class.
        ///     Initializes a new instance of the <see cref="T:System.Exception" /> class with serialized data.
        /// </summary>
        /// <param name="info">
        ///     The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the
        ///     exception being thrown.
        /// </param>
        /// <param name="context">
        ///     The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the
        ///     source or destination.
        /// </param>
        /// <exception cref="T:System.ArgumentNullException">
        ///     The <paramref name="info" /> parameter is null.
        /// </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">
        ///     The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
        /// </exception>
        protected SdmxNotImplementedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Not Implemented Exception";
            }
        }
    }
}