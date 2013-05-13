// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceException.cs" company="EUROSTAT">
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
//   The cross reference exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    /// Creates a reference exception from a cross reference that could not be resolved in the system
    /// </summary>
    public class CrossReferenceException : SdmxSemmanticException
    {

        #region Fields

        private readonly ICrossReference _crossReference;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// 
        /// </summary>
        /// <param name="crossReference">
        /// The cross reference
        /// </param>
        public CrossReferenceException(ICrossReference crossReference)
            : base(ExceptionCode.ReferenceErrorUnresolvable, crossReference.ReferencedFrom.GetParent<IIdentifiableObject>(true).Urn, crossReference.TargetUrn)
        {
		    this._crossReference = crossReference;
	    }

        #endregion


        #region Public Properties

    	/**
	     * Returns the cross reference that could not be resolved
	     * @return
	     */
	    public ICrossReference CrossReference 
        {
            get
            {
                return this._crossReference;
            }
	    }


	    public override string ErrorType 
        {
            get
            {
		        return "Reference Exception";
            }
	    }

        #endregion

    }
}
