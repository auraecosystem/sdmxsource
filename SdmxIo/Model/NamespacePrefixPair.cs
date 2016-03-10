// -----------------------------------------------------------------------
// <copyright file="NamespacePrefixPair.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxParseBase.Model
{
    using System;

    /// <summary>
    ///     This class holds a namespace and prefix pair
    /// </summary>
    public class NamespacePrefixPair
    {
        /// <summary>
        ///     The empty
        /// </summary>
        private static readonly NamespacePrefixPair _empty = new NamespacePrefixPair();

        /// <summary>
        ///     The namespace.
        /// </summary>
        private readonly string _namespace;

        /// <summary>
        ///     The prefix.
        /// </summary>
        private readonly string _prefix;

        /// <summary>
        ///     Initializes a new instance of the <see cref="NamespacePrefixPair" /> class.
        /// </summary>
        /// <param name="ns">
        ///     The namespace
        /// </param>
        /// <param name="prefix">
        ///     The prefix.
        /// </param>
        public NamespacePrefixPair(Uri ns, string prefix)
        {
            this._namespace = ns != null ? ns.OriginalString : null;
            this._prefix = prefix;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NamespacePrefixPair" /> class.
        /// </summary>
        /// <param name="ns">
        ///     The namespace
        /// </param>
        /// <param name="prefix">
        ///     The prefix.
        /// </param>
        public NamespacePrefixPair(string ns, string prefix)
            : this(new Uri(ns), prefix)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NamespacePrefixPair" /> class.
        /// </summary>
        /// <param name="prefix">
        ///     The prefix.
        /// </param>
        public NamespacePrefixPair(string prefix)
        {
            this._prefix = prefix;
        }

        /// <summary>
        ///     Prevents a default instance of the <see cref="NamespacePrefixPair" /> class from being created.
        /// </summary>
        private NamespacePrefixPair()
        {
        }

        /// <summary>
        ///     Gets an empty <see cref="NamespacePrefixPair" />
        /// </summary>
        public static NamespacePrefixPair Empty
        {
            get
            {
                return _empty;
            }
        }

        /// <summary>
        ///     Gets the namespace
        /// </summary>
        public string NS
        {
            get
            {
                return this._namespace;
            }
        }

        /// <summary>
        ///     Gets the prefix.
        /// </summary>
        public string Prefix
        {
            get
            {
                return this._prefix;
            }
        }
    }
}