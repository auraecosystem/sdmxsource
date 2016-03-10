// -----------------------------------------------------------------------
// <copyright file="IRepresentationMapRefMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    ///     The RepresentationMapRefMutableObject interface.
    /// </summary>
    public interface IRepresentationMapRefMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets the codelist map.
        /// </summary>
        IStructureReference CodelistMap { get; set; }

        /// <summary>
        ///     Gets or sets the to text format.
        /// </summary>
        ITextFormatMutableObject ToTextFormat { get; set; }

        /// <summary>
        ///     Gets or sets the to value type.
        /// </summary>
        ToValue ToValueType { get; set; }

        /// <summary>
        ///     Gets the value mappings.
        /// </summary>
        IDictionaryOfSets<string, string> ValueMappings { get; }

        /// <summary>
        ///     Maps the component id to the component with the given value
        /// </summary>
        /// <param name="componentId">The component unique identifier.</param>
        /// <param name="componentValue">The component value.</param>
        void AddMapping(string componentId, string componentValue);
    }
}