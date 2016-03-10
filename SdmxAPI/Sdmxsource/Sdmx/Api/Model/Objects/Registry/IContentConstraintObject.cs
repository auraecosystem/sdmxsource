// -----------------------------------------------------------------------
// <copyright file="IContentConstraintObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;

    #endregion

    /// <summary>
    ///     The ContentConstraintObject interface.
    /// </summary>
    public interface IContentConstraintObject : IConstraintObject
    {
        /// <summary>
        ///     Gets the constraint attachment.
        /// </summary>
        new IConstraintAttachment ConstraintAttachment { get; }

        /// <summary>
        ///     Gets a CubeRegion where the Keys and Attributes are defining data is is not present or disallowed (depending on
        ///     isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        ICubeRegion ExcludedCubeRegion { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either do not have data, or are not allowed to have
        ///     data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        new IConstraintDataKeySet ExcludedSeriesKeys { get; }

        /// <summary>
        ///     Gets a CubeRegion where the Keys and Attributes are defining data that is present or allowed (depending on
        ///     isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        ICubeRegion IncludedCubeRegion { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either have data, or are allowed to have data
        ///     (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        new IConstraintDataKeySet IncludedSeriesKeys { get; }

        /// <summary>
        ///     Gets a value indicating whether the constraint is defining the actual data present for this constraint, false if it
        ///     is defining the
        ///     allowed data
        /// </summary>
        /// <value> </value>
        bool IsDefiningActualDataPresent { get; }

        /// <summary>
        ///     Gets the metadata target region, or null if this is undefined.
        /// </summary>
        IMetadataTargetRegion MetadataTargetRegion { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IContentConstraintMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets the reference period.
        /// </summary>
        IReferencePeriod ReferencePeriod { get; }

        /// <summary>
        ///     Gets the release calendar.
        /// </summary>
        IReleaseCalendar ReleaseCalendar { get; }
    }
}