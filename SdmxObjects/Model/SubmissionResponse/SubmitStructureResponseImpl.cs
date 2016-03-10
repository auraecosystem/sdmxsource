// -----------------------------------------------------------------------
// <copyright file="SubmitStructureResponseImpl.cs" company="EUROSTAT">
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
    using System;

    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse;

    /// <summary>
    ///     The submit structure response impl.
    /// </summary>
    public class SubmitStructureResponseImpl : ISubmitStructureResponse
    {
        /// <summary>
        ///     The _error list.
        /// </summary>
        private readonly IErrorList _errorList;

        /// <summary>
        ///     The _structure reference.
        /// </summary>
        private readonly IStructureReference _structureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SubmitStructureResponseImpl" /> class.
        /// </summary>
        /// <param name="structureReference">
        ///     The structure reference dataStructureObject.
        /// </param>
        /// <param name="errorList">
        ///     The error list.
        /// </param>
        /// ///
        /// <exception cref="ArgumentException">
        ///     Throws ArgumentException.
        /// </exception>
        public SubmitStructureResponseImpl(IStructureReference structureReference, IErrorList errorList)
        {
            this._structureReference = structureReference;
            this._errorList = errorList;
            if (structureReference != null && structureReference.TargetUrn == null)
            {
                throw new ArgumentException("SubmitStructureResponseImpl expects a complete IStructureReference");
            }

            if (!this.IsError)
            {
                if (structureReference == null)
                {
                    throw new ArgumentException("Sucessful SubmitStructureResponse expects a IStructureReference");
                }
            }
        }

        /// <summary>
        ///     Gets the error list.
        /// </summary>
        public virtual IErrorList ErrorList
        {
            get
            {
                return this._errorList;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether error.
        /// </summary>
        public bool IsError
        {
            get
            {
                return this._errorList != null && !this._errorList.Warning;
            }
        }

        /// <summary>
        ///     Gets the structure reference.
        /// </summary>
        public virtual IStructureReference StructureReference
        {
            get
            {
                return this._structureReference;
            }
        }
    }
}