// -----------------------------------------------------------------------
// <copyright file="IHierarchicalCodelistMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

    #endregion

    /// <summary>
    ///     The HierarchicalCodelistMutableObject interface.
    /// </summary>
    public interface IHierarchicalCodelistMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets the codelist ref.
        /// </summary>
        IList<ICodelistRefMutableObject> CodelistRef { get; }

        /// <summary>
        ///     Gets the hierarchies.
        /// </summary>
        IList<IHierarchyMutableObject> Hierarchies { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IHierarchicalCodelistObject ImmutableInstance { get; }

        /// <summary>
        ///     The add codelist ref.
        /// </summary>
        /// <param name="codelistRef">
        ///     The codelist ref.
        /// </param>
        void AddCodelistRef(ICodelistRefMutableObject codelistRef);

        /// <summary>
        ///     The add hierarchies.
        /// </summary>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        void AddHierarchies(IHierarchyMutableObject hierarchy);
    }
}