// -----------------------------------------------------------------------
// <copyright file="IStructureFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Format
{
    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     IStructureFormat is an Interface which wrappers a strongly typed and non-extensible <see cref="DataType" />
    ///     enumeration.  The purpose of the wrapper is to
    ///     allow for additional implementations to be provided which may describe non-SDMX formats which are not supported by
    ///     the <see cref="DataType" /> enumeration.
    /// </summary>
    public interface IStructureFormat
    {
        /// <summary>
        ///     Gets a string representation of the format, that can be used for auditing and debugging purposes.
        ///     <p />
        ///     This is expected to return a not null response.
        /// </summary>
        string FormatAsString { get; }

        /// <summary>
        ///     Gets the SDMX Structure Output Type that this interface is describing.
        ///     If this is not describing an SDMX message then this will return null and the implementation class will be expected
        ///     to expose additional methods
        ///     to describe the output format
        /// </summary>
        StructureOutputFormat SdmxOutputFormat { get; }
    }
}