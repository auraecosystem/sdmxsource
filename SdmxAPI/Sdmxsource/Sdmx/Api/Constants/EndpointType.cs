// -----------------------------------------------------------------------
// <copyright file="EndpointType.cs" company="EUROSTAT">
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
    ///     Defines the different types of SDMX services that can be accessed over a network (i.e Registry)
    /// </summary>
    public enum EndpointType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Endpoint is a SDMX Registry, which can consume a RegistryInterfaceDocument query
        /// </summary>
        Registry, 

        /// <summary>
        ///     ENDPOINT IS A QUERYABLE SOURCE THAT CAN TAKE A SDMX QUERY AND REPLY WITH A RESPONSE
        /// </summary>
        QueryableSource, 

        /// <summary>
        ///     ENDPOINT TYPE IS A FILE THAT IS LOCAL TO THE SYSTEM
        /// </summary>
        File, 

        /// <summary>
        ///     2.1 REST Syntax
        /// </summary>
        Rest
    }
}