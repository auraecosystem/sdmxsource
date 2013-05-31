// --------------------------------------------------------------------------------------------------------------------
// <copyright file="URIUtil.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   The uri util.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.IO;
    using System.Net;

    using log4net;

    /// <summary>
    ///     The uri util.
    /// </summary>
    public class URIUtil
    {
        // SAME FOR ALL INSTANCES
        #region Static Fields

        /// <summary>
        ///     The _log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(URIUtil));

        /// <summary>
        ///     The temporary uri util.
        /// </summary>
        private static readonly URIUtil _temporaryUriUtil = new URIUtil("tmpFile");

        #endregion

        // INSTANCE SPECIFIC
        #region Fields

        /// <summary>
        ///     The file base name.
        /// </summary>
        private readonly string _fileBaseName;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="URIUtil"/> class.
        /// </summary>
        /// <param name="fileBaseName">
        /// The file base name.
        /// </param>
        private URIUtil(string fileBaseName)
        {
            ////this._fileBaseName = "tmp_file.";

            // this.deleteFilesOlderThen = deleteFilesOlderThen;
            // if(deleteFilesOlderThen > 0) {
            // task = new ScheduledTimerTask();
            // task.setDelay(deleteFilesOlderThen / 2);
            // task.setPeriod(deleteFilesOlderThen);
            // task.setRunnable(new FileDeleter());
            // } 
            // this.uriDirectory = uriDirectory;
            this._fileBaseName = fileBaseName;

            // this.overwright = overwright;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the URIUtil class which creates temporary URI locations for storing files.
        ///     <p />
        ///     Files which have been created through this which have not been modified for 24 hours, are deleted.
        /// </summary>
        /// <value> </value>
        public static URIUtil TempUriUtil
        {
            get
            {
                return _temporaryUriUtil;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a URI from the specified <paramref name="file"/>
        /// </summary>
        /// <param name="file">
        /// The file.
        /// </param>
        /// <returns>
        /// The <see cref="Uri"/>.
        /// </returns>
        public static Uri GetUriFromFile(FileInfo file)
        {
            return new Uri(file.FullName);
        }

        /// <summary>
        /// The get uri util.
        /// </summary>
        /// <param name="directoryName">
        /// The directory name.
        /// </param>
        /// <param name="fileBaseName">
        /// The file base name.
        /// </param>
        /// <param name="overwrite">
        /// The overwrite.
        /// </param>
        /// <returns>
        /// The <see cref="URIUtil"/>.
        /// </returns>
        public static URIUtil GetUriUtil(string directoryName, string fileBaseName, bool overwrite)
        {
            return new URIUtil(fileBaseName);
        }

        /// <summary>
        /// Gets a new file from <paramref name="stream"/>. The <paramref name="stream"/> is closed.
        /// </summary>
        /// <param name="stream">
        /// The input stream.
        /// </param>
        /// <returns>
        /// The <see cref="FileInfo"/>.
        /// </returns>
        public FileInfo GetFileFromStream(Stream stream)
        {
            FileInfo outputFile = this.GetTempFile();

            StreamUtil.CopyStream(stream, outputFile.OpenWrite());

            return outputFile;
        }

        /// <summary>
        /// Returns a <see cref="FileInfo"/> pointing to the downloaded <paramref name="sourceUri"/>
        /// </summary>
        /// <param name="sourceUri">
        /// The source uri.
        /// </param>
        /// <returns>
        /// The <see cref="FileInfo"/>.
        /// </returns>
        public FileInfo GetFileFromUri(Uri sourceUri)
        {
            WebRequest webRequest = WebRequest.Create(sourceUri);
            WebResponse webResponse = webRequest.GetResponse();
            return this.GetFileFromStream(webResponse.GetResponseStream());
        }

        /// <summary>
        ///     Gets a new temporary file
        /// </summary>
        /// <returns>
        ///     The <see cref="FileInfo" />.
        /// </returns>
        public FileInfo GetTempFile()
        {
            FileInfo f = FileUtil.CreateTemporaryFile(this._fileBaseName, "tmp");
            return f;
        }

        #endregion
    }
}