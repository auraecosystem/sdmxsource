// -----------------------------------------------------------------------
// <copyright file="MaintainableMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    /// <summary>
    ///     MaintainableMutableSuperObject class
    /// </summary>
    public abstract class MaintainableMutableSuperObject : NameableMutableSuperObject, IMaintainableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="maintainable">The maintainable.</param>
        public MaintainableMutableSuperObject(IMaintainableSuperObject maintainable)
            : base(maintainable)
        {
            AgencyId = maintainable.AgencyId;
            Version = maintainable.Version;
            IsFinal = maintainable.Final;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="maintainable">The maintainable.</param>
        public MaintainableMutableSuperObject(IMaintainableObject maintainable)
            : base(maintainable)
        {
            AgencyId = maintainable.AgencyId;
            Version = maintainable.Version;
            IsFinal = maintainable.IsFinal.IsTrue;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableMutableSuperObject" /> class.
        /// </summary>
        public MaintainableMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets or sets the agency id of the agency maintaining this object
        /// </summary>
        public string AgencyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this maintainable is final
        /// </summary>
        public bool IsFinal { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this instance is stub.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is stub; otherwise, <c>false</c>.
        /// </value>
        public bool IsStub { get; set; }

        /// <summary>
        /// Gets or sets the version of this maintainable object
        /// </summary>
        public string Version { get; set; }
    }
}