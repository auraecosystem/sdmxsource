// -----------------------------------------------------------------------
// <copyright file="IDatasetHeader.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Header
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Contains information specifically related to a single dataset
    /// </summary>
    public interface IDatasetHeader
    {
        /// <summary>
        ///     Gets the action for this dataset, defaults to INFORMATION
        /// </summary>
        /// <value> </value>
        DatasetAction Action { get; }

        /// <summary>
        ///     Gets a reference to the data provider for this data.
        /// </summary>
        /// <value> returns null if there is no reference </value>
        IMaintainableRefObject DataProviderReference { get; }

        /// <summary>
        ///     Gets an id for the dataset
        /// </summary>
        /// <value> returns null if no id was given </value>
        string DatasetId { get; }

        /// <summary>
        ///     Gets a IDatasetStructureReference containing information about what structure is used to describe the structure of
        ///     this dataset
        /// </summary>
        /// <value> returns null if there is no reference </value>
        IDatasetStructureReference DataStructureReference { get; }

        /// <summary>
        ///     Gets the reporting end date for this dataset
        /// </summary>
        /// <value> returns null if there is no publication period defined </value>
        string PublicationPeriod { get; }

        /// <summary>
        ///     Gets the reporting end date for this dataset
        /// </summary>
        /// <value> returns -1 if there is no publication year given defined </value>
        int PublicationYear { get; }

        /// <summary>
        ///     Gets the reporting begin date for this dataset
        /// </summary>
        /// <value> returns null if there is no reporting begin date defined </value>
        DateTime ReportingBeginDate { get; }

        /// <summary>
        ///     Gets the reporting end date for this dataset
        /// </summary>
        /// <value> returns null if there is no reporting end date defined </value>
        DateTime ReportingEndDate { get; }

        /// <summary>
        ///     Gets a value indicating whether TimeSeries is true.
        ///     True if the DataReaderEngine is reading time series data (observations iterate over time).  If false time will be
        ///     at the series level
        /// </summary>
        /// <value> </value>
        bool Timeseries { get; }

        /// <summary>
        ///     Gets the reporting end date for this dataset
        /// </summary>
        /// <value> returns null if there is no valid from date defined </value>
        DateTime ValidFrom { get; }

        /// <summary>
        ///     Gets the reporting end date for this dataset
        /// </summary>
        /// <value> returns null if there is no valid to defined </value>
        DateTime ValidTo { get; }

        /// <summary>
        ///     Creates a new IDatasetHeader, copying over all the attributes of this header, but replacing the
        ///     IDatasetStructureReference with the one passed in
        /// </summary>
        /// <param name="datasetStructureReference">
        ///     Dataset structure
        /// </param>
        /// <returns>
        ///     The <see cref="IDatasetHeader" /> .
        /// </returns>
        IDatasetHeader ModifyDataStructureReference(IDatasetStructureReference datasetStructureReference);
    }
}