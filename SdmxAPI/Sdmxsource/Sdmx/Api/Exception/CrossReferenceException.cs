// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceException.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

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
