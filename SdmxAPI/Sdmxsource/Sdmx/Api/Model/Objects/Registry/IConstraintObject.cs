// -----------------------------------------------------------------------
// <copyright file="IConstraintObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The ConstraintObject interface.
    /// </summary>
    public interface IConstraintObject : IMaintainableObject
    {
        /// <summary>
        ///     Gets the structure(s) that this constraint is constraining
        /// </summary>
        /// <value> </value>
        IConstraintAttachment ConstraintAttachment { get; }

        /// <summary>
        ///     Gets the Metadata keys that this constraint defines as ones that either
        ///     do not have data, or are not allowed to have data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        IConstraintDataKeySet ExcludedMetadataKeys { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either do not have data, or are not allowed to have
        ///     data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        IConstraintDataKeySet ExcludedSeriesKeys { get; }

        /// <summary>
        ///     Gets the Metadata keys that this constraint defines as ones that either
        ///     have data, or are allowed to have data (depending on isDefiningActualDataPresent() value)
        /// </summary>
        IConstraintDataKeySet IncludedMetadataKeys { get; }

        /// <summary>
        ///     Gets the series keys that this constraint defines at ones that either have data, or are allowed to have data
        ///     (depending on isDefiningActualDataPresent() value)
        /// </summary>
        /// <value> </value>
        IConstraintDataKeySet IncludedSeriesKeys { get; }
    }
}