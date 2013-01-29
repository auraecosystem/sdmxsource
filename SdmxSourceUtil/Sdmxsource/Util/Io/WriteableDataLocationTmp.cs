// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WriteableDataLocationTmp.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The writeable data location tmp.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Io
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// The writeable data location tmp.
    /// </summary>
    public class WriteableDataLocationTmp : ReadableDataLocationTmp, IWriteableDataLocation
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WriteableDataLocationTmp"/> class.
        /// </summary>
        public WriteableDataLocationTmp()
            : base(URIUtil.TempUriUtil.GetTempFile())
        {
            DeleteOnClose = true;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the output stream.
        /// </summary>
        public Stream OutputStream
        {
            get
            {
                var output = this.InstanceFile.OpenWrite();
                this.AddDisposable(output);

                return output;
            }
        }

        #endregion
    }
}