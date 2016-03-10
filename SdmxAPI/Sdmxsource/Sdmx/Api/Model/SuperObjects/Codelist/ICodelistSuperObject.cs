// -----------------------------------------------------------------------
// <copyright file="ICodelistSuperObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     A ICodelistSuperObject is a container for codes.
    /// </summary>
    public interface ICodelistSuperObject : IMaintainableSuperObject
    {
        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value> The ICodelistObject that this ICodelistSuperObject was built from. </value>
        new ICodelistObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the codes in this codelist. As codes are hierarchical only the top level codes, with no parents, will be
        ///     returned.
        /// </summary>
        /// <value> the codes in this codelist. </value>
        IList<ICodeSuperObject> Codes { get; }

        /// <summary>
        ///     Iterates through the code hierarchy and returns the ICodeSuperObject that has the same id as that supplied.
        /// </summary>
        /// <param name="id">
        ///     the id of a ICodeSuperObject to search for.
        /// </param>
        /// <returns>
        ///     the matching ICodeSuperObject or null if there was no match.
        /// </returns>
        ICodeSuperObject GetCodeByValue(string id);
    }
}