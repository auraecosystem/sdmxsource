// -----------------------------------------------------------------------
// <copyright file="ArtifactType.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     Contains a high level set of SDMX Artifact types
    /// </summary>
    public enum ArtifactType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Relates to SDMX Data Messages
        /// </summary>
        Data, 

        /// <summary>
        ///     Relates to SDMX Data Metadata Set Messages
        /// </summary>
        Metadata, 

        /// <summary>
        ///     Relates to SDMX Provision Messages (only relevant in SDMX v2.0)
        /// </summary>
        Provision, 

        /// <summary>
        ///     Relates to SDMX Registration Messages (Could be Submission or Query Response)
        /// </summary>
        Registration, 

        /// <summary>
        ///     Relates to SDMX Structure Messages including Registry Interface submissions and query structure responses
        /// </summary>
        Structure, 

        /// <summary>
        ///     Relates to SDMX Notification Messages
        /// </summary>
        Notification, 

        /// <summary>
        ///     Relates to SDMX Subscription Messages - either submission or query response
        /// </summary>
        Subscription
    }
}