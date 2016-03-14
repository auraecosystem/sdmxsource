// -----------------------------------------------------------------------
// <copyright file="DataQueryFactory.cs" company="EUROSTAT">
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
        /// The _data query builder rest
        /// </summary>
        private readonly DataQueryBuilderRest _dataQueryBuilderRest = new DataQueryBuilderRest();

        /// <summary>
        ///     The _default header
        /// </summary>
        private readonly IHeader _defaultHeader;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataQueryFactory" /> class.
        /// </summary>
        /// <param name="defaultHeader">The default header.</param>
        public DataQueryFactory(IHeader defaultHeader)
        {
            //// TODO header factory.
            this._defaultHeader = defaultHeader;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataQueryFactory" /> class.
        /// </summary>
        public DataQueryFactory()
        {
            this._defaultHeader = new HeaderImpl(UnknownId, UnknownId);
        }

        /// <summary>
        /// Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null
        /// will be returned
        /// </summary>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <param name="format">The Format</param>
        /// <returns>
        /// DataQueryBuilder is this factory knows how to build this query format, or null if it doesn't
        /// </returns>
        public IDataQueryBuilder<T> GetDataQueryBuilder<T>(IDataQueryFormat<T> format)
        {
            if (format is RestQueryFormat)
            {
                return (IDataQueryBuilder<T>)this._dataQueryBuilderRest;
            }

            if (format is QueryMessageV2Format)
            {
                IDataQueryBuilder<XDocument> dataQueryBuilder = new XDocumentDataQueryBuilderV2(
                    this._defaultHeader, 
                    new StructureHeaderXmlBuilder());
                return dataQueryBuilder as IDataQueryBuilder<T>;
            }

            return null;
        }
    }
}