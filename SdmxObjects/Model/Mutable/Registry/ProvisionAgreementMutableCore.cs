// -----------------------------------------------------------------------
// <copyright file="ProvisionAgreementMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;

    /// <summary>
    ///     The provision agreement mutable core.
    /// </summary>
    [Serializable]
    public class ProvisionAgreementMutableCore : MaintainableMutableCore<IProvisionAgreementObject>, 
                                                 IProvisionAgreementMutableObject
    {
        /// <summary>
        ///     The dataprovider ref.
        /// </summary>
        private IStructureReference dataproviderRef;

        /// <summary>
        ///     The structure useage.
        /// </summary>
        private IStructureReference structureUseage;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementMutableCore" /> class.
        /// </summary>
        public ProvisionAgreementMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProvisionAgreementMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public ProvisionAgreementMutableCore(IProvisionAgreementObject objTarget)
            : base(objTarget)
        {
            if (objTarget.StructureUseage != null)
            {
                this.structureUseage = objTarget.StructureUseage.CreateMutableInstance();
            }

            if (objTarget.DataproviderRef != null)
            {
                this.dataproviderRef = objTarget.DataproviderRef.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the dataprovider ref.
        /// </summary>
        public virtual IStructureReference DataproviderRef
        {
            get
            {
                return this.dataproviderRef;
            }

            set
            {
                this.dataproviderRef = value;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IProvisionAgreementObject ImmutableInstance
        {
            get
            {
                return new ProvisionAgreementObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets or sets the structure usage.
        /// </summary>
        public virtual IStructureReference StructureUsage
        {
            get
            {
                return this.structureUseage;
            }

            set
            {
                this.structureUseage = value;
            }
        }
    }
}