// -----------------------------------------------------------------------
// <copyright file="DataQueryFactory.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxDataQueryWriter.Factory
{
    using System.Xml.Linq;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class DataQueryFactory : IDataQueryFactory
    {
        
        public IDataQueryBuilder<T> GetDataQueryBuilder<T>(IDataQueryFormat<T> format)
        {
            if (format is QueryMessageV2Format)
            {
                IDataQueryBuilder<XDocument> dataQueryBuilder = new DataQueryBuilder();
                return dataQueryBuilder as IDataQueryBuilder<T>;
            }

            return null;
        }
    }
}
