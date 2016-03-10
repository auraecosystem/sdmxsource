// -----------------------------------------------------------------------
// <copyright file="IComputationObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Process
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     ComputationType describes a computation in a process.
    /// </summary>
    public interface IComputationObject : IAnnotableObject
    {
        /// <summary>
        ///     Gets the description describe the computation in any form desired by the user
        ///     (these are informational rather than machine-actionable),
        ///     and so may be supplied in multiple, parallel-language versions,
        /// </summary>
        /// <value> </value>
        IList<ITextTypeWrapper> Description { get; }

        /// <summary>
        ///     Gets the localID attribute is an optional identification for the computation within the process.
        /// </summary>
        /// <value> </value>
        string LocalId { get; }

        /// <summary>
        ///     Gets the softwareLanguage attribute holds the coding language that the software package used to perform the
        ///     computation is written in.
        /// </summary>
        /// <value> </value>
        string SoftwareLanguage { get; }

        /// <summary>
        ///     Gets the softwarePackage attribute holds the name of the software package that is used to perform the computation.
        /// </summary>
        /// <value> </value>
        string SoftwarePackage { get; }

        /// <summary>
        ///     Gets the softwareVersion attribute hold the version of the software package that is used to perform that
        ///     computation.
        /// </summary>
        /// <value> </value>
        string SoftwareVersion { get; }
    }
}