// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRegistrationObjectBase.cs" company="EUROSTAT">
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
//   The RegistrationObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The RegistrationObjectBase interface.
    /// </summary>
    public interface IRegistrationObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the BuidlFrom object
        /// </summary>
        new IRegistrationObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the data source.
        /// </summary>
        IDataSource DataSource { get; }

        /// <summary>
        ///     Gets the index attribtues.
        /// </summary>
        TertiaryBool IndexAttribtues { get; }

        /// <summary>
        ///     Gets the index dataset.
        /// </summary>
        TertiaryBool IndexDataset { get; }

        /// <summary>
        ///     Gets the index reporting period.
        /// </summary>
        TertiaryBool IndexReportingPeriod { get; }

        /// <summary>
        ///     Gets the index time series.
        /// </summary>
        TertiaryBool IndexTimeSeries { get; }

        /// <summary>
        ///     Gets the last updated.
        /// </summary>
        ISdmxDate LastUpdated { get; }

        /// <summary>
        ///     Gets the provision agreement that this registration is referencing
        /// </summary>
        /// <value> </value>
        IProvisionAgreementObjectBase ProvisionAgreement { get; }

        /// <summary>
        ///     Gets the valid from.
        /// </summary>
        ISdmxDate ValidFrom { get; }

        /// <summary>
        ///     Gets the valid to.
        /// </summary>
        ISdmxDate ValidTo { get; }

        #endregion
    }
}