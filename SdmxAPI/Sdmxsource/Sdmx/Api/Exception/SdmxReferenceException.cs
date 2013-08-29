// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxReferenceException.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{

    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    /// A reference exception is thrown when a cross referenced structure can not be resolved
    /// </summary>
    [Serializable]
    public class SdmxReferenceException : SdmxSemmanticException
    {

        #region Fields

        private readonly IIdentifiableObject _referencedFrom;
        private readonly IStructureReference _referenceTo;

        #endregion


        #region Constructors and Destructors

        /// <summary>
        /// Creates Exception from a reference to
        /// </summary>
        /// <param name="referenceTo">
        /// The reference to
        /// </param>
        public SdmxReferenceException(IStructureReference referenceTo)
            : base(GetErrorString(null, referenceTo))
        {
            this._referenceTo = referenceTo;
        }

        /// <summary>
        /// Creates Exception from a reference from and a reference to
        /// </summary>
        /// <param name="referencedFrom">
        /// The reference from
        /// </param>
        /// <param name="referenceTo">
        /// The reference to
        /// </param>
        public SdmxReferenceException(IIdentifiableObject referencedFrom, IStructureReference referenceTo)
            : base(GetErrorString(referencedFrom, referenceTo))
        {
            this._referencedFrom = referencedFrom;
            this._referenceTo = referenceTo;
        }

        #endregion


        #region Public Properties

        /// <summary>
        /// Get the referenced from
        /// </summary>
        public IIdentifiableObject ReferencedFrom
        {
            get
            {
                return this._referencedFrom;
            }
        }

        /// <summary>
        /// Get the reference to
        /// </summary>
        public IStructureReference ReferenceTo
        {
            get
            {
                return this._referenceTo;
            }
        }

        #endregion


        #region Methods

        /// <summary>
        /// Get an error string based on IIdentifiableObject and IStructureReference parameters
        /// </summary>
        /// <param name="referencedFrom">
        /// The reference from
        /// </param>
        /// <param name="referenceTo">
        /// The reference to
        /// </param>
        /// <returns>
        /// The error string
        /// </returns>
        private static string GetErrorString(IIdentifiableObject referencedFrom, IStructureReference referenceTo)
        {
            if (referencedFrom == null)
            {
                return "Can not resolve reference to  '" + referenceTo + "'";
            }
            else
            {
                return "Can not resolve reference from '" + referencedFrom + "' to  '" + referenceTo + "'";
            }
        }

        #endregion

    }
}
