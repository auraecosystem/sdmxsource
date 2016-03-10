// -----------------------------------------------------------------------
// <copyright file="ArtefactUrl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System;

    #endregion

    /// <summary>
    ///     The artefact Uri contains the url to resolve the artefact, and a boolean defining if it is a service Uri or a
    ///     structure Uri
    /// </summary>
    public class ArtefactUrl
    {
        /// <summary>
        ///     The _service url.
        /// </summary>
        private readonly bool _serviceUrl;

        /// <summary>
        ///     The _url.
        /// </summary>
        private readonly Uri _url;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ArtefactUrl" /> class.
        /// </summary>
        /// <param name="url">
        ///     The url.
        /// </param>
        /// <param name="serviceUrl">
        ///     The service url.
        /// </param>
        public ArtefactUrl(Uri url, bool serviceUrl)
        {
            this._url = url;
            this._serviceUrl = serviceUrl;
        }

        /// <summary>
        ///     Gets a value indicating whether service url.
        /// </summary>
        public bool ServiceUrl
        {
            get
            {
                return this._serviceUrl;
            }
        }

        /// <summary>
        ///     Gets the url.
        /// </summary>
        public Uri Url
        {
            get
            {
                return this._url;
            }
        }
    }
}