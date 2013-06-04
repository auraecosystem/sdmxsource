// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMetadataTarget.cs" company="EUROSTAT">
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
//   The MetadataTarget interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The MetadataTarget interface.
    /// </summary>
    public interface IMetadataTarget : IIdentifiableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the constraint content target.
        /// </summary>
        IConstraintContentTarget ConstraintContentTarget { get; }

        /// <summary>
        ///     Gets the data set target.
        /// </summary>
        IDataSetTarget DataSetTarget { get; }

        /// <summary>
        ///     Gets the identifiable target.
        /// </summary>
        IList<IIdentifiableTarget> IdentifiableTarget { get; }

        /// <summary>
        ///     Gets the key descriptor values target.
        /// </summary>
        IKeyDescriptorValuesTarget KeyDescriptorValuesTarget { get; }

        /// <summary>
        ///     Gets the report period target.
        /// </summary>
        IReportPeriodTarget ReportPeriodTarget { get; }

        #endregion
    }
}