// -----------------------------------------------------------------------
// <copyright file="AvailabilityQueryMetadataCore.cs" company="EUROSTAT">
//   Date Created : 2021-08-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// Holds the query metadata for the availability requests.
    /// </summary>
    public class AvailabilityQueryMetadataCore : IObjectQueryMetadata
    {
        /// <summary>
        ///     The is return latest
        /// </summary>
        protected bool IsReturnLatestHolder;

        /// <summary>
        ///     Flag to return stable version
        /// </summary>
        protected bool IsReturnStableHolder;

        /// <summary>
        ///     Flag to return stubs
        /// </summary>
        protected bool IsReturnStubHolder;

        /// <summary>
        /// Initializes a new instance of the <see cref="AvailabilityQueryMetadataCore"/> class with default values.
        /// </summary>
        public AvailabilityQueryMetadataCore()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AvailabilityQueryMetadataCore"/> class, by parsing the query string
        /// </summary>
        /// <param name="querystring"></param>
        public AvailabilityQueryMetadataCore(string[] querystring)
        {
            ParserQuerystring(querystring);
        }

        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the latest versions of the given artefacts
        /// </summary>
        public bool IsReturnLatest
        {
            get
            {
                return this.IsReturnLatestHolder;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the stable versions of the given artefacts
        /// </summary>
        public bool IsReturnStable
        {
            get
            {
                return this.IsReturnStableHolder;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this is a query for all of the stable versions of the given artefacts
        /// </summary>
        public bool IsReturnStub
        {
            get
            {
                return this.IsReturnStubHolder;
            }
        }

        /// <summary>
        ///     Parsers the querystring.
        /// </summary>
        /// <param name="querystring">The querystring.</param>
        private void ParserQuerystring(string[] querystring)
        {
            if (querystring.Length > 4)
            {
                string version = querystring[4];
                if (version.Equals("~"))
                {
                    this.IsReturnLatestHolder = true;
                }
                else if (version.Equals("+"))
                {
                    this.IsReturnLatestHolder = true;
                    this.IsReturnStableHolder = true;
                }
            }
        }
    }
}
