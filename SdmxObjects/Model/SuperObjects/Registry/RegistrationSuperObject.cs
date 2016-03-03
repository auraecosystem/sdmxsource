/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry
{
    /// <summary>
    /// RegistrationSuperObject
    /// </summary>
    public class RegistrationSuperObject : MaintainableSuperObject, IRegistrationSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegistrationSuperObject"/> class.
        /// </summary>
        /// <param name="reigstrationbean">The reigstrationbean.</param>
        /// <param name="provBean">The prov bean.</param>
        public RegistrationSuperObject(IRegistrationObject reigstrationbean, IProvisionAgreementSuperObject provBean)
            : base(reigstrationbean)
        {
            ProvisionAgreement = provBean;
            BuiltFrom = reigstrationbean;
        }

        public IRegistrationObject BuiltFrom { get; private set; }
        public IDataSource DataSource { get { return BuiltFrom.DataSource; }}
        public TertiaryBool IndexAttribtues { get { return BuiltFrom.IndexAttribtues; } }
        public TertiaryBool IndexDataset { get { return BuiltFrom.IndexDataset; } }
        public TertiaryBool IndexReportingPeriod { get { return BuiltFrom.IndexReportingPeriod; } }
        public TertiaryBool IndexTimeSeries { get { return BuiltFrom.IndexTimeseries; } }
        public ISdmxDate LastUpdated { get { return BuiltFrom.LastUpdated; }}
        public IProvisionAgreementSuperObject ProvisionAgreement { get; private set; }
        public ISdmxDate ValidFrom { get { return BuiltFrom.ValidFrom; } }
        public ISdmxDate ValidTo { get { return BuiltFrom.ValidTo; } }

        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.AddAll(ProvisionAgreement.CompositeObjects);
                return returnSet;
            }
        }
    }
}