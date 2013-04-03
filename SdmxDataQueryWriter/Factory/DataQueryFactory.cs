// -----------------------------------------------------------------------
// <copyright file="DataQueryFactory.cs" company="Eurostat">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.QueryBuilder.Factory
{
    using System.Xml.Linq;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.QueryBuilder.Builder;
    using Org.Sdmxsource.Sdmx.QueryBuilder.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class DataQueryFactory : IDataQueryFactory
    {
        private const string UnknownId = "UNKNOWN";

        /// <summary>
        /// Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null will be returned
        /// </summary>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <param name="format">Format</param>
        /// <returns>DataQueryBuilder is this factory knows how to build this query format, or null if it doesn't</returns>
        public IDataQueryBuilder<T> GetDataQueryBuilder<T>(IDataQueryFormat<T> format)
        {
            if (format is QueryMessageV2Format)
            {
                IDataQueryBuilder<XDocument> dataQueryBuilder =
                    new DataQueryBuilder(new HeaderImpl(UnknownId, UnknownId), new StructureHeaderXmlBuilder());
                return dataQueryBuilder as IDataQueryBuilder<T>;
            }

            return null;
        }
    }
}
