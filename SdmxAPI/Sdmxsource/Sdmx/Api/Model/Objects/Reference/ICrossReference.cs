// -----------------------------------------------------------------------
// <copyright file="ICrossReference.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     A Cross Reference is a fully formed (all parameters present) immutable structure reference.
    ///     <p />
    ///     A Cross Reference uniquely references a single structure
    /// </summary>
    public interface ICrossReference : IStructureReference
    {
        /// <summary>
        ///     Gets the structure that this cross reference belongs to
        /// </summary>
        /// <value> </value>
        ISdmxObject ReferencedFrom { get; }

        /// <summary>
        ///     Creates a mutable instance of this cross reference
        /// </summary>
        /// <returns>
        ///     The <see cref="IStructureReference" /> .
        /// </returns>
        IStructureReference CreateMutableInstance();

        /// <summary>
        ///     Gets a value indicating whether the the identifiable @object is a match for this cross reference
        /// </summary>
        /// <param name="identifiableObject">
        ///     Identifiable Object
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool IsMatch(IIdentifiableObject identifiableObject);
    }
}