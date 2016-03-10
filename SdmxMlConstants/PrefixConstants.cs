// -----------------------------------------------------------------------
// <copyright file="PrefixConstants.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxXmlConstants
{
    /// <summary>
    ///     The prefix constants.
    /// </summary>
    public static class PrefixConstants
    {
        /// <summary>
        ///     The common prefix.
        /// </summary>
        public const string Common = "common";

        /// <summary>
        ///     The dataset data structure specific prefix. Note this depends on the <c>DSD</c> and applies to all SDMX versions.
        /// </summary>
        public const string DataSetStructureSpecific = "ns";

        /// <summary>
        ///     The footer prefix (2.1 only)
        /// </summary>
        public const string Footer = "footer";

        /// <summary>
        ///     The generic prefix.
        /// </summary>
        public const string Generic = "generic";

        /// <summary>
        ///     The message prefix.
        /// </summary>
        public const string Message = "message";

        /// <summary>
        ///     The query prefix.
        /// </summary>
        public const string Query = "query";

        /// <summary>
        ///     The registry prefix.
        /// </summary>
        public const string Registry = "registry";

        /// <summary>
        ///     The structure prefix.
        /// </summary>
        public const string Structure = "structure";

        /// <summary>
        ///     The structure specific prefix. Note this about
        ///     <c>http://www.sdmx.org/resources/sdmxml/schemas/v2_1/data/structurespecific</c>
        /// </summary>
        public const string StructureSpecific21 = "ss";
    }
}