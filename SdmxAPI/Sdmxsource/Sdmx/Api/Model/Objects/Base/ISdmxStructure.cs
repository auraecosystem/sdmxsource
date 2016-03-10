// -----------------------------------------------------------------------
// <copyright file="ISdmxStructure.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An ISdmxStructure is a @object which represents an SDMX Structural metadata artefact, such as a Code / Codelist
    ///     etc.
    /// </summary>
    public interface ISdmxStructure : ISdmxObject
    {
        /// <summary>
        ///     Gets a set of identifiable that are contained within this identifiable
        /// </summary>
        /// <value> </value>
        ISet<IIdentifiableObject> IdentifiableComposites { get; }

        /// <summary>
        ///     Gets the first identifiable parent of this SDMXObject
        ///     <p />
        ///     If this is a MaintainableObject, then there will be no parent to return, so will return a value of null
        /// </summary>
        /// <value> </value>
        IIdentifiableObject IdentifiableParent { get; }

        /// <summary>
        ///     Gets the maintainable parent, by recurring up the parent tree to find
        ///     If this is a maintainable then it will return a reference to itself.
        /// </summary>
        /// <value> </value>
        IMaintainableObject MaintainableParent { get; }

        /// <summary>
        ///     Gets the parent that this SdmxObject belongs to.
        ///     If this is a Maintainable Object, then there will be no parent to return, so will return a value of null
        /// </summary>
        /// <value> </value>
        new ISdmxStructure Parent { get; }
    }
}