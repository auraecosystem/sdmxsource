// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetMutableObject.cs" company="EUROSTAT">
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
    }
}