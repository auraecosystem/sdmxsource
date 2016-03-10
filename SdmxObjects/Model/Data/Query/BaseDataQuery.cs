// -----------------------------------------------------------------------
// <copyright file="BaseDataQuery.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    public abstract class BaseDataQuery
    {
        private IDataflowObject _dataflow;

        private IDataStructureObject _dataStructure;

        private string _dimensionAtObservation;

        private int? _firstNObs;

        private int? _lastNObs;

        public IDataflowObject Dataflow
        {
            get
            {
                return this._dataflow;
            }

            set
            {
                this._dataflow = value;
            }
        }

        public IDataStructureObject DataStructure
        {
            get
            {
                return this._dataStructure;
            }

            set
            {
                this._dataStructure = value;
            }
        }

        /// <summary>
        ///     Gets or sets the dimension at observation.
        /// </summary>
        /// <value>
        ///     The dimension at observation.
        /// </value>
        public string DimensionAtObservation
        {
            get
            {
                return _dimensionAtObservation;
            }

            protected set
            {
                this._dimensionAtObservation = value;
            }
        }

        public int? FirstNObservations
        {
            get
            {
                return this._firstNObs;
            }

            set
            {
                this._firstNObs = value;
            }
        }

        public int? LastNObservations
        {
            get
            {
                return this._lastNObs;
            }

            set
            {
                this._lastNObs = value;
            }
        }

        /**
	     * Returns a set of strings which represent the component ids that are being queried on
	     * @return
	     */
        protected abstract ISet<string> GetQueryComponentIds();

        protected void ValidateQuery()
        {
            if (_dataflow == null)
            {
                throw new ArgumentException("Can not create DataQuery, Dataflow is required");
            }

            if (_dataStructure == null)
            {
                throw new ArgumentException("Can not create DataQuery, DataStructure is required");
            }

            ValidateQueryComponents();
            ValidateDimensionAtObservation();
        }

        /**
	     * If no dimension at observation is set, then the following rules apply in the order specified:
	     * <ol>
	     *  <li>Set to Time Dimension (if it exists)</li>
	     *  <li>Set to the first Measure Dimension (if one exists)</li>
	     *  <li>Set to AllDimensions</li>
	     * </ol>  
	     * 
	     * If the dimension at observation is set, then it is validated to exist
	     */
        private void ValidateDimensionAtObservation()
        {
            if (_dimensionAtObservation == null)
            {
                if (_dataStructure.TimeDimension != null)
                {
                    _dimensionAtObservation = _dataStructure.TimeDimension.Id;
                }
                else if (_dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension).Count > 0)
                {
                    _dimensionAtObservation = _dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension)[0].Id;
                }
                else
                {
                    _dimensionAtObservation = "AllDimensions";
                }
            }
            else if (!_dimensionAtObservation.Equals("AllDimensions"))
            {
                IDimension dimension = _dataStructure.GetDimension(_dimensionAtObservation);
                if (dimension == null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (
                        IDimension dim in
                            _dataStructure.GetDimensions(
                                SdmxStructureEnumType.Dimension, 
                                SdmxStructureEnumType.MeasureDimension, 
                                SdmxStructureEnumType.TimeDimension))
                    {
                        sb.Append(dim.Id + "\r\n");
                    }

                    // Changed from ArgumentException in order for Web Service to produce the correct error (semantic).
                    // This is different than in SdmxSource Java where it throws the equivalent of ArgumentException. 
                    throw new SdmxSemmanticException(
                        "Can not create DataQuery, The dimension at observation '" + _dimensionAtObservation
                        + "' is not included in the Dimension list of the DSD.  Allowed values are " + sb);
                }
            }
        }

        /**
	     * Validates that the queried components (e.g. dimension/attributes) exist on the data structure
	     */
        private void ValidateQueryComponents()
        {
            foreach (string currentComponetId in GetQueryComponentIds())
            {
                if (_dataStructure.GetComponent(currentComponetId) == null)
                {
                    throw new SdmxSemmanticException(
                        "Data Structure '" + _dataStructure.Urn + "' does not contain component with id: "
                        + currentComponetId);
                }
            }
        }
    }
}