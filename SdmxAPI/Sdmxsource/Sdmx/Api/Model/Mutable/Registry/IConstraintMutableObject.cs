// -----------------------------------------------------------------------
// <copyright file="IConstraintMutableObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The ConstraintMutableObject interface.
    /// </summary>
    public interface IConstraintMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets or sets the constraint attachment.
        /// </summary>
        IConstraintAttachmentMutableObject ConstraintAttachment { get; set; }

        /// <summary>
        ///     Gets or sets the metadata keys that this constraint defines at ones that either do not have data, or are not
        ///     allowed to have data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        IConstraintDataKeySetMutableObject ExcludedMetadataKeys { get; set; }

        /// <summary>
        ///     Gets or sets the excluded series keys.
        /// </summary>
        IConstraintDataKeySetMutableObject ExcludedSeriesKeys { get; set; }

        /// <summary>
        ///     Gets or sets the metadata keys that this constraint defines at ones that either have data, or are allowed to have
        ///     data (depending on IsDefiningActualDataPresent value)
        /// </summary>
        IConstraintDataKeySetMutableObject IncludedMetadataKeys { get; set; }

        /// <summary>
        ///     Gets or sets the included series keys.
        /// </summary>
        IConstraintDataKeySetMutableObject IncludedSeriesKeys { get; set; }
    }
}