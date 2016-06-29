using System.Linq;
using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.DataParser.Model;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;

    /// <summary>
    /// 
    /// </summary>
    public class DatasetInfoDataWriterEngine : DecoratedDataWriterEngine
    {

        private Dictionary<string, IList<string>> _codesForComponentMap;

        //The current data structure that the writer engine is outputting data for
        protected IDataStructureSuperObject CurrentDsdSuperObject;

        //A list of all the dimensions and series level attributes for a DSD
        private IList<IDimensionSuperObject> _allDimensions;

        //The following is relevant for calculating index of series

        //To get the DSD SuperBean
        protected ISdmxSuperObjectRetrievalManager SuperObjectRetrievalManager;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="superObjectRetrievalManager"></param>
        /// <exception cref="ArgumentException"></exception>
        public DatasetInfoDataWriterEngine(ISdmxSuperObjectRetrievalManager superObjectRetrievalManager) : base(null)
        {
            if (superObjectRetrievalManager == null)
            {
                throw new ArgumentException("Cannot construct DatasetInfoDataWriterEngine, missing required argument: ISdmxSuperObjectRetrievalManager");
            }

            //Store Variables
            this.SuperObjectRetrievalManager = superObjectRetrievalManager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="flow"></param>
        /// <param name="dsd"></param>
        /// <param name="header"></param>
        /// <param name="annotations"></param>
        public override void StartDataset(IDataflowObject flow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            base.StartDataset(flow, dsd, header, null); 

            CurrentDsdSuperObject = SuperObjectRetrievalManager.GetDataStructureSuperObject(dsd.AsReference.MaintainableReference);
            Flow = flow;

            _codesForComponentMap = new Dictionary<string, IList<string>>();
            _allDimensions = CurrentDsdSuperObject.Dimensions;

            foreach (IComponentSuperObject currentComponent in CurrentDsdSuperObject.Components)
            {
                _codesForComponentMap.Add(currentComponent.Id, new List<string>());
            }

            if (!_codesForComponentMap.ContainsKey(DimensionObject.TimeDimensionFixedId))
            {
                _codesForComponentMap.Add(DimensionObject.TimeDimensionFixedId, new List<string>());
            }
        }


        public override void WriteAttributeValue(string attributeId, string attributeValue) {
            var currentAttr = CurrentDsdSuperObject.Attributes.FirstOrDefault( a => a.Concept.Id == attributeId );

            if ( currentAttr != null ) {
                AttributeAttachmentLevel expectedAttachmentLevel = AttributeAttachmentLevel.Null;
                switch ( CurrentPosition ) {
                    case DataPosition.Dataset:
                    case DataPosition.DatasetAttribute:
                        expectedAttachmentLevel = AttributeAttachmentLevel.DataSet;
                        break;
                    case DataPosition.SeriesKey:
                    case DataPosition.SeriesKeyAttribute:
                        expectedAttachmentLevel = AttributeAttachmentLevel.DimensionGroup;
                        break;
                    case DataPosition.Observation:
                    case DataPosition.ObservationAttribute:
                        expectedAttachmentLevel = AttributeAttachmentLevel.Observation;
                        break;
                }

                if ( currentAttr.AttachmentLevel == expectedAttachmentLevel ) {
                    base.WriteAttributeValue( attributeId, attributeValue );
                    StoreComponentValue( attributeId, attributeValue );
                }
                else {
                    //TODO: the exception below is hidden by an other exception occuring in Close method
                    //TODO: throw new ArgumentException( String.Format("Attribute attachment level [{0}] is in confict with current data position [{1}] .", currentAttr.AttachmentLevel, CurrentPosition ) );

                }
            }
        }


        public override void WriteObservation(string observationConceptId, string obsIdValue, string obsValue, params IAnnotation[] annotations)
        {
            StoreComponentValue(observationConceptId, obsIdValue);
            base.WriteObservation(observationConceptId, obsIdValue, obsValue, annotations);
        }

        public override void WriteObservation(string date, string value, params IAnnotation[] annotations)
        {
            StoreComponentValue(value, date);
            base.WriteObservation(date, value, annotations);
        }

        public override void WriteSeriesKeyValue(string dimensionId, string dimensionValue)
        {
            base.WriteSeriesKeyValue(dimensionId, dimensionValue);
            StoreComponentValue(dimensionId, dimensionValue);
        }

        private void StoreComponentValue(string componentId, string componentValue)
        {
            if (_codesForComponentMap.ContainsKey(componentId) &&
                !_codesForComponentMap[componentId].Contains(componentValue))
            {
                _codesForComponentMap[componentId].Add(componentValue);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<IDimensionSuperObject> GetAllDimensions()
        {
            return _allDimensions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="componentId"></param>
        /// <returns></returns>
        public IList<string> GetReportedValues(string componentId)
        {
            return _codesForComponentMap[componentId];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="concept"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public int GetReportedIndex(string concept, string code)
        {
            return _codesForComponentMap[concept].IndexOf(code);
        }
    }
}
