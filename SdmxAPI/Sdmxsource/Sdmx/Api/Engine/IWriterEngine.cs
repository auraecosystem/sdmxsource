// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A WriterEngine is capable of writing messages
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    #endregion

    /// <summary>
    ///     A WriterEngine is capable of writing messages
    /// </summary>
    public interface IWriterEngine
    {
        #region Public Methods and Operators

        /// <summary>
        /// (Optional) Writes a header to the message, any missing mandatory attributes are defaulted.  If a header is required for a message, then this
        ///     call should be the first call on a WriterEngine
        ///     <p/>
        ///     If this method is not called, and a message requires a header, a default header will be generated.
        /// </summary>
        /// <param name="header">
        /// The header.
        /// </param>
        void WriteHeader(IHeader header);

        #endregion
    }
}