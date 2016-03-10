// -----------------------------------------------------------------------
// <copyright file="IRegistryInterfaceReader.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxStructureMutableParser.Engine
{
    using System.Xml;

    using Estat.Sri.SdmxStructureMutableParser.Model;

    using Org.Sdmxsource.Sdmx.Util.Exception;

    /// <summary>
    ///     The RegistryInterfaceReader interface.
    /// </summary>
    public interface IRegistryInterfaceReader
    {
        /// <summary>
        ///     Parses the reader opened against the stream containing the contents of a SDMX-ML Registry message or
        ///     RegistryInterface structure contents and populates the given <see cref="IRegistryInfo" /> object.
        /// </summary>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="reader" /> is null
        /// </exception>
        /// <exception cref="ParseException">
        ///     SDMX structure message parsing error
        /// </exception>
        /// <param name="registry">
        ///     The <see cref="IRegistryInfo" /> object to populate
        /// </param>
        /// <param name="reader">
        ///     The xml reader opened against the stream containing the structure contents
        /// </param>
        void Read(IRegistryInfo registry, XmlReader reader);
    }
}