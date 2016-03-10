// -----------------------------------------------------------------------
// <copyright file="IReportPeriodTarget.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ReportPeriodTarget interface.
    /// </summary>
    public interface IReportPeriodTarget : IIdentifiableObject
    {
        /// <summary>
        ///     Gets the end time of the report period target, null if undefined
        /// </summary>
        /// <value> </value>
        ISdmxDate EndTime { get; }

        /// <summary>
        ///     Gets the start time of the report period target, null if undefined
        /// </summary>
        /// <value> </value>
        ISdmxDate StartTime { get; }

        /// <summary>
        ///     Gets the text type of this report period target, defaults to TEXT_TYPE.OBSERVATIONAL_TIME_PERIOD
        /// </summary>
        /// <value> </value>
        TextType TextType { get; }
    }
}