// -----------------------------------------------------------------------
// <copyright file="IMetadataAttributeMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     The MetadataAttributeMutableObject interface.
    /// </summary>
    public interface IMetadataAttributeMutableObject : IComponentMutableObject
    {
        /// <summary>
        ///     Gets or sets the max occurs.
        /// </summary>
        int? MaxOccurs { get; set; }

        /// <summary>
        ///     Gets the metadata attributes.
        /// </summary>
        IList<IMetadataAttributeMutableObject> MetadataAttributes { get; }

        /// <summary>
        ///     Gets or sets the min occurs.
        /// </summary>
        int? MinOccurs { get; set; }

        /// <summary>
        ///     Gets or sets the presentational.
        /// </summary>
        TertiaryBool Presentational { get; set; }
    }
}