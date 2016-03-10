// -----------------------------------------------------------------------
// <copyright file="MemoryReadableLocation.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.IO;
    using System.Net;

    /// <summary>
    ///     Memory based buffer
    /// </summary>
    public class MemoryReadableLocation : BaseReadableDataLocation
    {
        /// <summary>
        ///     The buffer.
        /// </summary>
        private readonly byte[] _buffer;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MemoryReadableLocation" /> class.
        /// </summary>
        /// <param name="buffer">
        ///     The buffer.
        /// </param>
        public MemoryReadableLocation(byte[] buffer)
            : this(buffer, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MemoryReadableLocation" /> class.
        /// </summary>
        /// <param name="buffer">
        ///     The buffer.
        /// </param>
        /// ///
        /// <param name="name">
        ///     The name.
        /// </param>
        public MemoryReadableLocation(byte[] buffer, string name)
        {
            this._buffer = buffer;
            this.Name = name;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MemoryReadableLocation" /> class.
        /// </summary>
        /// <param name="uriStr">The URI string.</param>
        /// <exception cref="System.ArgumentNullException">Can not create StreamSourceData - uriStr can not be null</exception>
        public MemoryReadableLocation(string uriStr)
        {
            if (uriStr == null)
            {
                throw new ArgumentNullException("uriStr", "Can not create StreamSourceData - uriStr can not be null");
            }

            this.Name = uriStr;
            try
            {
                Uri uri = new Uri(uriStr);
                if (uri.IsAbsoluteUri)
                {
                    if (!uri.IsFile)
                    {
                        _buffer = StreamUtil.ToByteArray(URLUtil.GetInputStream(uri.AbsolutePath));
                    }
                    else
                    {
                        _buffer = FileUtil.ReadFileAsBytes(uri.LocalPath);
                    }
                }
            }
            catch (UriFormatException e)
            {
                Console.Error.WriteLine(e.StackTrace);
            }
            catch (WebException e)
            {
                Console.Error.WriteLine(e.StackTrace);
            }
        }

        /// <summary>
        ///     Gets a guaranteed new input stream on each Property call.
        ///     The input stream will be reading the same underlying data source.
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
    }
}