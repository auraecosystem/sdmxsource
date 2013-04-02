// -----------------------------------------------------------------------
// <copyright file="DataQueryBuilderManager.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace SdmxDataQueryWriter.Manager
{
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    using SdmxDataQueryWriter.Factory;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class DataQueryBuilderManager : IDataQueryBuilderManager
    {
        private readonly IDataQueryFactory _dataDataQueryFactory;

        public DataQueryBuilderManager(IDataQueryFactory dataQueryFactory)
        {
            this._dataDataQueryFactory = dataQueryFactory;
        }
        
        public T BuildDataQuery<T>(IDataQuery dataQuery, IDataQueryFormat<T> dataQueryFormat)
        {
            var builder = _dataDataQueryFactory.GetDataQueryBuilder(dataQueryFormat);
            if (builder != null)
            {
                return builder.BuildDataQuery(dataQuery);
            }

            return default(T);
        }
    }
}
