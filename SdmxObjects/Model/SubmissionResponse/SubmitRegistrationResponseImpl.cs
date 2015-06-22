// -----------------------------------------------------------------------
// <copyright file="SubmitRegistrationResponseImpl.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxObjects.
// 
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.SubmissionResponse
{
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse;

    /// <summary>
    ///   The submit registration response impl.
    /// </summary>
    public class SubmitRegistrationResponseImpl : ISubmitRegistrationResponse
    {
        #region Fields

        /// <summary>
        ///   The _errors.
        /// </summary>
        private readonly IErrorList _errors;

        /// <summary>
        ///   The _registration.
        /// </summary>
        private readonly IRegistrationObject _registration;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SubmitRegistrationResponseImpl"/> class.
        /// </summary>
        /// <param name="registration">
        /// The registration. 
        /// </param>
        /// <param name="errors">
        /// The errors. 
        /// </param>
        public SubmitRegistrationResponseImpl(IRegistrationObject registration, IErrorList errors)
        {
            this._registration = registration;
            this._errors = errors;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets a value indicating whether it is an error.
        /// </summary>
        public bool IsError
        {
            get
            {
                return this._errors != null;
            }
        }

        /// <summary>
        ///   Gets the error list.
        /// </summary>
        public IErrorList ErrorList
        {
            get
            {
                return this._errors;
            }
        }

        /// <summary>
        ///   Gets the registration.
        /// </summary>
        public IRegistrationObject Registration
        {
            get
            {
                return this._registration;
            }
        }

        #endregion
    }
}