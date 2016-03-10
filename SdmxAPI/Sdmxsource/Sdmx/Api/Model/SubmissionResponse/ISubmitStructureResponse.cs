// -----------------------------------------------------------------------
// <copyright file="ISubmitStructureResponse.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SubmissionResponse
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Created after a submission of a document to a SDMX web service
    /// </summary>
    public interface ISubmitStructureResponse
    {
        /// <summary>
        ///     Gets the list of errors, returns null if there were no errors for this response (if it was a success)
        /// </summary>
        /// <value> </value>
        IErrorList ErrorList { get; }

        /// <summary>
        ///     Gets a value indicating whether the getErrorList() returns a not null ErrorList, and the returned ErrorList is of
        ///     type error (not warning)
        /// </summary>
        /// <value> </value>
        bool IsError { get; }

        /// <summary>
        ///     Gets the structure that this response is for - this may be null if there were errors in the submission
        /// </summary>
        /// <value> </value>
        IStructureReference StructureReference { get; }
    }
}