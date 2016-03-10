// -----------------------------------------------------------------------
// <copyright file="IIdentifiableRefObject.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Used to reference an SDMX identifiable artifact
    /// </summary>
    public interface IIdentifiableRefObject
    {
        /// <summary>
        ///     Gets a reference to the child identifiable artifact that is being referenced.
        ///     returns null if there is no child identifiable being referenced (i.e. this is the end of the reference chain)
        /// </summary>
        /// <value> </value>
        IIdentifiableRefObject ChildReference { get; }

        /// <summary>
        ///     Gets the id of the identifiable that is being referenced (at this level of the referencing hierarchy)
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets a reference to the parent identifiable artifact (not maintainable) that this identifiable
        ///     artifact is a child of, returns null if the identifiable artifact has no parent identifiable artifact
        /// </summary>
        /// <value> </value>
        IIdentifiableRefObject ParentIdentifiableReference { get; }

        /// <summary>
        ///     Gets a reference to the parent maintainable that this identifiable is a child of, this will never be null
        /// </summary>
        /// <value> </value>
        IStructureReference ParentMaintainableReferece { get; }

        /// <summary>
        ///     Gets the identifiable structure that is being referenced (at this level of the referencing hierarchy)
        /// </summary>
        /// <value> </value>
        SdmxStructureType StructureEnumType { get; }

        /// <summary>
        ///     Gets the matched identifiable @object, from the given identifiable - returns null if no match is found
        /// </summary>
        /// <param name="reference">The referemce. </param>
        /// <returns>
        ///     The <see cref="IIdentifiableObject" /> .
        /// </returns>
        IIdentifiableObject GetMatch(IIdentifiableObject reference);
    }
}