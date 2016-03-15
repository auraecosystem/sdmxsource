// -----------------------------------------------------------------------
// <copyright file="SchemaValidationException.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     The schema validation exception.
    /// </summary>
    [Serializable]
    public class SchemaValidationException : SdmxSyntaxException
    {
        /// <summary>
        ///     The serial version1 uid.
        /// </summary>
        private const long SerialVersionUid = 1L;

        /// <summary>
        /// The _validation errors
        /// </summary>
        private readonly IList<string> _validationErrors = new List<string>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SchemaValidationException" /> class.
        /// </summary>
        /// <param name="args">
        ///     The args.
        /// </param>
        public SchemaValidationException(Exception args)
            : base(args)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SchemaValidationException" /> class.
        /// </summary>
        /// <param name="errors">
        ///     The errors
        /// </param>
        public SchemaValidationException(IList<string> errors)
            : base(MergeErrors(errors))
        {
            foreach (string currentError in errors)
            {
                _validationErrors.Add(currentError);
            }
        }

        /// <summary>
        ///     Return the Validation error IList
        /// </summary>
        /// <returns>
        ///     The IList of string
        /// </returns>
        public IList<string> GetValidationErrors()
        {
            return new List<string>(this._validationErrors);
        }

        /// <summary>
        ///     Return a string based on error list parameters
        /// </summary>
        /// <param name="errors">
        ///     The list of errors
        /// </param>
        /// <returns>
        ///     The error string
        /// </returns>
        private static string MergeErrors(IList<string> errors)
        {
            var sb = new StringBuilder();

            foreach (string currentError in errors)
            {
                sb.Append(currentError);
            }

            return sb.ToString();
        }
    }
}