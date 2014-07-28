// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileReaderImpl.cs" company="Eurostat">
//   Date Created : 2014-07-25
//   //   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The file reader impl.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.EdiParser.Engine.Reader
{
    using System;
    using System.IO;
    using System.Text;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Reader;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Util.Text;

    /// <summary>
    /// The file reader impl.
    /// </summary>
    public class FileReaderImpl : IFileReader, IDisposable
    {
        #region Static Fields

        /// <summary>
        /// The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(FileReaderImpl));

        #endregion

        #region Fields

        /// <summary>
        /// The back line.
        /// </summary>
        protected bool backLine;

        /// <summary>
        /// The current line.
        /// </summary>
        protected string currentLine;

        /// <summary>
        /// The data file.
        /// </summary>
        protected IReadableDataLocation dataFile;

        /// <summary>
        /// The file position.
        /// </summary>
        protected int filePosition;

        /// <summary>
        /// The charset.
        /// </summary>
        private readonly Encoding _charset;

        /// <summary>
        /// The end index.
        /// </summary>
        private readonly int _endIndex = -1;

        /// <summary>
        /// The end of line tag.
        /// </summary>
        private readonly string _endOfLineTag;

        /// <summary>
        /// The start index.
        /// </summary>
        private readonly int _startIndex = -1;

        /// <summary>
        /// The _disposed.
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// The scanner.
        /// </summary>
        private Scanner _scanner;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FileReaderImpl"/> class.
        /// </summary>
        /// <param name="dataFile">
        /// The data file.
        /// </param>
        /// <param name="endOfLineTag">
        /// The end of line tag.
        /// </param>
        public FileReaderImpl(IReadableDataLocation dataFile, string endOfLineTag)
        {
            this.dataFile = dataFile;
            this._endOfLineTag = endOfLineTag;
            this.ResetReader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FileReaderImpl"/> class.
        /// </summary>
        /// <param name="dataFile">
        /// The data file.
        /// </param>
        /// <param name="endOfLineTag">
        /// The end of line tag.
        /// </param>
        /// <param name="charset">
        /// The charset.
        /// </param>
        public FileReaderImpl(IReadableDataLocation dataFile, string endOfLineTag, Encoding charset)
        {
            this.dataFile = dataFile;
            this._endOfLineTag = endOfLineTag;
            this._charset = charset;
            this.ResetReader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FileReaderImpl"/> class.
        /// </summary>
        /// <param name="dataFile">
        /// The data file.
        /// </param>
        /// <param name="endOfLineTag">
        /// The end of line tag.
        /// </param>
        /// <param name="startindex">
        /// The start index.
        /// </param>
        /// <param name="endIndex">
        /// The end index.
        /// </param>
        public FileReaderImpl(IReadableDataLocation dataFile, string endOfLineTag, int startindex, int endIndex)
        {
            this.dataFile = dataFile;
            this._endOfLineTag = endOfLineTag;
            this._startIndex = startindex;
            this._endIndex = endIndex;
            this.ResetReader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FileReaderImpl"/> class.
        /// </summary>
        /// <param name="dataFile">
        /// The data file.
        /// </param>
        /// <param name="endOfLineTag">
        /// The end of line tag.
        /// </param>
        /// <param name="startindex">
        /// The start index.
        /// </param>
        /// <param name="endIndex">
        /// The end index.
        /// </param>
        /// <param name="charset">
        /// The character set.
        /// </param>
        public FileReaderImpl(IReadableDataLocation dataFile, string endOfLineTag, int startindex, int endIndex, Encoding charset)
        {
            this.dataFile = dataFile;
            this._endOfLineTag = endOfLineTag;
            this._startIndex = startindex;
            this._endIndex = endIndex;
            this._charset = charset;
            this.ResetReader();
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the current line.  minus the prefix, if the prefix is unknown then an exception is thrown
        /// </summary>
        /// <value>
        ///     The current line.
        /// </value>
        public string CurrentLine
        {
            get
            {
                return this.currentLine;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the reader has flagged this to move back a line, as moving back a line does not
        ///     actually change the current line
        /// </summary>
        /// <value>
        ///     <c>true</c> if the reader has flagged this to move back a line, as moving back a line does not actually change the
        ///     current line; otherwise, <c>false</c>.
        /// </value>
        public bool IsBackLine
        {
            get
            {
                return this.backLine;
            }
        }

        /// <summary>
        ///     Gets the line number of the current line, the first line being '1'.
        /// </summary>
        /// <value>
        ///     The line number.
        /// </value>
        public int LineNumber
        {
            get
            {
                return this.filePosition;
            }
        }

        /// <summary>
        ///     Gets the next line. Move the file pointer to the next line and returns that line.
        ///     Null is returned if there is no next line.
        ///     This method is almost the same as calling <see cref="IFileReader.MoveNext" /> followed by
        ///     <see cref="IFileReader.CurrentLine" /> the
        ///     difference is if there is no next line,
        ///     the call to <see cref="IFileReader.CurrentLine" /> will the same result as it did prior to this call
        /// </summary>
        /// <value>
        ///     The next line.
        /// </value>
        public string NextLine
        {
            get
            {
                if (this.backLine)
                {
                    this.backLine = false;
                    return this.currentLine;
                }

                if (this.MoveNext())
                {
                    return this.CurrentLine;
                }

                return null;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Closes this instance. Close the reader and any resources associated with the reader
        /// </summary>
        public void Close()
        {
            this.Dispose();
        }

        /// <summary>
        /// Copies the EDI file to the specified <paramref name="output"/>
        /// </summary>
        /// <param name="output">
        /// The output.
        /// </param>
        public void CopyToStream(Stream output)
        {
            StreamUtil.CopyStream(this.dataFile.InputStream, output);
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     Moves the reader back a single line.  This can not be called to iterate backwards - it will only move back one line
        /// </summary>
        public void MoveBackLine()
        {
            this.backLine = true;
        }

        /// <summary>
        /// The move next.
        /// </summary>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool MoveNext()
        {
            if (this.filePosition == this._endIndex)
            {
                this.currentLine = null;
                return false;
            }

            if (this._scanner.HasNext())
            {
                this.filePosition++;
                this.currentLine = this._scanner.Next();
                _log.Debug("Move Next : " + this.currentLine);
            }
            else
            {
                this.currentLine = null;
            }

            this.CleanLine();
            return !string.IsNullOrEmpty(this.currentLine);
        }

        /// <summary>
        ///     Resets the reader to the start of the file
        /// </summary>
        public void ResetReader()
        {
            if (this._scanner != null)
            {
                this._scanner.Close();
            }

            this._scanner = new Scanner(this.dataFile.InputStream, this._charset);

            this._scanner.UseDelimiter(this._endOfLineTag);
            this.filePosition = 0;
            if (this._startIndex > 0)
            {
                while (this.filePosition != this._startIndex)
                {
                    this.MoveNext();
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed">
        /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool managed)
        {
            if (this._disposed)
            {
                return;
            }

            if (managed)
            {
                this._scanner.Close();
            }

            this._disposed = true;
        }

        /// <summary>
        /// The clean line.
        /// </summary>
        private void CleanLine()
        {
            if (this.currentLine != null)
            {
                this.currentLine = this.currentLine.Replace("\\u000A", string.Empty); // Removes all new-line characters 
                this.currentLine = this.currentLine.Replace("\\u000D", string.Empty); // Removes all carriage-return characters
            }
        }

        #endregion
    }
}