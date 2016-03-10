// -----------------------------------------------------------------------
// <copyright file="ISubmitSubscriptionResponseBuilder.cs" company="EUROSTAT">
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
    ///     A class supporting this interface can build error and success responses for submitting subscriptions.
    /// </summary>
    public interface ISubmitSubscriptionResponseBuilder
    {
        /// <summary>
        ///     Returns an error response based on the submitted beans and exception
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <param name="th">
        ///     - the error
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        XTypedElement BuildErrorResponse(
            ISubscriptionObject subscription, 
            SdmxSchemaEnumType schemaVersion, 
            Exception th);

        /// <summary>
        ///     Builds a success response based on the submitted notifications
        /// </summary>
        /// <param name="notifications">
        ///     - the notifications that were successfully submitted
        /// </param>
        /// <param name="schemaVersion">
        ///     - the version of the schema to output the response in
        /// </param>
        /// <returns>
        ///     The <see cref="XTypedElement" />.
        /// </returns>
        XTypedElement BuildSuccessResponse(
            ICollection<ISubscriptionObject> notifications, 
            SdmxSchemaEnumType schemaVersion);
    }
}