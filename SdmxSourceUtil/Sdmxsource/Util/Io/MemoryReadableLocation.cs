// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MemoryReadableLocation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Memory based buffer
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Io
{
    using System.IO;

    /// <summary>
    /// Memory based buffer
    /// </summary>
    public class MemoryReadableLocation : BaseReadableDataLocation
    {
        #region Fields

        /// <summary>
        /// The buffer.
        /// </summary>
        private readonly byte[] _buffer;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MemoryReadableLocation"/> class.
        /// </summary>
        /// <param name="buffer">
        /// The buffer. 
        /// </param>
        public MemoryReadableLocation(byte[] buffer)
        {
            this._buffer = buffer;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets a guaranteed new input stream on each Property call.  
        /// The input stream will be reading the same underlying data source.
        /// </summary>
        public override Stream InputStream
        {
            get
            {
                var memoryStream = new MemoryStream(this._buffer);
                this.AddDisposable(memoryStream);
                return memoryStream;
            }
        }

        #endregion
    }
}