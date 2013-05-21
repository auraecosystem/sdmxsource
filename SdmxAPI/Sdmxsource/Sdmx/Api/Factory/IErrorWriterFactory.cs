// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IErrorWriterFactory.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  Plugin factory used to return error messages in the format specified
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model;

    #endregion

    /// <summary>
    /// Plugin factory used to return error messages in the format specified
    /// </summary>
    public interface IErrorWriterFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns an error writer in the format specified.  Returns null if the format is unknown by the implementation
        /// </summary>
        /// <param name="format">
        /// The format
        /// </param>
        /// <returns>
        /// Engine, or null if the format is unknown to this factory
        /// </returns>
        IErrorWriterEngine GetErrorWriterEngine(IErrorFormat format);

        #endregion

    }
}
