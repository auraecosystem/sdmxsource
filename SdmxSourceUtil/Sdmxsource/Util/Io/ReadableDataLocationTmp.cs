// -----------------------------------------------------------------------
// <copyright file="ReadableDataLocationTmp.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.IO;

namespace Org.Sdmxsource.Util.Io
{
    /// <summary>
    ///     Built from an InputStream - copies the data to a local temporary file, and allocates the information out as new
    ///     input streams on demand
    /// </summary>
    public class ReadableDataLocationTmp : BaseReadableDataLocation
    {
        /// <summary>
        ///     The file.
        /// </summary>
        private readonly FileInfo _file;

        /// <summary>
        ///     The delete on close.
        /// </summary>
        private bool _deleteOnClose;

        /// <summary>
        ///     The _disposed
        /// </summary>
        private bool _disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReadableDataLocationTmp" /> class.
        /// </summary>
        /// <param name="uriStr">
        ///     The uri str.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="uriStr" /> is null
        /// </exception>
        public ReadableDataLocationTmp(string uriStr)
        {
            _deleteOnClose = false;
            if (uriStr == null)
            {
                throw new ArgumentNullException("uriStr");
            }

            var uri = new Uri(uriStr);
            if (uri.IsAbsoluteUri)
            {
                if (!uri.Scheme.Equals("file"))
                {
                    _file = URIUtil.TempUriUtil.GetFileFromUri(uri);
                    _deleteOnClose = true;
                }
            }

            if (_file == null)
            {
                _file = new FileInfo(uri.LocalPath);
            }

            if (!_file.Exists)
            {
                throw new ArgumentException(InstanceFile.FullName, "uriStr");
            }

            Name = _file.Name;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReadableDataLocationTmp" /> class.
        /// </summary>
        /// <param name="inputFile">
        ///     The input file.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="inputFile" /> is null
        /// </exception>
        public ReadableDataLocationTmp(FileInfo inputFile)
        {
            _deleteOnClose = false;
            if (inputFile == null)
            {
                throw new ArgumentNullException("inputFile");
            }

            _file = inputFile;
            Name = _file.Name;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReadableDataLocationTmp" /> class.
        /// </summary>
        /// <param name="url">
        ///     The url.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     Throws ArgumentNullException
        /// </exception>
        public ReadableDataLocationTmp(Uri url)
        {
            _deleteOnClose = false;
            if (url == null)
            {
                throw new ArgumentNullException("url");
            }

            _file = URIUtil.TempUriUtil.GetFileFromUri(url);
            Name = _file.Name;
            _deleteOnClose = true;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReadableDataLocationTmp" /> class.
        /// </summary>
        /// <param name="inputStream">
        ///     The input stream.
        /// </param>
        public ReadableDataLocationTmp(Stream inputStream)
        {
            _deleteOnClose = false;
            _file = URIUtil.TempUriUtil.GetFileFromStream(inputStream);
            Name = _file.Name;
            _deleteOnClose = true;
        }

        /// <summary>
        ///     Gets the input stream.
        /// </summary>
        public override Stream InputStream
        {
            get
            {
                if (_disposed)
                {
                    throw new ObjectDisposedException(ToString());
                }

                FileStream fileStream = _file.OpenRead();
                AddDisposable(fileStream);
                return fileStream;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether to delete on close.
        /// </summary>
        protected bool DeleteOnClose
        {
            get
            {
                return _deleteOnClose;
            }

            set
            {
                _deleteOnClose = value;
            }
        }

        /// <summary>
        ///     Gets the file.
        /// </summary>
        protected FileInfo InstanceFile
        {
            get
            {
                return _file;
            }
        }

        /// <summary>
        ///     Gets the uri.
        /// </summary>
        protected Uri Uri
        {
            get
            {
                return URIUtil.GetUriFromFile(_file);
            }
        }

        /// <summary>
        ///     Returns a <see cref="T:System.String" /> that represents the current <see cref="ReadableDataLocationTmp" />.
        /// </summary>
        /// <returns>
        ///     A <see cref="T:System.String" /> that represents the current <see cref="ReadableDataLocationTmp" /> .
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public override string ToString()
        {
            return Uri.ToString();
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="dispose">
        ///     If set to true managed resources will be disposed as well.
        /// </param>
        /// <filterpriority>2</filterpriority>
        protected override void Dispose(bool dispose)
        {
            base.Dispose(dispose);
            if (!_disposed)
            {
                if (DeleteOnClose)
                {
                    InstanceFile.Refresh();
                    InstanceFile.Delete();
                }

                _disposed = true;
            }
        }
    }
}