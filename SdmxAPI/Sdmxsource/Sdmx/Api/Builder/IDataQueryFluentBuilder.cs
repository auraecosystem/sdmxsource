// -----------------------------------------------------------------------
// <copyright file="IDataQueryFluentBuilder.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IDataQueryFluentBuilder
    {
        IDataQueryFluentBuilder CreateDataQuery(IDataStructureObject dataStructure, IDataflowObject dataflow);

        IDataQueryFluentBuilder WithLastUpdated(ISdmxDate lastUpdated);

        IDataQueryFluentBuilder WithDataQueryDetail(DataQueryDetail dataQueryDetail);

        IDataQueryFluentBuilder WithDataProviders(ISet<IDataProvider> dataProviders);

        IDataQueryFluentBuilder WithDateFrom(DateTime dateFrom);

        IDataQueryFluentBuilder WithDateTo(DateTime dateTo);

        IDataQueryFluentBuilder WithMaxObservations(int maxObs);

        IDataQueryFluentBuilder WithOrderAsc(bool orderAsc);

        IDataQueryFluentBuilder WithFirstNObs(int firstNObs);

        IDataQueryFluentBuilder WithLastNObs(int lastNObs);

        IDataQueryFluentBuilder WithDimensionAtObservation(string dimensionAtObservation);

        IDataQueryFluentBuilder WithDataQuerySelections(ISet<IDataQuerySelection> dataQuerySelections);

        IDataQueryFluentBuilder WithDataQuerySelectionGroup(ICollection<IDataQuerySelectionGroup> dataQuerySelectionGroups);

        IDataQuery Build();
    }
}
