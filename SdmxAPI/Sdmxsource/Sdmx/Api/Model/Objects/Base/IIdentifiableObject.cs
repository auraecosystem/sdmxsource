// -----------------------------------------------------------------------
// <copyright file="IIdentifiableObject.cs" company="EUROSTAT">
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

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     An Identifiable Object describes a Object which contains a unique identifier (urn) and can therefore
    ///     be identified uniquely.
    /// </summary>
    public interface IIdentifiableObject : IAnnotableObject
    {
        /// <summary>
        /// Gets a list of all the underlying text types for this identifiable (does not scroll down to children).
        /// <p />
        /// Gets an empty list if there are no text types for this identifiable
        /// </summary>
        /// <value>
        /// All text types.
        /// </value>
        IList<ITextTypeWrapper> AllTextTypes { get; }

        /// <summary>
        /// Gets a IStructureReference that is a representation of this IIdentifiableObject as a reference.  The
        /// returned IStructureReference can be used to uniquely identify this identifiable @object.
        /// </summary>
        /// <value>
        /// The structure reference.
        /// </value>
        IStructureReference AsReference { get; }

        /// <summary>
        ///     Gets the id for this component, this is a mandatory field and will never be null
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets the URI for this component, returns null if there is no URI.
        ///     <p />
        ///     URI describes where additional information can be found for this component, this is guaranteed to return
        ///     a value if the structure is a <c>IMaintainableObject</c> and isExternalReference is true
        /// </summary>
        /// <value> </value>
        Uri Uri { get; }

        /// <summary>
        ///     Gets the URN for this component.  The URN is unique to this instance and is a computable generated value based on
        ///     other attributes set within the component.
        /// </summary>
        /// <value> </value>
        Uri Urn { get; }

        /// <summary>
        ///     Gets a period separated id of this identifiable, starting from the non-maintainable top level ancestor to this
        ///     identifiable.
        ///     <p />
        ///     For example, if this is Category A living as a child of Category AA, then this method will return AA.A (not the
        ///     category scheme id is not present in this identifier)
        ///     <p />
        ///     Gets null if this is a maintainable Object
        /// </summary>
        /// <param name="includeDifferentTypes">
        ///     Include different types.
        /// </param>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string GetFullIdPath(bool includeDifferentTypes);
    }
}