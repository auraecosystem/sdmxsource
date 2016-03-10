// -----------------------------------------------------------------------
// <copyright file="IDataValidationManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Validation
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     The DataValidationManager is responsible for validating data read from a DataReaderEngine
    /// </summary>
    public interface IDataValidationManager
    {
        /// <summary>
        ///     Validates the data read from the DataReaderEngine
        /// </summary>
        /// <param name="dre">
        ///     The reader engine used to read the dataset.  The DataValidationManager will reset the DataReaderEngine
        /// </param>
        /// <param name="exceptionHandler">
        ///     The exception handler
        /// </param>
        /// <exception cref="SdmxSyntaxException">
        ///     if the data is not syntactically valid
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     if the data is syntactically valid, however it contains invalid content
        /// </exception>
        void ValidateData(IDataReaderEngine dre, IExceptionHandler exceptionHandler);
    }
}