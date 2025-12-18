// -----------------------------------------------------------------------
// <copyright file="SdmxNotModifiedException.cs" company="EUROSTAT">
//   Date Created : 2018-06-19
//   Copyright (c) 2012, 2018 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Runtime.Serialization;

using Org.Sdmxsource.Sdmx.Api.Constants;
using SysException = System.Exception;

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    /// <inheritdoc />
    /// <summary>
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxException" />
    [Serializable]
    public class SdmxNotModifiedException : SdmxException
    {
        /// <summary>
        ///     The _SDMX error code
        /// </summary>
        private static readonly SdmxErrorCode _sdmxErrorCode =
            SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotModified);

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxNotModifiedException" />
        ///     class.
        /// </summary>
        public SdmxNotModifiedException()
            : base(_sdmxErrorCode.ErrorString, _sdmxErrorCode)
        {
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxNotModifiedException" />
        ///     class.
        ///     Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message
        /// </param>
        public SdmxNotModifiedException(string errorMessage)
            : base(errorMessage, _sdmxErrorCode)
        {
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxNotModifiedException" />
        ///     class.
        ///     Creates Exception from an error Message and initializes the property LastModified 
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message
        /// </param>
        /// <param name="lastModified"></param>
        public SdmxNotModifiedException(string errorMessage, DateTime lastModified)
            : base(errorMessage, _sdmxErrorCode)
        {
            LastModified = lastModified.ToString("yyyy-MM-dd");
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxNotModifiedException" />
        ///     class.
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
        public SdmxNotModifiedException(string errorMessage, SysException innerException)
            : base(innerException, _sdmxErrorCode, errorMessage)
        {
        }

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Api.Exception.SdmxNotModifiedException" />
        ///     class.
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
        protected SdmxNotModifiedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        ///  Gets the LastModified date as a string with format "yyyy-MM-dd"
        /// </summary>
        public string LastModified { get; }
    }
}