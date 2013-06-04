// -----------------------------------------------------------------------
// <copyright file="SdmxSyntaxException.cs" company="Microsoft">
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
// <summary>
//   The syntax exception.
// </summary>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.SyntaxError
    /// </summary>
    [Serializable]
    public class SdmxSyntaxException : SdmxException
    {

        /// <summary>
        /// Creates Exception from an exception code and some arguments
        /// </summary>
        /// <param name="code">
        /// The Exception code
        /// </param>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxSyntaxException(ExceptionCode code, params object[] args)
            : base(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// the error message
        /// </param>
        public SdmxSyntaxException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError))
        {
	    }

        /// <summary>
        /// Creates Exception from an exception
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        public SdmxSyntaxException(Exception exception)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), null, null)
        {
	    }


        /// <summary>
        /// Creates Exception from an exception and an exception code
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="exceptionCode">
        /// The exception code
        /// </param>
        public SdmxSyntaxException(Exception exception, ExceptionCode exceptionCode)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), exceptionCode, null)
        {
	    }




        /// <summary>
        /// Creates Exception from an exception and an exception code
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="exceptionCode">
        /// The exception code
        /// </param>
        /// <param name="args">
        /// The args
        /// </param>
        public SdmxSyntaxException(Exception exception, ExceptionCode exceptionCode, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SyntaxError), exceptionCode, args)
        {
        }

    }
}
