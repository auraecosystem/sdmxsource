// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetMutableObject.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The MetadataTargetMutableObject interface.
    /// </summary>
    public interface IMetadataTargetMutableObject : IIdentifiableMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the constraint content target.
        /// </summary>
        IConstraintContentTargetMutableObject ConstraintContentTarget { get; set; }

        /// <summary>
        ///     Gets or sets the data set target.
        /// </summary>
        IDataSetTargetMutableObject DataSetTarget { get; set; }

        /// <summary>
        ///     Gets the identifiable target.
        /// </summary>
        IList<IIdentifiableTargetMutableObject> IdentifiableTarget { get; }

        /// <summary>
        ///     Gets or sets the key descriptor values target.
        /// </summary>
        IKeyDescriptorValuesTargetMutableObject KeyDescriptorValuesTarget { get; set; }

        /// <summary>
        ///     Gets or sets the report period target.
        /// </summary>
        IReportPeriodTargetMutableObject ReportPeriodTarget { get; set; }

        #endregion
    }
}