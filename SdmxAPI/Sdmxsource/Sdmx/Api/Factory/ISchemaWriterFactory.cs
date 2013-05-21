// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISchemaWriterFactory.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  Returns a SchemaWriterEngine if it understands the SchemaFormat
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Factory
{

    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;

    #endregion

    /// <summary>
    /// Returns a SchemaWriterEngine if it understands the SchemaFormat
    /// </summary>
    public interface ISchemaWriterFactory
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the SchemaWriterEngine that can write schema in the given format, returns null if the format is unknown to this factory
        /// </summary>
        /// <param name="format">
        /// The format to write the schema in
        /// </param>
        /// <returns>
        /// The schema writer engine
        /// </returns>
        ISchemaWriterEngine GetSchemaWriterEngine(ISchemaFormat format);

        #endregion
    }
}
