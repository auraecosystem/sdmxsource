using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SdmxDataQueryWriter
{
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.query;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    using QueryMessageType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.message.QueryMessageType;

    public class DataQueryBuilder : IDataQueryBuilder<XDocument>
    {
        public XDocument BuildDataQuery(IDataQuery query)
        {
            var queryMessage = new QueryMessageType();
            
            var queryType = new QueryType();
            this.ProcessDataWhere(queryType, query);

            queryMessage.Query = queryType;
            return new XDocument(queryMessage.Untyped);
        }

        private void ProcessDataWhere(QueryType queryType, IDataQuery query)
        {
            queryType.DataWhere = new List<DataWhereType>();
            var dataWhereType = new DataWhereType();
            queryType.DataWhere.Add(dataWhereType);
          
            if (query.HasSelections())
            {
                foreach (IDataQuerySelectionGroup dataQuerySelectionGroup in query.SelectionGroups)
                {
                    if(dataQuerySelectionGroup.DateFrom !=null)
                    {
                        dataWhereType.Time = new TimeType
                            {
                                StartTime = dataQuerySelectionGroup.DateFrom.DateInSdmxFormat,
                                EndTime = dataQuerySelectionGroup.DateTo.DateInSdmxFormat
                            };
                    }
                    
                    foreach (IDataQuerySelection selections in dataQuerySelectionGroup.Selections)
                    {
                        dataWhereType.Dataflow = query.Dataflow.Id;
                        dataWhereType.Version = query.Dataflow.Version;
                        
                        dataWhereType.Dimension = new DimensionType();
                        dataWhereType.Dimension.id = selections.ComponentId;

                        if (selections.HasMultipleValues)
                        {
                            dataWhereType.Or = new OrType();
                        }
                        else
                        {
                            dataWhereType.Dimension.TypedValue = selections.Value;    
                        }

                     
                    }
                }    
            }

            

        }
    }
}
