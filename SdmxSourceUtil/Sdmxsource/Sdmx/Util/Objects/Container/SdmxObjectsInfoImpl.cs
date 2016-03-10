// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsInfoImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects.Container
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    ///     The sdmx objects info impl.
    /// </summary>
    public class SdmxObjectsInfoImpl : ISdmxObjectsInfo
    {
        /// <summary>
        ///     The _agency metadata.
        /// </summary>
        private IList<IAgencyMetadata> _agencyMetadata;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsInfoImpl" /> class.
        /// </summary>
        public SdmxObjectsInfoImpl()
        {
            this._agencyMetadata = new List<IAgencyMetadata>();
        }

        /// <summary>
        ///     Gets or sets the agency metadata.
        /// </summary>
        public IList<IAgencyMetadata> AgencyMetadata
        {
            get
            {
                return this._agencyMetadata;
            }

            set
            {
                if (value == null)
                {
                    this._agencyMetadata = new List<IAgencyMetadata>();
                }
                else
                {
                    this._agencyMetadata = value;
                }
            }
        }

        /// <summary>
        ///     Gets or sets the number maintainables.
        /// </summary>
        public int NumberMaintainables
        {
            get
            {
                int i = 0;

                /* foreach */
                foreach (IAgencyMetadata currentAgencyMetadata in this.AgencyMetadata)
                {
                    i += currentAgencyMetadata.NumberMaintainables;
                }

                return i;
            }

            set
            {
                // DO NOTHING - this is here for passing to external applications
            }
        }
    }
}