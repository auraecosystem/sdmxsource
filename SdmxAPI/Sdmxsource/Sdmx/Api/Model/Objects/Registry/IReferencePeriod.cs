// -----------------------------------------------------------------------
// <copyright file="IReferencePeriod.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Represents an SDMX Reference Period
    /// </summary>
    public interface IReferencePeriod : ISdmxStructure
    {
        /// <summary>
        ///     Gets an inclusive end time for the reference period
        /// </summary>
        /// <value> an inclusive end time for the reference period, not null </value>
        ISdmxDate EndTime { get; }

        /// <summary>
        ///     Gets an inclusive start time for the reference period
        /// </summary>
        /// <value> an inclusive start time for the reference period, not null </value>
        ISdmxDate StartTime { get; }

        /// <summary>
        ///     Gets a mutable version
        /// </summary>
        /// <returns>
        ///     The <see cref="IReferencePeriodMutableObject" /> .
        /// </returns>
        IReferencePeriodMutableObject CreateMutableObject();
    }
}