using System;
using System.Collections.Generic;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Query;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using DataStructureRequestType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common.DataStructureRequestType;
using ITimeRange = Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex.ITimeRange;
using TimeRangeCore = Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex.TimeRangeCore;



namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    class DataQueryBuilderV21
    {
        /**
         * Processes an XML return details to return the detail parameters. 
         * DEFAULT set to FULL
         * @param returnDetails
         * @return
         */
        private DataQueryDetail GetReturnDetailsDetail(DataReturnDetailsType returnDetails)
        {
            if (returnDetails.detail != null)//isSetDetail()
                return DataQueryDetail.ParseString(returnDetails.detail);
            else
                return DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);

        }

        /**
         * Processes an XML return details to return the first N observations
         * @param returnDetails
         * @return, can be NULL
         */
        private int GetReturnDetailsFirstNobs(DataReturnDetailsType returnDetails)
        {
            if (returnDetails.FirstNObservations != null)//isSetFirstNObservations()
                return returnDetails.FirstNObservations.Value;
            else
                return 0;
        }

        /**
         * Processes an XML return details to return the last N observations
         * @param returnDetails
         * @return, can be NULL
         */
        private int GetReturnDetailsLastNobs(DataReturnDetailsType returnDetails)
        {
            if (returnDetails.LastNObservations != null)
                return returnDetails.LastNObservations.Value;
            else
                return 0;
        }

        /**
         *  Processes an XML return details to return the default limit value
         * @param returnDetails
         * @return
         */
        private int GetReturnDetailsDefaultLimit(DataReturnDetailsType returnDetails)
        {
            if (returnDetails.defaultLimit != null)//.isSetDefaultLimit())
                return (int)returnDetails.defaultLimit.Value;
            else
                return 0;
        }

        /**
         * Processes an XML return details to return the observation Action. Default to ACTIVE
         * @param returnDetails
         * @return
         */
        private ObservationAction GetReturnDetailsObsAction(DataReturnDetailsType returnDetails)
        {
            if (returnDetails.observationAction != null)//.isSetObservationAction())
                return ObservationAction.ParseString(returnDetails.observationAction);
            else
                return ObservationAction.GetFromEnum(ObservationActionEnumType.Active);
        }

        /**
         * Processes an XML return details to return the structure ref elements.
         * @return a List with the structure ref details, first element is the dimensionAtObservation
         * and second element of the list the hasExplicitMeasures value if exists. Can be NULL if a structure Ref is not specified
         */
        private IList<object> GetStructureRefDetails(DataReturnDetailsType returnDetails)
        {
            IList<object> structureRefDetails = null;
            //string dimensionAtObservation = null;
            if (returnDetails.Structure != null && returnDetails.Structure.Count > 0)
            {
                structureRefDetails = new List<object>();
                IList<DataStructureRequestType> structureList = returnDetails.Structure;
                DataStructureRequestType structure = structureList[0];
                structureRefDetails.Add(structure.dimensionAtObservation);
                if (structure.explicitMeasures != null)//.isSetExplicitMeasures())
                    structureRefDetails.Add(structure.explicitMeasures);
            }
            return structureRefDetails;
        }

        /**
         * Builds a data provider bean from DataProviderReferenceType from XML
         * @param dataProvider
         * @param structureRetrievalManager
         * @return, can be NULL
         */
        private IDataProvider ProcessDataProviderType(DataProviderReferenceType dataProviderRef, ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            string agencyId = dataProviderRef.Ref.agencyID;
            string id = dataProviderRef.Ref.maintainableParentID;
            string version = dataProviderRef.Ref.maintainableParentVersion;

            IMaintainableRefObject orgSchemeRef = new MaintainableRefObjectImpl(agencyId, id, version);
            IDataProviderScheme dataProviderScheme = structureRetrievalManager.GetMaintainableObject(typeof(IDataProviderScheme), orgSchemeRef);
            foreach (IDataProvider dp in dataProviderScheme.Items)
            {
                if (dp.Id.Equals(dataProviderRef.Ref.id))
                {
                    return dp;
                }
            }
            return null;
        }

        /**
         * Processes an XML data where element to return the data providers. 
         * @param dataWhere
         * @param structureRetrievalManager
         * @return an empty list if unspecified in the data query
         */
        private ISet<IDataProvider> GetDataWhereDataProviders(DataParametersAndType dataWhere, ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            ISet<IDataProvider> dataProviders = new HashSet<IDataProvider>();
            if (dataWhere.DataProvider != null && dataWhere.DataProvider.Count > 0)
            {
                foreach (DataProviderReferenceType dataProviderRefType in dataWhere.DataProvider)
                {
                    IDataProvider dataProviderBean = ProcessDataProviderType(dataProviderRefType, structureRetrievalManager);
                    dataProviders.Add(dataProviderBean);
                }
            }
            return dataProviders;
        }

        /**
         * Processes an XML data where element to return the data set identification and its operator
         * @param dataWhere
         * @return, can be NULL, if not specified in the xml data query
         */
        private string[] GetDataWhereDatasetId(DataParametersAndType dataWhere)
        {
            string[] datasetArray = null;
            string datasetId = null;
            string datasetIdOperator = null;
            if (dataWhere.DataSetID != null && dataWhere.DataSetID.Count > 0)
            {
                datasetArray = new string[2];
                datasetId = dataWhere.DataSetID[0].TypedValue;
                datasetArray[0] = datasetId;
                var @operator = dataWhere.DataSetID[0].@operator;
                if (@operator != null)
                {
                    string sOperator = @operator.ToString();
                    datasetIdOperator = sOperator;
                }
                else
                {
                    datasetIdOperator = "equals";
                }

                datasetArray[1] = datasetIdOperator;
            }
            return datasetArray;
        }

        /**
         * Processes the dataWhere element to get the dataflow reference and retrieve the respective dataflow.
         * It throws an exception if the dataflow retrieved is null
         * @param dataWhere
         * @param structureRetrievalManager
         * @param dataFlow
         * @return, cannot be NULL
         */
        private IDataflowObject GetDataWhereDataFlow(DataParametersAndType dataWhere, ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            IDataflowObject dataFlow = null;
            if (dataWhere.Dataflow != null && dataWhere.Dataflow.Count > 0)
            {
                var dataflowRefType = dataWhere.Dataflow[0].GetTypedRef<DataflowRefType>();
                string dataFlowAgency = dataflowRefType.agencyID;
                string dataFlowId = dataflowRefType.id;
                string dataFlowVersion = null; // null if not specified so as to get the latest
                if (dataflowRefType.IsSetVersion)
                {
                    dataFlowVersion = dataflowRefType.version;
                }

                IMaintainableRefObject flowRef = new MaintainableRefObjectImpl(dataFlowAgency, dataFlowId, dataFlowVersion);
                dataFlow = structureRetrievalManager.GetMaintainableObject(typeof(IDataflowObject), flowRef);
                if (dataFlow == null)
                {
                    throw new SdmxNoResultsException("Dataflow not found: " + flowRef);
                }
            }
            else
            {
                throw new ArgumentException("Can not create DataQuery, Dataflow is required");
            }
            return dataFlow;
        }

        /**
         *  Processes the dataWhere element to get the DSD reference and retrieve the respective DSD.
         *  It throws an exception if the DSD cannot be retrieved
         * @param dataWhere
         * @param structureRetrievalManager
         * @param dataFlow
         * @return, cannot be NULL
         */
        private IDataStructureObject GetDataWhereDataStrucuture(DataParametersAndType dataWhere,
                                            ISdmxObjectRetrievalManager structureRetrievalManager,
                                            IDataflowObject dataFlow)
        {
            IDataStructureObject dataStructure = null;

            if (dataWhere.DataStructure != null && dataWhere.DataStructure.Count > 0)
            {
                var refBaseType = dataWhere.DataStructure[0].GetTypedRef<DataStructureRefType>();
                string dataStructureAgency = refBaseType.agencyID;
                string dataStructureId = refBaseType.id;
                string dataStructureVersion = null;
                if (refBaseType.IsSetVersion)
                    dataStructureVersion = refBaseType.version;

                IMaintainableRefObject dsdRef = new MaintainableRefObjectImpl(dataStructureAgency, dataStructureId, dataStructureVersion);
                dataStructure = structureRetrievalManager.GetMaintainableObject(typeof(IDataStructureObject), dsdRef);
                if (dataStructure == null)
                {
                    throw new SdmxNoResultsException("DSD not found: " + dsdRef);
                }
            }
            else
            {
                IMaintainableRefObject dsdRef = dataFlow.DataStructureRef.MaintainableReference;
                dataStructure = structureRetrievalManager.GetMaintainableObject(typeof(IDataStructureObject), dsdRef);
                if (dataStructure == null)
                {
                    throw new SdmxNoResultsException("Data Structure not found: " + dsdRef);
                }
            }
            return dataStructure;
        }

        /**
         * Processes the dataWhere element to get the Provisionn Agreeement reference and retrieve the respective artefact bean.
         * If the provision agreement cannot be found it throws an exception 
         * @param dataWhere
         * @param structureRetrievalManager
         * @return, can be NULL.
         */
        private IProvisionAgreementObject GetProvisionAgreement(DataParametersAndType dataWhere, ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            IProvisionAgreementObject provisionAgreement = null;

            if (dataWhere.ProvisionAgreement != null && dataWhere.ProvisionAgreement.Count > 0)
            {
                var refBaseType = dataWhere.ProvisionAgreement[0].GetTypedRef<ProvisionAgreementRefType>();
                string praAgency = refBaseType.agencyID;
                string praId = refBaseType.id;
                string praVersion = null;
                if (refBaseType.IsSetVersion)
                    praVersion = refBaseType.version;
                IMaintainableRefObject praRef = new MaintainableRefObjectImpl(praAgency, praId, praVersion);
                provisionAgreement = structureRetrievalManager.GetMaintainableObject(typeof(IProvisionAgreementObject), praRef);
                if (provisionAgreement == null)
                {
                    throw new SdmxNoResultsException("Provision Agreement not found: " + praRef);
                }
            }
            return provisionAgreement;
        }

        /**
         * Builds a time range from time range value from XML
         * @param timeRangeValueType
         * @return
         */
        private ITimeRange BuildTimeRange(TimeRangeValueType timeRangeValueType)
        {
            bool range = false;
            ISdmxDate startDate = null;
            ISdmxDate endDate = null;
            bool endInclusive = false;
            bool startInclusive = false;

            if (timeRangeValueType.AfterPeriod != null)
            {
                TimePeriodRangeType afterPeriod = timeRangeValueType.AfterPeriod;
                startDate = new SdmxDateCore(afterPeriod.TypedValue.ToString());
                startInclusive = afterPeriod.isInclusive;
            }
            else if (timeRangeValueType.BeforePeriod != null)
            {
                TimePeriodRangeType beforePeriod = timeRangeValueType.BeforePeriod;
                endDate = new SdmxDateCore(beforePeriod.TypedValue.ToString());
                endInclusive = beforePeriod.isInclusive;
            }
            else
            { //case that range is set
                range = true;
                TimePeriodRangeType startPeriod = timeRangeValueType.StartPeriod;
                startDate = new SdmxDateCore(startPeriod.TypedValue.ToString());
                startInclusive = startPeriod.isInclusive;

                TimePeriodRangeType endPeriod = timeRangeValueType.EndPeriod;
                endDate = new SdmxDateCore(endPeriod.TypedValue.ToString());
                endInclusive = endPeriod.isInclusive;
            }
            return new TimeRangeCore(range, startDate, endDate, startInclusive, endInclusive);
        }

        /**
         * Process the datawhere updated element to get the last updated information
         * @param dataWhere
         * @return, can be null
         */
        private IList<ITimeRange> GetDataWhereUpdatedDates(DataParametersAndType dataWhere)
        {
            IList<ITimeRange> updatedDates = new List<ITimeRange>();
            if (dataWhere.Updated.Count > 0)
            {
                //there should exist one or 2 time range values
                for (int i = 0; i < dataWhere.Updated.Count; i++)
                {
                    TimeRangeValueType timeRangeValueType = dataWhere.Updated[i];
                    updatedDates.Add(BuildTimeRange(timeRangeValueType));
                }
            }
            return updatedDates;
        }

        /**
         * This method parses the value types of the incoming component value type, and returns the complex component value to construct in the selection
         * @param compValue, either a dimension, time dimension, attribute or primary measure
         * @param compType
         * @return 
         */
        private IComplexComponentValue GetComplexComponentValue(DataStructureComponentValueQueryType compValue, SdmxStructureEnumType compType)
        {
            IComplexComponentValue comValue = null;

            //Numeric Values
            if (compValue.NumericValue != null)
            {
                foreach (NumericValue numerValue in compValue.NumericValue)
                {
                    OrderedOperator orderedOperator = OrderedOperator.ParseString(numerValue.@operator.ToString());
                    comValue = new ComplexComponentValueImpl(numerValue.TypedValue.ToString(CultureInfo.InvariantCulture), orderedOperator, compType);
                }
            }
            //Time Value
            if (compValue.TimeValue != null)
            {
                foreach (TimeValue timeValue in compValue.TimeValue)
                {
                    OrderedOperator orderedOperator = OrderedOperator.ParseString(timeValue.@operator.ToString());
                    comValue = new ComplexComponentValueImpl(timeValue.TypedValue.ToString(), orderedOperator, compType);
                }
            }
            //Text Value applicable only for attribute and primary measure
            if (compType.Equals(SdmxStructureEnumType.PrimaryMeasure) || compType.Equals(SdmxStructureEnumType.DataAttribute))
            {
                //It's a generic type but the type will always be one
                if (compValue.TextValue != null)
                {
                    foreach (TextValue textValue in compValue.TextValue)
                    {
                        TextSearch textOperator = TextSearch.ParseString(textValue.@operator.ToString());
                        comValue = new ComplexComponentValueImpl(textValue.Content.TypedValue, textOperator, compType);
                    }
                }
            }
            //Value
            if (compValue.Value != null)
            {
                OrderedOperator orderedOperator = OrderedOperator.ParseString(compValue.Value.@operator.ToString());
                comValue = new ComplexComponentValueImpl(compValue.Value.TypedValue, orderedOperator, compType);
            }
            return comValue;
        }

        /**
         * This method parses the value types of the incoming component value type, and returns the complex component value to construct in the selection
         * @param compValue, either a dimension, time dimension, attribute or primary measure
         * @param comValues
         * @return the Set with the ComplexCompoentValue objects 
         */
        private IList<IComplexComponentValue> GetComplexComponentValues(DataStructureComponentValueQueryType compValue, SdmxStructureEnumType compType)
        {
            IList<IComplexComponentValue> comValues = new List<IComplexComponentValue>();
            IComplexComponentValue comValue = null;

            //Numeric Values
            if (compValue.NumericValue != null)
            {
                foreach (NumericValue numerValue in compValue.NumericValue)
                {
                    OrderedOperator orderedOperator = OrderedOperator.ParseString(numerValue.@operator.ToString());
                    comValue = new ComplexComponentValueImpl(numerValue.TypedValue.ToString(CultureInfo.InvariantCulture), orderedOperator, compType);
                    comValues.Add(comValue);
                }
            }

            //Time Value
            if (compValue.TimeValue != null)
            {
                foreach (TimeValue timeValue in compValue.TimeValue)
                {
                    OrderedOperator orderedOperator = OrderedOperator.ParseString(timeValue.@operator.ToString());
                    comValue = new ComplexComponentValueImpl(timeValue.TypedValue.ToString(), orderedOperator, compType);
                    comValues.Add(comValue);
                }
            }

            //Text Value applicable only for attribute and primary measure
            if (compType.Equals(SdmxStructureEnumType.PrimaryMeasure) || compType.Equals(SdmxStructureEnumType.DataAttribute))
            {
                //It's a generic type but the type will always be one
                if (compValue.TextValue != null)
                {
                    foreach (TextValue textValue in compValue.TextValue)
                    {
                        TextSearch textOperator = TextSearch.ParseString(textValue.@operator.ToString());
                        comValue = new ComplexComponentValueImpl(textValue.ToString(), textOperator, compType);
                        comValues.Add(comValue);
                    }
                }
            }

            //Value
            if (compValue.Value != null)
            {
                OrderedOperator orderedOperator = OrderedOperator.ParseString(compValue.Value.@operator.ToString());
                comValue = new ComplexComponentValueImpl(compValue.Value.ToString(), orderedOperator, compType);
                comValues.Add(comValue);
            }

            return comValues;
        }


        /**
         * Adds a selection value, either into an existing ComplexDataQuerySelection with the given concept, or a new DataQuerySelection if none exist with the given concept.
         * @param selections
         * @param conceptId
         * @param value
         */
        private void AddComponentSelection(ISet<IComplexDataQuerySelection> complexSelections, string conceptId, IComplexComponentValue value)
        {
            foreach (IComplexDataQuerySelection selection in complexSelections)
            {
                if (selection.ComponentId.Equals(conceptId))
                {
                    ((ComplexDataQuerySelectionImpl)selection).Values.Add(value);
                    return;
                }
            }

            IList<IComplexComponentValue> values = new List<IComplexComponentValue>();
            values.Add(value);
            IComplexDataQuerySelection newSelection = new ComplexDataQuerySelectionImpl(conceptId, values);
            complexSelections.Add(newSelection);
        }

        /**
         * Adds a selection value, either into an existing ComplexDataQuerySelection with the given concept, or a new DataQuerySelection if none exist with the given concept.
         * @param selections
         * @param conceptId
         * @param values
         */
        private void AddComponentSelection(ISet<IComplexDataQuerySelection> complexSelections, String conceptId, ISet<IComplexComponentValue> values)
        {
            foreach (IComplexDataQuerySelection selection in complexSelections)
            {
                if (selection.ComponentId.Equals(conceptId))
                {
                    foreach (IComplexComponentValue value in values)
                    {
                        ((ComplexDataQuerySelectionImpl)selection).AddValue(value);
                    }
                    return;
                }
            }
            IComplexDataQuerySelection newSelection = new ComplexDataQuerySelectionImpl(conceptId, values);
            complexSelections.Add(newSelection);
        }

        /**
         * Builds complex selections from DataParametersOr from XML
         * @param orType
         * @param complexSelections
         */
        private void ProcessParametersOrType(DataParametersOrType orType,
                                                ISet<IComplexDataQuerySelection> complexSelections,
                                                ISdmxObjectRetrievalManager structureRetrievalManager,
                                                ISet<IDataProvider> dataProviders)
        {
            //data provider
            if (orType.DataProvider != null && orType.DataProvider.Count > 0)
            {
                foreach (DataProviderReferenceType dataProviderRefType in orType.DataProvider)
                {
                    IDataProvider dataProviderBean = ProcessDataProviderType(dataProviderRefType, structureRetrievalManager);
                    dataProviders.Add(dataProviderBean);
                }
            }
            //add a complex selection for dimensions
            if (orType.DimensionValue != null && orType.DimensionValue.Count > 0)
            {
                foreach (DimensionValueType dimValue in orType.DimensionValue)
                {
                    IComplexComponentValue comValue = GetComplexComponentValue(dimValue, SdmxStructureEnumType.Dimension);
                    AddComponentSelection(complexSelections, dimValue.ID, comValue);
                }
            }
            //add complex selections for attributes
            if (orType.AttributeValue != null && orType.AttributeValue.Count > 0)
            {
                foreach (AttributeValueType attrValue in orType.AttributeValue)
                {
                    IComplexComponentValue comValue = GetComplexComponentValue(attrValue, SdmxStructureEnumType.DataAttribute);
                    AddComponentSelection(complexSelections, attrValue.ID, comValue);
                }
            }
            //add complex selections for measure
            if (orType.PrimaryMeasureValue != null && orType.PrimaryMeasureValue.Count > 0)
            {
                foreach (PrimaryMeasureValueType measureValue in orType.PrimaryMeasureValue)
                {
                    IList<IComplexComponentValue> comValues = GetComplexComponentValues(measureValue, SdmxStructureEnumType.PrimaryMeasure);
                    this.AddComponentSelection(complexSelections, measureValue.ID, comValues);
                }
            }
            //add complex selections for time dimension
            if (orType.TimeDimensionValue != null && orType.TimeDimensionValue.Count > 0)
            {
                foreach (TimeDimensionValueType timeValue in orType.TimeDimensionValue)
                {
                    IList<IComplexComponentValue> comValues = GetComplexComponentValues(timeValue, SdmxStructureEnumType.TimeDimension);
                    AddComponentSelection(complexSelections, timeValue.ID, comValues);
                }
            }
            //TODO analyse to support in the future 
            //processParametersAndType(orType.getAndList(), complexSelections);		
        }

        private void AddComponentSelection(ISet<IComplexDataQuerySelection> complexSelections, string conceptId, IList<IComplexComponentValue> comValue)
        {
            foreach (IComplexDataQuerySelection selection in complexSelections)
            {
                if (selection.ComponentId.Equals(conceptId))
                {
                    foreach (var value in comValue)
                    {
                        // TODO fix this. We need mutable IComplexDataQuerySelection...
                        ((ComplexDataQuerySelectionImpl)selection).AddValue(value);
                    }

                    return;
                }
            }

            IComplexDataQuerySelection newSelection = new ComplexDataQuerySelectionImpl(conceptId, comValue);
            complexSelections.Add(newSelection);
        }

        /**
         * Iterates through an unbound number of DataParametersOrType and call the respective method to process the OrType
         * @param orTypeList
         * @param complexSelections
         * @param structureRetrievalManager
         * @param dataProviders
         */
        private void ProcessParametersOrType(IList<DataParametersOrType> orTypeList,
                                            ISet<IComplexDataQuerySelection> complexSelections,
                                            ISdmxObjectRetrievalManager structureRetrievalManager,
                                            ISet<IDataProvider> dataProviders)
        {
            if (orTypeList != null)
            {
                foreach (DataParametersOrType orType in orTypeList)
                {
                    ProcessParametersOrType(orType, complexSelections, structureRetrievalManager, dataProviders);
                }
            }
        }

        /**
         * Id adds a selection group only if it has at least one of the following date from, date to, valid collection of primary measure values, valid collection of complex selections. <br>
         * A collection is considered valid when it is not null and contains at least one element.
         * @param complexSelections
         * @param dateFrom
         * @param dateFromOperator
         * @param dateTo
         * @param dateToOperator
         * @param primaryMeasureValues
         * @param complexDataQuerySelectionGroups
         */
        private void AddGroupIfSelectionsExist(ISet<IComplexDataQuerySelection> complexSelections,
                                                ISdmxDate dateFrom, OrderedOperator dateFromOperator,
                                                ISdmxDate dateTo, OrderedOperator dateToOperator,
                                                ISet<IComplexComponentValue> primaryMeasureValues,
                                                ISet<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups)
        {
            if (ObjectUtil.ValidCollection(complexSelections) || dateFrom != null || dateTo != null || ObjectUtil.ValidCollection(primaryMeasureValues))
            {
                complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(complexSelections, dateFrom, dateFromOperator, dateTo, dateToOperator, primaryMeasureValues));
            }
        }

        /**
         * Builds the complex data query groups, by processing the or types, dimension/primary measure/attribute/time dimension values.
         * It then calls the 'addGroupIfSelectionsExist' method in order to add the newly built-in ComplexDataQuerySelectionGroup. It returns
         * a set of Complex Data Query Selection Groups.
         * @param dataWhere
         * @param structureRetrievalManager
         * @param dataProviders
         * @return 
         */
        private ISet<IComplexDataQuerySelectionGroup> BuildComplexDataQueryGroups(DataParametersAndType dataWhere, ISdmxObjectRetrievalManager structureRetrievalManager, ISet<IDataProvider> dataProviders)
        {
            ISet<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = new HashSet<IComplexDataQuerySelectionGroup>();
            ISet<IComplexDataQuerySelection> complexSelections = new HashSet<IComplexDataQuerySelection>();
            ISet<IComplexComponentValue> primaryMeasureValues = new HashSet<IComplexComponentValue>();
            OrderedOperator dateFromOperator = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal);
            OrderedOperator dateToOperator = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal);
            ISdmxDate dateFrom = null;
            ISdmxDate dateTo = null;

            //primary measure
            if (dataWhere.PrimaryMeasureValue != null && (dataWhere.PrimaryMeasureValue.Count > 0))
            {
                PrimaryMeasureValueType primaryMeasure = dataWhere.PrimaryMeasureValue[0];
                var complexValues = GetComplexComponentValues(primaryMeasure, SdmxStructureEnumType.PrimaryMeasure);
                foreach (var complexValue in complexValues)
                {
                    primaryMeasureValues.Add(complexValue);
                }
            }
            //time dimension
            if (dataWhere.TimeDimensionValue != null && dataWhere.TimeDimensionValue.Count > 0)
            {
                TimeDimensionValueType timeValue = dataWhere.TimeDimensionValue[0];
                var complexValues = GetComplexComponentValues(timeValue, SdmxStructureEnumType.TimeDimension);

                if (complexValues != null && complexValues.Count > 0)
                {
                    var complexValue = complexValues[0];
                    switch (complexValue.OrderedOperator.EnumType)
                    {
                        case OrderedOperatorEnumType.GreaterThan:
                        case OrderedOperatorEnumType.GreaterThanOrEqual:
                        case OrderedOperatorEnumType.Equal:
                            dateFromOperator = complexValue.OrderedOperator;
                            dateFrom = new SdmxDateCore(complexValue.Value);
                            if (complexValues.Count == 2)
                            {
                                dateTo = new SdmxDateCore(complexValues[1].Value);
                                dateToOperator = complexValues[1].OrderedOperator;
                            }

                            break;
                        default:
                            dateToOperator = complexValue.OrderedOperator;
                            dateTo = new SdmxDateCore(complexValue.Value);
                            if (complexValues.Count == 2)
                            {
                                dateFrom = new SdmxDateCore(complexValues[1].Value);
                                dateFromOperator = complexValues[1].OrderedOperator;
                            }

                            break;
                    }

                    if (complexValues.Count == 2)
                    {
                        if (dateFrom != null && dateFrom.IsLater(dateTo))
                        {
                            // interchange dates if not the correct order
                            var tempDate = dateTo;
                            dateTo = dateFrom;
                            dateFrom = tempDate;
                            var tempOperator = dateToOperator;
                            dateToOperator = dateFromOperator;
                            dateFromOperator = tempOperator;
                        }

                        // cases when same operator is used
                        if (dateToOperator.Equals(dateFromOperator))
                        {
                            switch (dateToOperator.EnumType)
                            {
                                case OrderedOperatorEnumType.GreaterThan:
                                case OrderedOperatorEnumType.GreaterThanOrEqual:

                                    // only the greatest date is considered
                                    dateFrom = dateTo;
                                    dateTo = null;
                                    break;
                                case OrderedOperatorEnumType.LessThan:
                                case OrderedOperatorEnumType.LessThanOrEqual:

                                    // only the lowest date is considered
                                    dateTo = dateFrom;
                                    dateFrom = null;
                                    break;
                            }
                        }
                    }
                }
            }
            //dimensions
            if (dataWhere.DimensionValue != null && dataWhere.DimensionValue.Count > 0)
            {
                foreach (DimensionValueType dimValue in dataWhere.DimensionValue)
                {
                    IComplexComponentValue comValue = GetComplexComponentValue(dimValue, SdmxStructureEnumType.Dimension);
                    AddComponentSelection(complexSelections, dimValue.ID, comValue);
                }
            }
            //attributes
            if (dataWhere.AttributeValue != null && dataWhere.AttributeValue.Count > 0)
            {
                foreach (AttributeValueType attrValue in dataWhere.AttributeValue)
                {
                    IComplexComponentValue comValue = GetComplexComponentValue(attrValue, SdmxStructureEnumType.DataAttribute);
                    AddComponentSelection(complexSelections, attrValue.ID, comValue);
                }
            }
            //DataParametersOrType
            ProcessParametersOrType(dataWhere.Or, complexSelections, structureRetrievalManager, dataProviders);
            AddGroupIfSelectionsExist(complexSelections, dateFrom, dateFromOperator, dateTo, dateToOperator, primaryMeasureValues, complexDataQuerySelectionGroups);
            return complexDataQuerySelectionGroups;
        }

        public IList<IComplexDataQuery> BuildComplexDataQuery(DataQueryType dataQueryType, ISdmxObjectRetrievalManager structureRetrievalManager)
        {
            if (structureRetrievalManager == null)
            {
                throw new SystemException("ComplexDataQueryBuilder expectes a ISdmxObjectRetrievalManager");
            }

            IList<IComplexDataQuery> returnList = new List<IComplexDataQuery>();
            DataReturnDetailsType returnDetails = dataQueryType.ReturnDetails;
            DataParametersAndType dataWhere = dataQueryType.DataWhere;

            /**process the DataReturnDetailsType*/
            DataQueryDetail queryDetail = GetReturnDetailsDetail(returnDetails);
            int firstNObs = GetReturnDetailsFirstNobs(returnDetails);
            int lastNObs = GetReturnDetailsLastNobs(returnDetails);
            int defaultLimit = GetReturnDetailsDefaultLimit(returnDetails);
            ObservationAction obsAction = GetReturnDetailsObsAction(returnDetails);
            IList<object> structureReferenceDetails = GetStructureRefDetails(returnDetails);
            string dimensionAtObservation = (structureReferenceDetails != null) ? (string)structureReferenceDetails[0] : null;
            bool hasExplicitMeasures = (structureReferenceDetails != null && structureReferenceDetails.Count > 1) ? (bool)structureReferenceDetails[1] : false;
            /**process the DataParametersAndType*/
            //Get the Data Providers
            ISet<IDataProvider> dataProviders = GetDataWhereDataProviders(dataWhere, structureRetrievalManager);
            //Get the DatasetId
            string[] datasetArray = GetDataWhereDatasetId(dataWhere);
            string datasetId = (datasetArray != null) ? datasetArray[0] : null;
            TextSearch datasetIdOper = (datasetArray != null) ? TextSearch.ParseString(datasetArray[1]) : null;
            //Get the DataFlow
            IDataflowObject dataFlow = GetDataWhereDataFlow(dataWhere, structureRetrievalManager);
            //Get the Data Structure Definition
            IDataStructureObject dataStructure = GetDataWhereDataStrucuture(dataWhere, structureRetrievalManager, dataFlow);
            //Get the Provision Agreement
            IProvisionAgreementObject provisionAgreement = GetProvisionAgreement(dataWhere, structureRetrievalManager);
            //Get the Updated dates
            IList<ITimeRange> updatedDates = GetDataWhereUpdatedDates(dataWhere);
            //Get the ComplexDataQueryGoups
            ISet<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = BuildComplexDataQueryGroups(dataWhere, structureRetrievalManager, dataProviders);
            //Build the complex Query
            IComplexDataQuery complexQuery = new ComplexDataQueryImpl(datasetId, datasetIdOper, dataProviders, dataStructure, dataFlow, provisionAgreement, updatedDates, firstNObs, lastNObs, defaultLimit, obsAction, dimensionAtObservation, hasExplicitMeasures, queryDetail, complexDataQuerySelectionGroups);
            returnList.Add(complexQuery);
            return returnList;
        }

        /**
         * Processes the ParametersAndType, to be supported in the future
         * TODO analyse to implement in the future
         * @param andType
         * @param complexSelections
         */
        private void ProcessParametersAndType(DataParametersAndType andType,
                                                ISet<IComplexDataQuerySelection> complexSelections)
        {
            //ProcessParametersOrType(andType.getOrList(),complexSelections);
        }

        /**
         * Iterates through an unbound number of DataParametersAndType and call the respective method to process the AndType
         * @param andTypeList
         * @param complexSelections
         */
        private void ProcessParametersAndType(IList<DataParametersAndType> andTypeList,
                                                    ISet<IComplexDataQuerySelection> complexSelections)
        {
            if (andTypeList != null)
            {
                foreach (DataParametersAndType andType in andTypeList)
                {
                    ProcessParametersAndType(andType, complexSelections);
                }
            }
        }
    }
}