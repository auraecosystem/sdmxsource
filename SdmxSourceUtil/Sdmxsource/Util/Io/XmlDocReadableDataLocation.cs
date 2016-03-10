// -----------------------------------------------------------------------
// <copyright file="XmlDocReadableDataLocation.cs" company="EUROSTAT">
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
    using System.IO;
    using System.Text;
    using System.Xml;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     A <see cref="IReadableDataLocation" /> implementation that reads data from a
    /// </summary>
    public class XmlDocReadableDataLocation : BaseReadableDataLocation
    {
        /// <summary>
        ///     The contents of the input document <see cref="XmlNode" /> or <see cref="XmlDocument" /> document
        /// </summary>
        private readonly byte[] _document;

        /// <summary>
        ///     Initializes a new instance of the <see cref="XmlDocReadableDataLocation" /> class.
        /// </summary>
        /// <param name="document">
        ///     The input <see cref="XmlNode" /> or <see cref="XmlDocument" /> document.
        /// </param>
        public XmlDocReadableDataLocation(XmlNode document)
        {
            this._document = Encoding.UTF8.GetBytes(document.OuterXml);
        }

        /// <summary>
        ///     This methods is guaranteed to return a new input stream on each method call.
        ///     The input stream will be reading the same underlying data source.
        /// </summary>
        public override Stream InputStream
        {
            get
            {
                var stream = new MemoryStream(this._document);
                this.AddDisposable(stream);
                return stream;
            }
        }
    }
}