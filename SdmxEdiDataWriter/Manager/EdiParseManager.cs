namespace Org.Sdmxsource.Sdmx.EdiParser.Manager
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Engine;
    using Org.Sdmxsource.Sdmx.EdiParser.Model;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    /// The EDI parse manager.
    /// </summary>
    public class EdiParseManager : IEdiParseManager
    {
        private readonly IWriteableDataLocationFactory _writeableDataLocationFactory;

        private readonly IEdiParseEngine _ediParseEngine;
        private IEdiStructureWriterEngine ediStructureEngine;

        public EdiParseManager() : this(null, null)
        {
        }

        public EdiParseManager(IWriteableDataLocationFactory writeableDataLocationFactory, IEdiParseEngine parseEngine )
        {
            _writeableDataLocationFactory = writeableDataLocationFactory ?? new WriteableDataLocationFactory();
            _ediParseEngine =parseEngine ??  new EdiParseEngine();
        }

        /// <summary>
        /// Writes the <paramref name="objects"/> contents out as EDI-TS to the <paramref name="output"/>
        /// </summary>
        /// <param name="objects">The objects.</param>
        /// <param name="output">The output.</param>
        public void WriteToEdi(ISdmxObjects objects, Stream output)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Processes an EDI message and returns a workspace containing the SDMX structures and data that were contained in the message
        /// </summary>
        /// <param name="ediMessageLocation">
        /// The EDI message location.
        /// </param>
        /// <returns>
        /// The <see cref="IEdiWorkspace"/>.
        /// </returns>
        public IEdiWorkspace ParseEdiMessage(IReadableDataLocation ediMessageLocation)
        {
            return new EdiWorkspace(ediMessageLocation, this._writeableDataLocationFactory, this._ediParseEngine);
        }
    }
}