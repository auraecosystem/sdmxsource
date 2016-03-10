// -----------------------------------------------------------------------
// <copyright file="ReferenceInfo.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxStructureMutableParser.Model
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     A class that hold the SDMX v2.0 <c>QueryStructureRequest</c> reference information
    /// </summary>
    public class ReferenceInfo : IReferenceInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ReferenceInfo" /> class.
        /// </summary>
        /// <param name="sdmxStructure">
        ///     The sdmx structure.
        /// </param>
        public ReferenceInfo(SdmxStructureEnumType sdmxStructure)
        {
            this.SdmxStructure = sdmxStructure;
        }

        /// <summary>
        ///     Gets or sets the agency ID
        /// </summary>
        public string AgencyId { get; set; }

        /// <summary>
        ///     Gets or sets the ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        ///     Gets or sets the reference from.
        /// </summary>
        public INameableMutableObject ReferenceFrom { get; set; }

        /// <summary>
        ///     Gets the sdmx structure.
        /// </summary>
        public SdmxStructureEnumType SdmxStructure { get; private set; }

        /// <summary>
        ///     Gets or sets the urn.
        /// </summary>
        public Uri URN { get; set; }

        /// <summary>
        ///     Gets or sets the version.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        ///     Create and returns a <see cref="IStructureReference" /> from the <see cref="ID" />, <see cref="AgencyId" />,
        ///     <see cref="Version" />
        ///     and <see cref="SdmxStructure" />
        /// </summary>
        /// <param name="items">
        ///     Optional. Items
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureReference" />.
        /// </returns>
        public IStructureReference CreateReference(params string[] items)
        {
            return new StructureReferenceImpl(this.AgencyId, this.ID, this.Version, this.SdmxStructure, items);
        }
    }
}