// -----------------------------------------------------------------------
// <copyright file="HeaderHelper.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization
{
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The header helper.
    /// </summary>
    public class HeaderHelper
    {
        /// <summary>
        ///     The Unknown id.
        /// </summary>
        private const string UnknownId = "Unknown";

        /// <summary>
        ///     The instance.
        /// </summary>
        private static readonly HeaderHelper _instance = new HeaderHelper();

        /// <summary>
        ///     The header manager. TODO
        /// </summary>
        private readonly IHeaderRetrievalManager _headerManager = null;

        /// <summary>
        ///     Prevents a default instance of the <see cref="HeaderHelper" /> class from being created.
        /// </summary>
        private HeaderHelper()
        {
        }

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        public static HeaderHelper Instance
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        ///     Gets the receiver Id for this message
        /// </summary>
        public string ReceiverId
        {
            get
            {
                if (this._headerManager != null && this._headerManager.Header != null
                    && ObjectUtil.ValidCollection(this._headerManager.Header.Receiver))
                {
                    return this._headerManager.Header.Receiver[0].Id;
                }

                return UnknownId;
            }
        }

        /// <summary>
        ///     Gets the sender Id for this message
        /// </summary>
        public string SenderId
        {
            get
            {
                if (this._headerManager != null && this._headerManager.Header != null)
                {
                    string retVal = this._headerManager.Header.Sender.Id;
                    if (retVal != null)
                    {
                        return retVal;
                    }
                }

                return UnknownId;
            }
        }
    }
}