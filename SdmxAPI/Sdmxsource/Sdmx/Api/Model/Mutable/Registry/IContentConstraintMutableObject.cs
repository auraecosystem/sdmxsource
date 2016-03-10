// -----------------------------------------------------------------------
// <copyright file="IContentConstraintMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The ContentConstraintMutableObject interface.
    /// </summary>
    public interface IContentConstraintMutableObject : IConstraintMutableObject
    {
        /// <summary>
        ///     Gets or sets the excluded cube region.
        /// </summary>
        ICubeRegionMutableObject ExcludedCubeRegion { get; set; }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        new IContentConstraintObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the included cube region.
        /// </summary>
        ICubeRegionMutableObject IncludedCubeRegion { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is defining actual data present.
        /// </summary>
        bool IsDefiningActualDataPresent { get; set; }

        /// <summary>
        ///     Gets or sets the metadata target region
        /// </summary>
        IMetadataTargetRegionMutableObject MetadataTargetRegion { get; set; }

        /// <summary>
        ///     Gets or sets the reference period.
        /// </summary>
        IReferencePeriodMutableObject ReferencePeriod { get; set; }

        /// <summary>
        ///     Gets or sets the release calendar.
        /// </summary>
        IReleaseCalendarMutableObject ReleaseCalendar { get; set; }
    }
}