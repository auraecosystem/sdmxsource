// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IErrorWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  Writes Throwable messsages to the output stream, in the format defined by the implementation
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Engine
{

    #region Using directives

    using System;
    using System.IO;

    #endregion

    /// <summary>
    /// Writes Throwable messsages to the output stream, in the format defined by the implementation
    /// </summary>
    public interface IErrorWriterEngine
    {
        #region Public Methods and Operators

        /// <summary>
        /// Writes an error to the output stream
        /// </summary>
        /// <param name="ex">
        /// The error to write
        /// </param>
        /// <param name="outPutStream">
        /// The output stream to write to
        /// </param>
        /// <returns>
        /// The HTTP Status code
        /// </returns>
        int WriteError(Exception ex, Stream outPutStream);

        #endregion

    }
}
