// -----------------------------------------------------------------------
// <copyright file="SubmitRegistrationResponseImpl.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.SubmissionResponse
{
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse;

    /// <summary>
    ///     The submit registration response impl.
    /// </summary>
    public class SubmitRegistrationResponseImpl : ISubmitRegistrationResponse
    {
        /// <summary>
        ///     The _errors.
        /// </summary>
        private readonly IErrorList _errors;

        /// <summary>
        ///     The _registration.
        /// </summary>
        private readonly IRegistrationObject _registration;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubmitRegistrationResponseImpl" /> class.
        /// </summary>
        /// <param name="registration">
        ///     The registration.
        /// </param>
        /// <param name="errors">
        ///     The errors.
        /// </param>
        public SubmitRegistrationResponseImpl(IRegistrationObject registration, IErrorList errors)
        {
            this._registration = registration;
            this._errors = errors;
        }

        /// <summary>
        ///     Gets the error list.
        /// </summary>
        public IErrorList ErrorList
        {
            get
            {
                return this._errors;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether it is an error.
        /// </summary>
        public bool IsError
        {
            get
            {
                return this._errors != null;
            }
        }

        /// <summary>
        ///     Gets the registration.
        /// </summary>
        public IRegistrationObject Registration
        {
            get
            {
                return this._registration;
            }
        }
    }
}