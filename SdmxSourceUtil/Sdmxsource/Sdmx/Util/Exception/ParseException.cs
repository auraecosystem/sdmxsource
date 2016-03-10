// -----------------------------------------------------------------------
// <copyright file="ParseException.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Exception
{
    #region Using directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     The parse innerException.
    /// </summary>
    [Serializable]
    public class ParseException : SdmxException
    {
        /// <summary>
        ///     The action.
        /// </summary>
        private readonly DatasetActionEnumType _action;

        /// <summary>
        ///     The artifact.
        /// </summary>
        private readonly ArtifactType _artifact;

        /// <summary>
        ///     The is query.
        /// </summary>
        private readonly bool _isQuery;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ParseException" /> class.
        /// </summary>
        public ParseException()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ParseException" /> class.
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        /// <param name="action">The action.</param>
        /// <param name="isQuery">if set to <c>true</c> [is query].</param>
        /// <param name="artifact">The artifact.</param>
        /// <param name="args">The arguments.</param>
        public ParseException(
            Exception innerException, 
            DatasetActionEnumType action, 
            bool isQuery, 
            ArtifactType artifact, 
            params object[] args)
            : base(innerException, null, null, args)
        {
            this._action = action;
            this._isQuery = isQuery;
            this._artifact = artifact;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ParseException" /> class.
        ///     If the <paramref name="innerException" /> is a SdmxException - then the
        ///     error code will be used, if it is not, then InternalServerError will be used
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message that explains the reason for the exception.
        /// </param>
        /// <param name="innerException">
        ///     The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner
        ///     exception is specified.
        /// </param>
        public ParseException(string errorMessage, Exception innerException)
            : base(errorMessage, innerException)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ParseException" /> class.
        /// </summary>
        /// <param name="message">
        ///     The message that describes the error.
        /// </param>
        public ParseException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ParseException" /> class.
        ///     Initializes a new instance of the <see cref="T:System.Exception" /> class with serialized data.
        /// </summary>
        /// <param name="info">
        ///     The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the
        ///     exception being thrown.
        /// </param>
        /// <param name="context">
        ///     The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the
        ///     source or destination.
        /// </param>
        /// <exception cref="T:System.ArgumentNullException">
        ///     The <paramref name="info" /> parameter is null.
        /// </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">
        ///     The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
        /// </exception>
        protected ParseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        ///     Gets the action.
        /// </summary>
        public DatasetActionEnumType Action
        {
            get
            {
                return this._action;
            }
        }

        /// <summary>
        ///     Gets the artifact.
        /// </summary>
        public ArtifactType Artifact
        {
            get
            {
                return this._artifact;
            }
        }

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Parse Exception";
            }
        }

        /// <summary>
        ///     Gets a value indicating whether query.
        /// </summary>
        public bool Query
        {
            get
            {
                return this._isQuery;
            }
        }
    }
}