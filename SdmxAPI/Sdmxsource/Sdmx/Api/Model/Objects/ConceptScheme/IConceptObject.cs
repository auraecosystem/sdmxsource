// -----------------------------------------------------------------------
// <copyright file="IConceptObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Concept
    /// </summary>
    public interface IConceptObject : IItemObject, IConceptBaseObject
    {
        /// <summary>
        ///     Gets the core representation for this concept
        /// </summary>
        /// <value> null if no core representation is defined </value>
        IRepresentation CoreRepresentation { get; }

        /// <summary>
        ///     Gets the ISO concept reference for this concept
        /// </summary>
        /// <value> null if no ISO concept reference is defined </value>
        ICrossReference IsoConceptReference { get; }

        /// <summary>
        ///     Gets the parent concept agency
        /// </summary>
        /// <value> null if no concept agency is defined </value>
        string ParentAgency { get; }

        /// <summary>
        ///     Gets the parent concept Id
        /// </summary>
        /// <value> null if no concept agency is defined </value>
        string ParentConcept { get; }
    }
}