// -----------------------------------------------------------------------
// <copyright file="IOrganisationScheme.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    /// The organisation scheme interface.
    /// </summary>
    /// <typeparam name="T">The generic type</typeparam>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Objects.Base.IItemSchemeObject{T}" />
    public interface IOrganisationScheme<T> : IItemSchemeObject<T>
        where T : IItemObject
    {
        /// <summary>
        /// Gets a representation of itself in a bean which can be modified, modifications to the mutable bean
        /// are not reflected in the instance of the MaintainableObject.
        /// </summary>
        /// <value>
        /// The mutable instance.
        /// </value>
        new IOrganisationSchemeMutableObject<IOrganisationScheme<T>, IOrganisationMutableObject> MutableInstance { get; }
    }
}