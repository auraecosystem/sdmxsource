// -----------------------------------------------------------------------
// <copyright file="IFileReader.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Reader
{
    using System;
    using System.IO;

    /// <summary>
    ///     The FileReader interface.
    /// </summary>
    public interface IFileReader : IDisposable
    {
        /// <summary>
        ///     Gets the current line.  minus the prefix, if the prefix is unknown then an exception is thrown
        /// </summary>
        /// <value>
        ///     The current line.
        /// </value>
        string CurrentLine { get; }

        /// <summary>
        ///     Gets a value indicating whether the reader has flagged this to move back a line, as moving back a line does not
        ///     actually change the current line
        /// </summary>
        /// <value>
        ///     <c>true</c> if the reader has flagged this to move back a line, as moving back a line does not actually change the
        ///     current line; otherwise, <c>false</c>.
        /// </value>
        bool IsBackLine { get; }

        /// <summary>
        ///     Gets the line number of the current line, the first line being '1'.
        /// </summary>
        /// <value>
        ///     The line number.
        /// </value>
        int LineNumber { get; }

        /// <summary>
        ///     Gets the next line. Move the file pointer to the next line and returns that line.
        ///     Null is returned if there is no next line.
        ///     This method is almost the same as calling <see cref="MoveNext" /> followed by <see cref="CurrentLine" /> the
        ///     difference is if there is no next line,
        ///     the call to <see cref="CurrentLine" /> will the same result as it did prior to this call
        /// </summary>
        /// <value>
        ///     The next line.
        /// </value>
        string NextLine { get; }

        /// <summary>
        ///     Closes this instance. Close the reader and any resources associated with the reader
        /// </summary>
        void Close();

        /// <summary>
        ///     Copies the EDI file to the specified <paramref name="output" />
        /// </summary>
        /// <param name="output">
        ///     The output.
        /// </param>
        void CopyToStream(Stream output);

        /// <summary>
        ///     Moves the reader back a single line.  This can not be called to iterate backwards - it will only move back one line
        /// </summary>
        void MoveBackLine();

        /// <summary>
        ///     Moves the file pointer to the next line.
        /// </summary>
        /// <returns>false if there is no next line.</returns>
        bool MoveNext();

        /// <summary>
        ///     Move the reader back to the start of the document.
        /// </summary>
        void ResetReader();
    }
}