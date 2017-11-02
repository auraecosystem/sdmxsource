// -----------------------------------------------------------------------
// <copyright file="ReportingPeriodDataWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2017-10-02
//   Copyright (c) 2012, 2017 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    using System;

    using Api.Constants;
    using Api.Constants.InterfaceConstant;
    using Api.Engine;
    using Api.Model;
    using Api.Model.Header;
    using Api.Model.Objects.Base;
    using Api.Model.Objects.DataStructure;

    using SdmxObjects.Model.Objects.Base;

    using Sdmxsource.Util;

    using Util.Date;

    /// <inheritdoc />
    /// <summary>
    /// ReportingPeriodDataWriterEngine
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Engine.IDataWriterEngine" />
    public class ReportingPeriodDataWriterEngine : IDataWriterEngine
    {
        /// <summary>
        /// The decorated engine
        /// </summary>
        private readonly IDataWriterEngine _decoratedEngine;
        
        /// <summary>
        /// The reporting period converter
        /// </summary>
        private readonly ReportingTimePeriod _reportingPeriodConverter;
        
        /// <summary>
        /// The reporting start year date
        /// </summary>
        private readonly string _reportingStartYearDate;

        /// <summary>
        /// The dimension at observation
        /// </summary>
        private string _dimensionAtObservation;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportingPeriodDataWriterEngine"/> class.
        /// </summary>
        /// <param name="decoratedEngine">The decorated engine.</param>
        /// <param name="reportingStartYearDate">The reporting start year date.</param>
        public ReportingPeriodDataWriterEngine(IDataWriterEngine decoratedEngine, string reportingStartYearDate)
        {
            this._decoratedEngine = decoratedEngine;
            this._reportingStartYearDate = reportingStartYearDate;
            this._reportingPeriodConverter = new ReportingTimePeriod();
        }

        /// <inheritdoc />
        public void Close(params IFooterMessage[] footer)
        {
            this._decoratedEngine.Close(footer);
        }

        /// <inheritdoc />
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this._decoratedEngine.Dispose();
        }

        /// <inheritdoc />
        public void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            this._decoratedEngine.StartDataset(dataflow, dsd, header, annotations);
            if (!string.IsNullOrWhiteSpace(this._reportingStartYearDate))
            {
                this._decoratedEngine.WriteAttributeValue("REPORTING_START_YEAR_DATE", this._reportingStartYearDate);
            }

            if (header != null && header.DataStructureReference != null)
            {
                this._dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(this._dimensionAtObservation))
            {
                this._dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }
        }

        /// <inheritdoc />
        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            this._decoratedEngine.StartGroup(groupId, annotations);
        }

        /// <inheritdoc />
        public void StartSeries(params IAnnotation[] annotations)
        {
            this._decoratedEngine.StartSeries();
        }

        /// <inheritdoc />
        public void WriteAttributeValue(string id, string valueRen)
        {
            this._decoratedEngine.WriteAttributeValue(id, valueRen);
        }

        /// <inheritdoc />
        public void WriteGroupKeyValue(string id, string valueRen)
        {
            this._decoratedEngine.WriteGroupKeyValue(id, valueRen);
        }

        /// <inheritdoc />
        public void WriteHeader(IHeader header)
        {
            this._decoratedEngine.WriteHeader(header);
        }

        /// <inheritdoc />
        public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            this.WriteObservation(this._dimensionAtObservation, obsConceptValue, obsValue, annotations);
        }

        /// <inheritdoc />
        public void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            if (DimensionObject.TimeDimensionFixedId.Equals(observationConceptId) && !this._reportingPeriodConverter.CheckReportingPeriod(obsConceptValue, this._reportingStartYearDate))
            {
                var newValue = this._reportingPeriodConverter.ToReportingPeriod(new SdmxDateCore(obsConceptValue), this._reportingStartYearDate);
                this._decoratedEngine.WriteObservation(observationConceptId, newValue, obsValue, annotations);
            }
            else
            {
                this._decoratedEngine.WriteObservation(observationConceptId, obsConceptValue, obsValue, annotations);
            }
        }

        /// <inheritdoc />
        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            this.WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
        }

        /// <inheritdoc />
        public void WriteSeriesKeyValue(string id, string value)
        {
            if (DimensionObject.TimeDimensionFixedId.Equals(id) && !this._reportingPeriodConverter.CheckReportingPeriod(value, this._reportingStartYearDate))
            {
                var newValue = this._reportingPeriodConverter.ToReportingPeriod(new SdmxDateCore(value), this._reportingStartYearDate);
                this._decoratedEngine.WriteSeriesKeyValue(id, newValue);
            }
            else
            {
                this._decoratedEngine.WriteSeriesKeyValue(id, value);
            }
        }
    }
}