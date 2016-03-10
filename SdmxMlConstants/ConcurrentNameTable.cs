// -----------------------------------------------------------------------
// <copyright file="ConcurrentNameTable.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxXmlConstants
{
    using System.Xml;

    /// <summary>
    ///     A concurrent version of NameTable. It locks Add methods
    /// </summary>
    /// <seealso cref="System.Xml.NameTable" />
    public class ConcurrentNameTable : NameTable
    {
        /// <summary>
        ///     This field is used to lock Add methods
        /// </summary>
        private readonly object _lockAdd;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConcurrentNameTable" /> class.
        /// </summary>
        public ConcurrentNameTable()
        {
            this._lockAdd = new object();
        }

        /// <summary>
        ///     Atomizes the specified string and adds it to the NameTable.
        /// </summary>
        /// <param name="key">
        ///     The string to add.
        /// </param>
        /// <returns>
        ///     The atomized string or the existing string if it already exists in the NameTable.
        /// </returns>
        public override string Add(string key)
        {
            lock (this._lockAdd)
            {
                return base.Add(key);
            }
        }

        /// <summary>
        ///     Atomizes the specified string and adds it to the NameTable.
        /// </summary>
        /// <param name="key">
        ///     The character array containing the string to add.
        /// </param>
        /// <param name="start">
        ///     The zero-based index into the array specifying the first character of the string.
        /// </param>
        /// <param name="len">
        ///     The number of characters in the string.
        /// </param>
        /// <returns>
        ///     The atomized string or the existing string if it already exists in the NameTable.
        /// </returns>
        public override string Add(char[] key, int start, int len)
        {
            lock (this._lockAdd)
            {
                return base.Add(key, start, len);
            }
        }
    }
}