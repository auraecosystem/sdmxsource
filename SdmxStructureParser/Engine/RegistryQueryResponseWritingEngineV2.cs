// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RegistryQueryResponseWritingEngineV2.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The registry query response writing engine v 2.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response.V2;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The registry query response writing engine v 2.
    /// </summary>
    public class RegistryQueryResponseWritingEngineV2 : AbstractWritingEngine
    {
        #region Fields

        /// <summary>
        ///     The query structure response builder v 2.
        /// </summary>
        private readonly QueryStructureResponseBuilderV2 _queryStructureResponseBuilderV2 =
            new QueryStructureResponseBuilderV2();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RegistryQueryResponseWritingEngineV2"/> class.
        /// </summary>
        /// <param name="outputStream">
        /// The output stream.
        /// </param>
        /// <param name="prettyFy">
        /// controls if output should be pretty (indented and no duplicate namespaces)
        /// </param>
        public RegistryQueryResponseWritingEngineV2(Stream outputStream, bool prettyFy)
            : base(outputStream, prettyFy)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RegistryQueryResponseWritingEngineV2"/> class.
        /// </summary>
        /// <param name="outputStream">
        /// The output stream.
        /// </param>
        public RegistryQueryResponseWritingEngineV2(Stream outputStream)
            : base(outputStream, true)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Build the XSD generated class objects from the specified <paramref name="beans"/>
        /// </summary>
        /// <param name="beans">
        /// The sdmxObjects.
        /// </param>
        /// <returns>
        /// the XSD generated class objects from the specified <paramref name="beans"/>
        /// </returns>
        protected internal override XTypedElement Build(ISdmxObjects beans)
        {
            return this._queryStructureResponseBuilderV2.BuildSuccessResponse(beans);
        }

        #endregion
    }
}