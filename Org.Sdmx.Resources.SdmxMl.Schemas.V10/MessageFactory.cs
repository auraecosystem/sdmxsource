// -----------------------------------------------------------------------
// <copyright file="MessageFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V10
{
    using System.Xml;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.compact;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.message;

    using Xml.Schema.Linq;

    /// <summary>
    ///     Load SDMX Messages into memory objects
    /// </summary>
    public static class MessageFactory
    {
        /// <summary>
        ///     Load SDMX-ML v2.1 from <paramref name="reader" /> and return it in <typeparamref name="TW" />
        /// </summary>
        /// <typeparam name="TW">
        ///     The element CLR type
        /// </typeparam>
        /// <typeparam name="T">
        ///     The element XSD type CLR type
        /// </typeparam>
        /// <param name="reader">
        ///     The input <see cref="XmlReader" />
        /// </param>
        /// <returns>
        ///     The SDMX-ML v2.1 from <paramref name="reader" /> as <typeparamref name="TW" />
        /// </returns>
        public static TW Load<TW, T>(XmlReader reader) where T : MessageType where TW : XTypedElement
        {
            return XTypedServices.Load<TW, T>(reader, LinqToXsdTypeManager.Instance);
        }
    }
}