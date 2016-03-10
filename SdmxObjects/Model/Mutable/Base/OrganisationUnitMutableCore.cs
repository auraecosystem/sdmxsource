// -----------------------------------------------------------------------
// <copyright file="OrganisationUnitMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The organisation unit mutable core.
    /// </summary>
    [Serializable]
    public class OrganisationUnitMutableCore : OrganisationMutableObjectCore, IOrganisationUnitMutableObject
    {
        /// <summary>
        ///     The _parent unit
        /// </summary>
        private string _parentUnit;

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public OrganisationUnitMutableCore(IOrganisationUnit objTarget)
            : base(objTarget)
        {
            this._parentUnit = objTarget.ParentUnit;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="OrganisationUnitMutableCore" /> class.
        /// </summary>
        public OrganisationUnitMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnit))
        {
        }

        /// <summary>
        ///     Gets or sets the id of the parent organisation unit, or null if there is none
        /// </summary>
        public string ParentUnit
        {
            get
            {
                return _parentUnit;
            }

            set
            {
                this._parentUnit = value;
            }
        }
    }
}