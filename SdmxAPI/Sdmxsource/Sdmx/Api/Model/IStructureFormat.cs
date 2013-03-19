// -----------------------------------------------------------------------
// <copyright file="IStructureFormat.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// IStructureFormat is an Interface which wrappers a strongly typed and non-extensible <see cref="DataType"/> enumeration.  The purpose of the wrapper is to
    /// allow for additional implementations to be provided which may describe non-sdmx formats which are not supported by the <see cref="DataType"/> enum.
    /// </summary>
    public interface IStructureFormat
    {
        /// <summary>
        /// Gets the SDMX Structure Output Type that this interface is describing.
        /// If this is not describing an SDMX message then this will return null and the implementation class will be expected to expose additional methods
        /// to describe the output format
        /// </summary>
        StructureOutputFormat SdmxOutputFormat { get; }
    }
}
