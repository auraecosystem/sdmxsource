// -----------------------------------------------------------------------
// <copyright file="DataQueryFactory.cs" company="EUROSTAT">
//   Date Created : 2013-05-27
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxQueryBuilder.
//     SdmxQueryBuilder is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxQueryBuilder is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxQueryBuilder.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
using Org.Sdmxsource.Sdmx.Structureparser;

namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory
{
    #region Using Directives

    using System.Xml.Linq;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Builder;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2;

    #endregion

    /// <summary>
    ///     The data query factory implementation.
    /// </summary>
    public class DataQueryFactory : IDataQueryFactory
    {
        /// <summary>
        ///     The unknown id.
        /// </summary>
        private const string UnknownId = "UNKNOWN";

        /// <summary>
        ///     The _data query builder rest
        /// </summary>
        private readonly DataQueryBuilderRest _dataQueryBuilderRest = new DataQueryBuilderRest();

        /// <summary>
        ///     The _default header
        /// </summary>
        private readonly IHeader _defaultHeader;

        private readonly IToolIndicator _toolIndicator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataQueryFactory" /> class.
        /// </summary>
        /// <param name="defaultHeader">The default header.</param>
        /// <param name="toolIndicator">The tool indicator.</param>
        public DataQueryFactory(IHeader defaultHeader, IToolIndicator toolIndicator)
        {
            //// TODO header factory.
            this._defaultHeader = defaultHeader;
            _toolIndicator = toolIndicator;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataQueryFactory" /> class.
        /// </summary>
        public DataQueryFactory(IToolIndicator toolIndicator)
        {
            _toolIndicator = toolIndicator;
            this._defaultHeader = new HeaderImpl(UnknownId, UnknownId);
        }

        /// <summary>
        ///     Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null
        ///     will be returned
        /// </summary>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <param name="format">The Format</param>
        /// <returns>
        ///     DataQueryBuilder is this factory knows how to build this query format, or null if it doesn't
        /// </returns>
        public IDataQueryBuilder<T> GetDataQueryBuilder<T>(IDataQueryFormat<T> format)
        {
            if (format is RestQueryFormat)
            {
                return (IDataQueryBuilder<T>)this._dataQueryBuilderRest;
            }

            if (format is QueryMessageV2Format)
            {
                IDataQueryBuilder<XDocument> dataQueryBuilder = new CommentDataQueryBuilder(this._toolIndicator,new XDocumentDataQueryBuilderV2(
                    this._defaultHeader, 
                    new StructureHeaderXmlBuilder()));
                return dataQueryBuilder as IDataQueryBuilder<T>;
            }

            return null;
        }


        public class CommentDataQueryBuilder : IDataQueryBuilder<XDocument>
        {
            private readonly IToolIndicator _toolIndicator;
            private readonly IDataQueryBuilder<XDocument> _dataQueryBuilder;

            /// <summary>
            /// Initializes a new instance of the <see cref="T:System.Object"/> class.
            /// </summary>
            public CommentDataQueryBuilder(IToolIndicator toolIndicator, IDataQueryBuilder<XDocument> dataQueryBuilder)
            {
                _toolIndicator = toolIndicator;
                this._dataQueryBuilder = dataQueryBuilder;
            }

            public XDocument BuildDataQuery(IDataQuery query)
            {
                var doc = this._dataQueryBuilder.BuildDataQuery(query);
                XComment comm = new XComment(this._toolIndicator.GetComment());
                doc.Root.FirstNode.AddBeforeSelf(comm);
                return doc;
            }
        }
    }
}