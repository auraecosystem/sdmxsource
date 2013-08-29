// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MemoryReadableLocation.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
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