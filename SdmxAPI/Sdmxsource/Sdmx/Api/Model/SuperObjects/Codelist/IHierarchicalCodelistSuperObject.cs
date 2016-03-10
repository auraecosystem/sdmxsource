// -----------------------------------------------------------------------
// <copyright file="IHierarchicalCodelistSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     A hierarchical codelist is made up of one or more hierarchies,
    ///     each containing codes, which can be hierarchical, where the definition
    ///     of each code is in a SDMX codelist.
    ///     <p />
    ///     Note that the hierarchical codelist allows the same code to be used in more than one hierarchy.
    /// </summary>
    public interface IHierarchicalCodelistSuperObject : IMaintainableSuperObject
    {
        /// <summary>
        ///     Gets the set of hierarchies that this hierarchical codelist
        ///     has reference to
        /// </summary>
        ISet<IHierarchySuperObject<IHierarchicalCodelistSuperObject>> Hierarchies { get; }
    }
}