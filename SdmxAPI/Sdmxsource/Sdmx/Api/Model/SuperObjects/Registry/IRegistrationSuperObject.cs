// -----------------------------------------------------------------------
// <copyright file="IRegistrationSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     The RegistrationObjectBase interface.
    /// </summary>
    public interface IRegistrationSuperObject : IMaintainableSuperObject
    {
        /// <summary>
        ///     Gets the Build From object
        /// </summary>
        new IRegistrationObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the data source.
        /// </summary>
        IDataSource DataSource { get; }

        /// <summary>
        ///     Gets the index attributes.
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
        IProvisionAgreementSuperObject ProvisionAgreement { get; }

        /// <summary>
        ///     Gets the valid from.
        /// </summary>
        ISdmxDate ValidFrom { get; }

        /// <summary>
        ///     Gets the valid to.
        /// </summary>
        ISdmxDate ValidTo { get; }
    }
}