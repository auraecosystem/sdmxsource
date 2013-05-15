// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxNotImplementedException.cs" company="EUROSTAT">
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
//   The not implemented exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion


    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx not implemented Exception types
    /// </summary>
    [Serializable]
    public class SdmxNotImplementedException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxNotImplementedException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented))
        {
	    }

        /// <summary>
        /// Creates Exception from an Error code and some arguments
        /// </summary>
        /// <param name="code">
        /// The Exception code
        /// </param>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxNotImplementedException(ExceptionCode code, params object[] args)
            : this(null, code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from some arguments
        /// </summary>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxNotImplementedException(params object[] args)
            : this(null, ExceptionCode.Unsupported, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an Exception
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        public SdmxNotImplementedException(Exception exception)
            : this(exception, null, null)
        {
	    }

        /// <summary>
        /// Creates Exception from an Exception, an Exception code and some arguments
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
        public SdmxNotImplementedException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NotImplemented), code, args)
        {
	    }

        #endregion


        #region Public Properties

        /// <summary>
        /// Gets the error type.
        /// </summary>
	    public override string ErrorType
        {
            get
            {
                return "Unsupported Exception";
            }
	    }

        #endregion

    }
}
