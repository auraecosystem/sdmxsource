// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AbstractWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The abstract writing engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    using System.IO;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The abstract writing engine.
    /// </summary>
    public abstract class AbstractWriterEngine : IStructureWriterEngine
    {
        #region Fields

        /// <summary>
        ///     The output stream.
        /// </summary>
        private readonly Stream _outputStream;

        /// <summary>
        ///     controls if output should be pretty (indented and no duplicate namespaces)
        /// </summary>
        private readonly bool _prettyfy;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractWriterEngine"/> class.
        /// </summary>
        /// <param name="outputStream">
        /// The output stream.
        /// </param>
        /// <param name="prettyfy">
        /// controls if output should be pretty (indented and no duplicate namespaces)
        /// </param>
        protected AbstractWriterEngine(Stream outputStream, bool prettyfy)
        {
            this._outputStream = outputStream;
            this._prettyfy = prettyfy;
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The write structure.
        /// </summary>
        /// <param name="bean">
        /// The bean.
        /// </param>
        public virtual void WriteStructure(IMaintainableObject bean)
        {
            ISdmxObjects beans = new SdmxObjectsImpl();
            beans.AddIdentifiable(bean);
            this.WriteStructures(beans);
        }

        /// <summary>
        /// Writes the beans to the output location in the format specified by the implementation
        /// </summary>
        /// <param name="beans">
        /// The SDMX Objects to write
        /// </param>
        public virtual void WriteStructures(ISdmxObjects beans)
        {
            XTypedElement docV21 = this.Build(beans);

            var settings = new XmlWriterSettings();
            if (this._prettyfy)
            {
                settings.Indent = true;
                settings.NamespaceHandling = NamespaceHandling.OmitDuplicates;
            }

            using (XmlWriter xmlWriter = XmlWriter.Create(this._outputStream, settings))
            {
                XTypedServices.Save(xmlWriter, docV21.Untyped);
                xmlWriter.Flush();
            }

            this._outputStream.Flush();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Build the XSD generated class objects from the specified <paramref name="beans"/>
        /// </summary>
        /// <param name="beans">
        /// The beans.
        /// </param>
        /// <returns>
        /// the XSD generated class objects from the specified <paramref name="beans"/>
        /// </returns>
        protected internal abstract XTypedElement Build(ISdmxObjects beans);

        #endregion
    }
}