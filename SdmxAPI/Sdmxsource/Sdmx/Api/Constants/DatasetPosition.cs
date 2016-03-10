// -----------------------------------------------------------------------
// <copyright file="DatasetPosition.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     Contains a list of possible position in a dataset
    /// </summary>
    public enum DatasetPosition
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Position is at the dataset level
        /// </summary>
        Dataset, 

        /// <summary>
        ///     Position is at the dataset attribute level
        /// </summary>
        DatasetAttribute, 

        /// <summary>
        ///     Position is at the series level
        /// </summary>
        Series, 

        /// <summary>
        ///     Position is at the series key level
        /// </summary>
        SeriesKey, 

        /// <summary>
        ///     Position is at the series key attribute level
        /// </summary>
        SeriesKeyAttribute, 

        /// <summary>
        ///     Position is at the group level
        /// </summary>
        Group, 

        /// <summary>
        ///     Position is at the group key level
        /// </summary>
        GroupKey, 

        /// <summary>
        ///     Position is at the group key attribute level
        /// </summary>
        GroupKeyAttribute, 

        // GROUP_SERIES_KEY,
        // GROUP_SERIES_KEY_ATTRIBUTE,

        /// <summary>
        ///     Position is at the observation level
        /// </summary>
        Observation, 

        /// <summary>
        ///     Position is at the observation attribute level
        /// </summary>
        ObservationAttribute, 

        /// <summary>
        ///     Position is at the series level, when the series also contains the observation information (SDMX 2.1 only)
        /// </summary>
        ObservationAsSeries
    }
}