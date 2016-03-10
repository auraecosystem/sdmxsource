// -----------------------------------------------------------------------
// <copyright file="QueryMessage.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V20.Message
{
    using System.Xml;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.compact;

    using Xml.Schema.Linq;

    /// <summary>
    ///     The query message.
    /// </summary>
    public partial class QueryMessage
    {
        /// <summary>
        ///     Load error message to a LINQ2XSD <see cref="QueryMessage" /> object
        /// </summary>
        /// <param name="xmlFile">
        ///     The input file
        /// </param>
        /// <returns>
        ///     a LINQ2XSD <see cref="Structure" /> object
        /// </returns>
        public static QueryMessage Load(XmlReader xmlFile)
        {
            return XTypedServices.Load<QueryMessage, QueryMessageType>(xmlFile, LinqToXsdTypeManager.Instance);
        }
    }
}