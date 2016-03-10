// -----------------------------------------------------------------------
// <copyright file="IQueryRegistrationResponseBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.Registry.Response
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    using Xml.Schema.Linq;

    /// <summary>
    ///     A class supporting this interface can build error and success responses for QueryRegistrationResponses.
    /// </summary>
    public interface IQueryRegistrationResponseBuilder
    {
        /// <summary>
        ///     Returns a QueryRegistrationResponse with a failure status along with an
        ///     error message generated from the <paramref name="exception" />
        /// </summary>
        /// <param name="exception">
        ///     The exception
        /// </param>
        /// <param name="schemaVersion">
        ///     The schema Version.
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        XTypedElement BuildErrorResponse(Exception exception, SdmxSchemaEnumType schemaVersion);

        /// <summary>
        ///     Builds a QueryRegistrationResponse based on the registrations supplied.
        /// </summary>
        /// <param name="registrations">
        ///     - the registration to be output in the response XML
        /// </param>
        /// <param name="schemaVersion">
        ///     - the schema version to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        XTypedElement BuildSuccessResponse(
            ICollection<IRegistrationObject> registrations, 
            SdmxSchemaEnumType schemaVersion);
    }
}