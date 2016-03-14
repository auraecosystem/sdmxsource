// -----------------------------------------------------------------------
// <copyright file="MaintainableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    /// <summary>
    ///     MaintainableSuperObject class
    /// </summary>
    public abstract class MaintainableSuperObject : NameableSuperObject, IMaintainableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableSuperObject" /> class.
        /// </summary>
        /// <param name="maintainable">The maintainable.</param>
        public MaintainableSuperObject(IMaintainableObject maintainable)
            : base(maintainable)
        {
            // TODO AgencyId should be full agency
            BuiltFrom = maintainable;
            AgencyId = maintainable.AgencyId;
            Version = maintainable.Version;
            Final = maintainable.IsFinal != null && maintainable.IsFinal.IsTrue;
        }

        /// <summary>
        /// Gets the agency id of the agency maintaining this object
        /// </summary>
        public string AgencyId { get; private set; }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public IMaintainableObject BuiltFrom { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the maintainable is final
        /// </summary>
        public bool Final { get; private set; }

        /// <summary>
        /// Gets the version of this maintainable object
        /// </summary>
        public string Version { get; private set; }
    }
}