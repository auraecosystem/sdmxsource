// -----------------------------------------------------------------------
// <copyright file="IHierarchicalCode.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX IHierarchical Code
    /// </summary>
    public interface IHierarchicalCode : IIdentifiableObject
    {
        /// <summary>
        ///     Gets the code id of the code being referenced, to be used in conjunction with the codelist alias ref
        /// </summary>
        /// <value> </value>
        string CodeId { get; }

        /// <summary>
        ///     Gets the codelist alias used to resolve this codelist reference, returns null if the reference is achieved by using
        ///     the
        ///     ICrossReference (getCodeReference() returns a value)
        /// </summary>
        /// <value> </value>
        string CodelistAliasRef { get; }

        /// <summary>
        ///     Gets the code referenced by this CodeRef, this will never be null as it will be resolved from the codelist alias
        ///     and code id
        /// </summary>
        /// <value> </value>
        ICrossReference CodeReference { get; }

        /// <summary>
        ///     Gets any child IHierarchicalCode Objects as a copy of the underlying list.
        ///     <p />
        ///     Gets an empty list if there are no child Objects
        /// </summary>
        IList<IHierarchicalCode> CodeRefs { get; }

        /// <summary>
        ///     Gets the level of this code ref @object in the hierarchy, 0 indexed
        /// </summary>
        /// <value> </value>
        int LevelInHierarchy { get; }

        /// <summary>
        ///     Gets the valid from.
        /// </summary>
        ISdmxDate ValidFrom { get; }

        /// <summary>
        ///     Gets the valid to.
        /// </summary>
        ISdmxDate ValidTo { get; }

        /// <summary>
        ///     The get level.
        /// </summary>
        /// <param name="acceptDefault">
        ///     level was not explicitly set on creation, if false, then will return the level if it was explicitly set, and will
        ///     return null if it wasn't.
        /// </param>
        /// <returns>
        ///     the level associated with this code
        /// </returns>
        ILevelObject GetLevel(bool acceptDefault);
    }
}