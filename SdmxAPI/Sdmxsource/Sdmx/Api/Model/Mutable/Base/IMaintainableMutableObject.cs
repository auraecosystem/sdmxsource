// -----------------------------------------------------------------------
// <copyright file="IMaintainableMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The MaintainableMutableObject interface.
    /// </summary>
    public interface IMaintainableMutableObject : INameableMutableObject
    {
        /// <summary>
        ///     Gets or sets the agency id.
        /// </summary>
        string AgencyId { get; set; }

        /// <summary>
        ///     Gets or sets the end date.
        /// </summary>
        DateTime? EndDate { get; set; }

        /// <summary>
        ///     Gets or sets the external reference.
        /// </summary>
        TertiaryBool ExternalReference { get; set; }

        /// <summary>
        ///     Gets or sets the final structure.
        /// </summary>
        TertiaryBool FinalStructure { get; set; }

        /// <summary>
        ///     Gets a representation of itself in a Object which can not be modified, modifications to the mutable Object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        IMaintainableObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets or sets the service url.
        /// </summary>
        Uri ServiceURL { get; set; }

        /// <summary>
        ///     Gets or sets the start date.
        /// </summary>
        DateTime? StartDate { get; set; }

        /// <summary>
        ///     Gets or sets the structure url.
        /// </summary>
        Uri StructureURL { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether stub.
        /// </summary>
        bool Stub { get; set; }

        /// <summary>
        ///     Gets or sets the version.
        /// </summary>
        string Version { get; set; }
    }
}