// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetRegion.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IMetadataTargetRegion : ISdmxStructure
    {
        /// <summary>
        /// Gets true if the information reported is to be included or excluded 
        /// </summary>
        bool IsInclude { get; }

        /// <summary>
        /// Gets the report
        /// </summary>
        String Report { get; }

        /// <summary>
        /// Gets the metadata target
        /// </summary>
        String MetadataTarget { get; }

        /// <summary>
        /// Gets the key values restrictions for the metadata target region
        /// </summary>
        List<IMetadataTargetKeyValues> Key { get; }

        /// <summary>
        /// Gets the attributes restrictions for the metadata target region
        /// </summary>
        List<IKeyValues> Attributes { get; }
    }
}
