// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxReferenceException.cs" company="EUROSTAT">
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
//   The no reference exception.
// </summary>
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
