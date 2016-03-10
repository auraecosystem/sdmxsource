// -----------------------------------------------------------------------
// <copyright file="FileReadableDataLocation.cs" company="EUROSTAT">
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

    /// <summary>
    ///     The readable data location stream.
    /// </summary>
    public class FileReadableDataLocation : BaseReadableDataLocation
    {
        /// <summary>
        ///     The input file.
        /// </summary>
        private readonly FileInfo _file;

        /// <summary>
        ///     Initializes a new instance of the <see cref="FileReadableDataLocation" /> class.
        /// </summary>
        /// <param name="fileName">
        ///     The file name.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="fileName" />
        ///     is null
        /// </exception>
        public FileReadableDataLocation(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException("fileName");
            }

            this._file = new FileInfo(fileName);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="FileReadableDataLocation" /> class.
        /// </summary>
        /// <param name="file">
        ///     The input file.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="file" />
        ///     is null
        /// </exception>
        public FileReadableDataLocation(FileInfo file)
        {
            if (file == null)
            {
                throw new ArgumentNullException("file");
            }

            this._file = file;
        }

        /// <summary>
        ///     Gets a new input stream on each method call.
        ///     The input stream will be reading the same underlying data source.
        /// </summary>
        public override Stream InputStream
        {
            get
            {
                FileStream fileStream = this._file.OpenRead();
                this.AddDisposable(fileStream);
                return fileStream;
            }
        }
    }
}