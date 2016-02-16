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
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
using Org.Sdmxsource.Util.Extensions;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Registry
{
    /// <summary>
    /// ProvisionAgreementSuperObject
    /// </summary>
    public class ProvisionAgreementSuperObject : MaintainableSuperObject, IProvisionAgreementSuperObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProvisionAgreementSuperObject"/> class.
        /// </summary>
        /// <param name="provisionAgreement">The provision agreement.</param>
        /// <param name="dataflowSuperBean">The dataflow super bean.</param>
        /// <param name="dataProviderBean">The data provider bean.</param>
        /// <exception cref="SdmxSemmanticException">Error creating provision agreement super bean :  + provisionAgreement.Urn</exception>
        public ProvisionAgreementSuperObject(IProvisionAgreementObject provisionAgreement,
            IDataflowSuperObject dataflowSuperBean,
            IDataProvider dataProviderBean) : base(provisionAgreement)
        {
            BuiltFrom = provisionAgreement;
            DataflowSuperObject = dataflowSuperBean;
            DataProvider = dataProviderBean;
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(
                    "Error creating provision agreement super bean : " + provisionAgreement.Urn, e);
            }
        }


        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.AddAll(DataflowSuperObject.CompositeObjects);
                returnSet.Add(DataProvider.MaintainableParent);
                return returnSet;
            }
        }

        public IProvisionAgreementObject BuiltFrom { get; private set; }
        public IDataProvider DataProvider { get; private set; }
        public IDataflowSuperObject DataflowSuperObject { get; private set; }

        private void Validate()
        {
            if (DataflowSuperObject == null)
            {
                throw new SdmxSemmanticException("Madatory Dataflow not provided");
            }
            if (DataProvider == null)
            {
                throw new SdmxSemmanticException("Madatory Dataflow not provided");
            }
        }
    }
}