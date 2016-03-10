// -----------------------------------------------------------------------
// <copyright file="IDataAndMetadataSetMutableReference.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     The DataAndMetadataSetMutableReference interface.
    /// </summary>
    public interface IDataAndMetadataSetMutableReference
    {
        /// <summary>
        ///     Gets or sets the dataset referenced by data flow/provider/provision
        /// </summary>
        /// <value>
        ///     The <see cref="IStructureReference" />
        /// </value>
        IStructureReference DataSetReference { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether this is a dataset reference, false if it is a metadata set reference
        /// </summary>
        /// <value> </value>
        bool IsDataSetReference { get; set; }

        /// <summary>
        ///     Gets or sets the set id.
        /// </summary>
        string SetId { get; set; }
    }
}