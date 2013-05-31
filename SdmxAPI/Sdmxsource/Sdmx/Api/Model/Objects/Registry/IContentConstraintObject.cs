// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IContentConstraintObject.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   The ContentConstraintObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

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
        #region Public Properties

        /// <summary>
        /// Gets the metadata target region, or null if this is undefined.
        /// </summary>
        IMetadataTargetRegion MetadataTargetRegion { get; }

        /// <summary>
        ///     Gets the constraint attachment.
        /// </summary>
        new IConstraintAttachment ConstraintAttachment { get; }

        /// <summary>
        ///     Gets a value indicating whether the constraint is defining the actual data present for this constraint, false if it is defining the
        ///     allowed data
        /// </summary>
        /// <value> </value>
        bool IsDefiningActualDataPresent { get; }

        /// <summary>
        ///     Gets a CubeRegion where the Keys and Attributes are defining data is is not present or disallowed (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        ICubeRegion ExcludedCubeRegion { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either do not have data, or are not allowed to have data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        new IConstraintDataKeySet ExcludedSeriesKeys { get; }

        /// <summary>
        ///     Gets a CubeRegion where the Keys and Attributes are defining data that is present or allowed (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        ICubeRegion IncludedCubeRegion { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either have data, or are allowed to have data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        new IConstraintDataKeySet IncludedSeriesKeys { get; }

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

        #endregion
    }
}