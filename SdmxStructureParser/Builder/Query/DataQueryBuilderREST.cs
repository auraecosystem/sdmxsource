// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataQueryBuilderREST.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The data query builder rest.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The data query builder rest.
    /// </summary>
    public class DataQueryBuilderREST
    {
        #region Public Methods and Operators

        /// <summary>
        /// Build the <see cref="IDataQuery"/> from <paramref name="dataQueryCore"/>.
        /// </summary>
        /// <param name="dataQueryCore">
        /// The REST data query.
        /// </param>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <returns>
        /// the <see cref="IDataQuery"/> from <paramref name="dataQueryCore"/>.
        /// </returns>
        /// <exception cref="ValidationException">
        /// Data Flow could not be found for <paramref name="dataQueryCore"/>
        /// </exception>
        public IDataQuery BuildDataQuery(RESTDataQueryCore dataQueryCore, ISdmxObjectRetrievalManager retrievalManager)
        {
            IDataflowObject dataflow = retrievalManager.GetDataflow(dataQueryCore.GetFlowRef().MaintainableReference);
            if (dataflow == null)
            {
                throw new ValidationException("Data Flow could not be found for query : " + dataQueryCore.GetFlowRef());
            }

            IDataStructureObject keyFamily =
                retrievalManager.GetDataStructure(dataflow.DataStructureRef.MaintainableReference);
            if (keyFamily == null)
            {
                throw new ValidationException("DSD could not be found for query : " + dataflow.DataStructureRef);
            }

            ISet<IDataProvider> dataProviders = new HashSet<IDataProvider>();
            if (dataQueryCore.ProviderRef != null)
            {
                ISet<IDataProviderScheme> dataProviderSchemes =
                    retrievalManager.GetDataProviderSchemeObjects(dataQueryCore.ProviderRef.MaintainableReference);

                /* foreach */
                foreach (IDataProviderScheme currentDpScheme in dataProviderSchemes)
                {
                    /* foreach */
                    foreach (IDataProvider dataProvider in currentDpScheme.Items)
                    {
                        if (dataProvider.Id.Equals(dataQueryCore.ProviderRef.ChildReference.Id))
                        {
                            dataProviders.Add(dataProvider);
                        }
                    }
                }
            }

            ISet<IDataQuerySelection> selections = new HashSet<IDataQuerySelection>();
            if (dataQueryCore.QueryList.Count > 0)
            {
                int i = 0;

                /* foreach */
                IList<IDimension> dimensions = keyFamily.GetDimensions(SdmxStructureEnumType.Dimension);
                foreach (IDimension dimension in
                    dimensions)
                {
                    if (dataQueryCore.QueryList.Count <= i)
                    {
                        throw new ValidationException(
                            "Not enough key values in query, expecting " + dimensions.Count + " got "
                            + dataQueryCore.QueryList.Count);
                    }

                    ISet<string> queriesForDimension = dataQueryCore.QueryList[i];
                    if (queriesForDimension != null && queriesForDimension.Count > 0)
                    {
                        IDataQuerySelection selectionsForDimension =
                            new DataQueryDimensionSelectionImpl(
                                ConceptRefUtil.GetConceptId(dimension.ConceptRef), 
                                new HashSet<string>(queriesForDimension));
                        selections.Add(selectionsForDimension);
                    }

                    i++;
                }
            }

            IDataQuerySelectionGroup selectionGroup = null;

            if (ObjectUtil.ValidCollection(selections) || dataQueryCore.GetStartPeriod() != null
                || dataQueryCore.GetEndPeriod() != null)
            {
                selectionGroup = new DataQuerySelectionGroupImpl(
                    selections, dataQueryCore.GetStartPeriod(), dataQueryCore.GetEndPeriod());
            }

            return new DataQueryImpl(
                keyFamily, 
                dataQueryCore.UpdatedAfter, 
                dataQueryCore.QueryDetail, 
                dataQueryCore.MaxObs, 
                dataQueryCore.IsOrderAsc, 
                dataProviders, 
                dataflow, 
                dataQueryCore.DimensionAtObservation, 
                selectionGroup);
        }

        #endregion
    }
}