// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataValidationManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataValidationManager is responsible for validating data read from a DataReaderEngine
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Validation
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    /// The DataValidationManager is responsible for validating data read from a DataReaderEngine
    /// </summary>
    public interface IDataValidationManager
    {
        #region Public Methods and Operators
        	
        /// <summary>
        /// Validates the data read from the DataReaderEngine 
        /// </summary>
        /// <param name="dre">
        /// The reader engine used to read the dataset.  The DataValidationManager will reset the DataReaderEngine 
        /// </param>
        /// <param name="exceptionHandler">
        /// The exception handler
        /// </param>
        /// <exception cref="SdmxSyntaxException">
        /// if the data is not syntactically valid
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        /// if the data is syntactically valid, however it contains invalid content
        /// </exception>
        void ValidateData(IDataReaderEngine dre, IExceptionHandler exceptionHandler);

        #endregion
    }
}
