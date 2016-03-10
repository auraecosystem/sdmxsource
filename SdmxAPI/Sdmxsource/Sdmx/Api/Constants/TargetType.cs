// -----------------------------------------------------------------------
// <copyright file="TargetType.cs" company="EUROSTAT">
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
    ///     TODO: Update summary.
    /// </summary>
    public enum TargetType
    {
        /// <summary>
        ///     Data set
        /// </summary>
        Dataset, 

        /// <summary>
        ///     Report Period
        /// </summary>
        ReportPeriod, 

        /// <summary>
        ///     the Identifiable
        /// </summary>
        Identifiable, 

        /// <summary>
        ///     The Constraint
        /// </summary>
        Constraint, 

        /// <summary>
        ///     Data Key
        /// </summary>
        DataKey
    }
}