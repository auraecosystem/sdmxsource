// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxSemmanticException.cs" company="EUROSTAT">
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
//   The semmantic exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{

    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    /// Access exception is a specialised form of SdmxException which 
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.SemanticError
    /// </summary>
    [Serializable]
    public class SdmxSemmanticException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an exception and an error Message
        /// </summary>
        /// <param name="exception">
        /// The exception
        /// </param>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxSemmanticException(Exception exception, string errorMessage)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), errorMessage)
        {
	    }
	
	    /// <summary>
        /// Creates Exception from an exception, an exception code and some arguments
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
        public SdmxSemmanticException(Exception exception, ExceptionCode code, params object[] args)
            : base(exception, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an exception code and some arguments
        /// </summary>
        /// <param name="code">
        /// The exception code
        /// </param>
        /// <param name="args">
        /// The arguments
        /// </param>
        public SdmxSemmanticException(ExceptionCode code, params object[] args)
            : base(null, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError), code, args)
        {
	    }

        /// <summary>
        /// Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        /// The error message
        /// </param>
        public SdmxSemmanticException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.NoResultsFound))
        {
	    }

        #endregion

    }
}
