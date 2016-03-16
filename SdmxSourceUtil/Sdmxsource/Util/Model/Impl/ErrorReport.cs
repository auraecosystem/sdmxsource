// -----------------------------------------------------------------------
// <copyright file="ErrorReport.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
namespace Org.Sdmxsource.Util.Model.Impl
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web;

    #endregion

    /// <summary>
    ///     The error report.
    /// </summary>
    [Serializable]
    public class ErrorReport
    {
        /// <summary>
        ///     The chun k_ size.
        /// </summary>
        private const int ChunkSize = 1024;

        /// <summary>
        ///     The error message.
        /// </summary>
        private readonly List<string> errorMessage;

        /// <summary>
        ///     The exception.
        /// </summary>
        private readonly Exception ex;

        /// <summary>
        ///     The error messages as byte array.
        /// </summary>
        private IList<byte[]> errorMessagesAsByteArray;

        /// <summary>
        ///     The error type.
        /// </summary>
        private string errorType;

        /// <summary>
        ///     The id.
        /// </summary>
        private int id;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorReport" /> class.
        /// </summary>
        public ErrorReport()
        {
            this.errorMessagesAsByteArray = new List<byte[]>();
            this.errorMessage = new List<string>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorReport" /> class.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        private ErrorReport(Exception e)
        {
            this.errorMessagesAsByteArray = new List<byte[]>();
            this.errorMessage = new List<string>();
            this.AddErrorMessage(e);
            this.ex = e;
            this.errorMessage.Reverse();

            // TODO errorMessagesAsByteArray = su.SerializeAsChunkedByteArray(errorMessage,
            // TODO         CHUNK_SIZE);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorReport" /> class.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        private ErrorReport(string msg)
        {
            this.errorMessagesAsByteArray = new List<byte[]>();
            this.errorMessage = new List<string>();
            this.AddErrorMessage(msg);
            this.errorMessage.Reverse();

            // TODO errorMessagesAsByteArray = su.SerializeAsChunkedByteArray(errorMessage,
            // TODO         CHUNK_SIZE);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ErrorReport" /> class.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        /// <param name="e">
        ///     The e.
        /// </param>
        private ErrorReport(string msg, Exception e)
        {
            this.errorMessagesAsByteArray = new List<byte[]>();
            this.errorMessage = new List<string>();
            this.AddErrorMessage(msg, e);
            this.ex = e;
            this.errorMessage.Reverse();

            // TODO errorMessagesAsByteArray = su.SerializeAsChunkedByteArray(errorMessage,
            // TODO         CHUNK_SIZE);
        }

        /// <summary>
        ///     Gets the error message.
        /// </summary>
        public IList<string> ErrorMessage
        {
            get
            {
                return this.errorMessage;
            }
        }

        /// <summary>
        ///     Gets or sets the error type.
        /// </summary>
        public string ErrorType
        {
            get
            {
                return this.errorType;
            }

            set
            {
                this.errorType = value;
            }
        }

        /// <summary>
        ///     Gets the exception.
        /// </summary>
        public Exception Exception
        {
            get
            {
                return this.ex;
            }
        }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        public int Id
        {
            get
            {
                return this.id;
            }

            set
            {
                this.id = value;
            }
        }

        /// <summary>
        ///     Gets or sets the serialized error message.
        /// </summary>
        public IList<byte[]> SerializedErrorMessage
        {
            get
            {
                return this.errorMessagesAsByteArray;
            }

            set
            {
                this.errorMessagesAsByteArray = value;

                var messagesAsByteArray = this.errorMessagesAsByteArray;
                if (messagesAsByteArray != null && messagesAsByteArray.Count > 0)
                {
                    // TODO errorMessage = su.DeSerializeChunkedByteArray(value);
                }
            }
        }

        /// <summary>
        ///     Gets a santized error message so that all illegal characters are replaced by valid characters.
        ///     NOTE. XmlWriter already does this! DO NOT USE with XmlWriter
        /// </summary>
        public string StringForHtml
        {
            get
            {
                // Sanitizes the error message so that all illegal characters are replaced by 
                // valid characters.
                var sb = new StringBuilder();

                foreach (string currentMessage in this.errorMessage)
                {
                    sb.Append("Caused By " + HttpUtility.HtmlEncode(currentMessage));
                }

                return sb.ToString();
            }
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        /// <returns>
        ///     The <see cref="ErrorReport" />.
        /// </returns>
        public static ErrorReport Build(Exception e)
        {
            var report = new ErrorReport(e);
            return report;
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        /// <returns>
        ///     The <see cref="ErrorReport" />.
        /// </returns>
        public static ErrorReport Build(string msg)
        {
            var report = new ErrorReport(msg);
            return report;
        }

        /// <summary>
        /// Builds the <see cref="ErrorReport"/> specified <paramref name="msg"/>
        /// </summary>
        /// <param name="msg">The message.</param>
        /// <returns>The <see cref="ErrorReport" />.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="msg" /> is <see langword="null" />.</exception>
        public static ErrorReport Build(IList<string> msg)
        {
            if (msg == null)
            {
                throw new ArgumentNullException("msg");
            }

            var report = new ErrorReport();

            foreach (string currentMsg in msg)
            {
                report.AddErrorMessage(currentMsg);
            }

            return report;
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        /// <param name="e">
        ///     The e.
        /// </param>
        /// <returns>
        ///     The <see cref="ErrorReport" />.
        /// </returns>
        public static ErrorReport Build(string msg, Exception e)
        {
            var report = new ErrorReport(msg, e);
            return report;
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            var sb = new StringBuilder();

            foreach (string currentMessage in this.errorMessage)
            {
                sb.Append(currentMessage);
            }

            return sb.ToString();
        }

        /// <summary>
        ///     The add error message.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        private void AddErrorMessage(Exception e)
        {
            if (e != null)
            {
                string errorMessageStr = e.Message;
                if (string.IsNullOrEmpty(errorMessageStr))
                {
                    this.errorMessage.Add("Error message is empty");
                }
                else
                {
                    string[] currentErrors = Regex.Split(errorMessageStr, Environment.NewLine);
                    foreach (string currentError in currentErrors)
                    {
                        this.errorMessage.Add(currentError);
                    }
                }

                this.AddErrorMessage(e.InnerException);
            }
        }

        /// <summary>
        ///     The add error message.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        private void AddErrorMessage(string msg)
        {
            this.errorMessage.Add(msg);
        }

        /// <summary>
        ///     The add error message.
        /// </summary>
        /// <param name="msg">
        ///     The msg.
        /// </param>
        /// <param name="e">
        ///     The e.
        /// </param>
        private void AddErrorMessage(string msg, Exception e)
        {
            if (e != null)
            {
                this.errorMessage.Add(msg + ": " + e.Message);
                this.AddErrorMessage(e.InnerException);
            }
        }

        // TODO private static readonly SerializeUtil<List<String>> su = new SerializeUtil<List<String>>();

        // DEFAULT CONSTRUCTOR
    }
}