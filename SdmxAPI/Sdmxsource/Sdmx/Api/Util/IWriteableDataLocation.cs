// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWriteableDataLocation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A WriteableDataLocation extends the capability of being able to read data by giving access to the OutputStream
//   to the source data.  This allows additional information to be written to the source
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Util
{
    #region Using directives

    using System.IO;

    #endregion

    /// <summary>
    ///     A WriteableDataLocation extends the capability of being able to read data by giving access to the OutputStream
    ///     to the source data.  This allows additional information to be written to the source
    /// </summary>
    public interface IWriteableDataLocation : IReadableDataLocation
    {
        #region Public Properties

        /// <summary>
        ///     Gets the output stream.
        /// </summary>
        Stream OutputStream { get; }

        #endregion
    }
}