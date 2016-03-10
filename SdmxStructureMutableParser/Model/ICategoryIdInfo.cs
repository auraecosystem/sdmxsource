// -----------------------------------------------------------------------
// <copyright file="ICategoryIdInfo.cs" company="EUROSTAT">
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
    /// <summary>
    ///     The CategoryIdInfo interface.
    /// </summary>
    public interface ICategoryIdInfo
    {
        /// <summary>
        ///     Gets or sets the category id.
        /// </summary>
        ICategoryIdInfo CategoryId { get; set; }

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        string ID { get; set; }

        /// <summary>
        ///     Gets or sets the parent.
        /// </summary>
        ICategoryIdInfo Parent { get; set; }

        /// <summary>
        ///     Gets or sets the CategoryRef that reference this Category ID.
        /// </summary>
        IReferenceInfo ReferenceFrom { get; set; }

        /// <summary>
        ///     Gets or sets the version.
        /// </summary>
        string Version { get; set; }
    }
}