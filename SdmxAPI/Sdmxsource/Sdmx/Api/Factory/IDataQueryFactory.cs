// -----------------------------------------------------------------------
// <copyright file="IDataQueryFactory.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Factory
{

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;

    /// <summary>
    /// A DataQueryFactory is responsible fore creating a DataQueryBuilder that build a query that can be used for services external to the SdmxSource framework
    /// </summary>
    public interface IDataQueryFactory
    {
        /// <summary>
        /// Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null will be returned
        /// </summary>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <param name="format">Format</param>
        /// <returns>DataQueryBuilder is this factory knows how to build this query format, or null if it doesn't</returns>
        IDataQueryBuilder<T> GetDataQueryBuilder<T>(IDataQueryFormat<T> format);
    }
}
