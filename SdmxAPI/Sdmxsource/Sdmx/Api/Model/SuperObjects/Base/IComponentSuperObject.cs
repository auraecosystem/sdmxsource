// -----------------------------------------------------------------------
// <copyright file="IComponentSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;

    #endregion

    /// <summary>
    ///     A component is something that can be conceptualized and where the values of the component
    ///     can also be taken from a Codelist, an example is a Dimensions
    /// </summary>
    public interface IComponentSuperObject : IIdentifiableSuperObject
    {
        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IComponent BuiltFrom { get; }

        /// <summary>
        ///     Gets the concept, this is mandatory and will always return a value
        /// </summary>
        /// <value> </value>
        IConceptSuperObject Concept { get; }

        /// <summary>
        ///     Gets the text format, this may be null if there is none
        /// </summary>
        /// <value> </value>
        ITextFormat TextFormat { get; }

        /// <summary>
        ///     Gets the codelist, this may be null if there is none
        /// </summary>
        /// <param name="useConceptIfRequired">
        ///     if the representation is uncoded, but the concept has default representation, then the codelist for the concept
        ///     will be returned if this parameter is set to true
        /// </param>
        /// <returns>
        ///     The <see cref="ICodelistSuperObject" /> .
        /// </returns>
        ICodelistSuperObject GetCodelist(bool useConceptIfRequired);
    }
}