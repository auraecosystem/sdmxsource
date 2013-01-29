// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IReadableDataLocation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   ReadableDataLocation is capable of reading and re-reading the same source of data many times
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Util
{
    #region Using directives

    using System;
    using System.IO;

    #endregion

    /// <summary>
    ///     ReadableDataLocation is capable of reading and re-reading the same source of data many times
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IReadableDataLocation" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IReadableDataLocation : IDisposable
    {
        #region Public Properties

        /// <summary>
        ///     Gets a new stream. This method is guaranteed to return a new input stream on each method call.
        ///     The input stream will be reading the same underlying data source.
        /// </summary>
        Stream InputStream { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Closes (and removes if appropriate) any resources that are held open
        /// </summary>
        void Close();

        #endregion
    }
}