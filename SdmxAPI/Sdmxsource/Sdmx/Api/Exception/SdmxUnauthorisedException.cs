// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxUnauthorisedException.cs" company="EUROSTAT">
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
//   The unauthorized exception.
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
    /// has a fixed Sdmx Exception type of SdmxErrorCodeEnumType.Unauthorised
    /// </summary>
    [Serializable]
    public class SdmxUnauthorisedException : SdmxException
    {

        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from an error Message
	    /// </summary>
        /// <param name="errorMessage">
	    /// The error message
	    /// </param>
        public SdmxUnauthorisedException(string errorMessage)
            : base(errorMessage, SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.Unauthorised))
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
        public SdmxUnauthorisedException(ExceptionCode code, params object[] args)
            : base(SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.Unauthorised), code, args)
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
                return "Security Exception";
            }
        }

        #endregion
    }
}
