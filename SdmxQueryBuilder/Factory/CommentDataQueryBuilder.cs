

namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory
{
    using System.Xml.Linq;
    using Api.Builder;
    using Api.Model.Data.Query;

    using Org.Sdmxsource.Sdmx.Structureparser.Model;

    using Structureparser;

    /// <summary>
    /// CommentDataQueryBuilder
    /// </summary>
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

        /// <summary>
        /// Builds a DataQuery that matches the passed in format
        /// </summary>
        /// <param name="query">The query</param>
        /// <returns>
        /// The data query
        /// </returns>
        public XDocument BuildDataQuery(IDataQuery query)
        {
            var doc = this._dataQueryBuilder.BuildDataQuery(query);
            if (this._toolIndicator != null)
            {
                XComment comm = new XComment(this._toolIndicator.GetComment());
                doc.Root.FirstNode.AddBeforeSelf(comm);    
            }
            return doc;
        }
    }
}