// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RestDataQueryFactory.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The Restdata query factory implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace SdmxQueryBuilder.Factory
{

    #region Using Directives

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using SdmxQueryBuilder.Builder;
    using SdmxQueryBuilder.Model;

    #endregion

    /// <summary>
    /// If the required format is RestQueryFormat, then will returns a builder that can build REST
    /// </summary>
    public class RestDataQueryFactory : IDataQueryFactory
    {

        #region Fields
        
        private readonly DataQueryBuilderRest _dataQueryBuilderRest = new DataQueryBuilderRest();

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Returns a DataQueryBuilder only if this factory understands the DataQueryFormat.  If the format is unknown, null will be returned
        /// </summary>
        /// <typeparam name="T">Generic type parameter</typeparam>
        /// <param name="format">Format</param>
        /// <returns>DataQueryBuilder is this factory knows how to build this query format, or null if it doesn't</returns>
        public IDataQueryBuilder<T>  GetDataQueryBuilder<T>(IDataQueryFormat<T> format)
        {
		    if(format is RestQueryFormat) 
            {
			    return (IDataQueryBuilder<T>)_dataQueryBuilderRest;
		    }
		    return null;
        }

        #endregion

    }
}
