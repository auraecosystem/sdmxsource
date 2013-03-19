// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetRegionMutableObject.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IMetadataTargetRegionMutableObject : IMutableObject
    {
        /**
 * Returns true if the information reported is to be included or excluded 
 * @return
 */

        /// <summary>
        /// Gets true value if the information reported is to be included or excluded 
        /// </summary>
        bool IsInclude { get; }

        /// <summary>
        /// 
        /// </summary>
        string Report { get; }

        /// <summary>
        /// 
        /// </summary>
        string MetadataTarget { get; }

        /// <summary>
        /// Gets the key values restrictions for the metadata target region
        /// </summary>
        IList<IMetadataTargetKeyValuesMutable> Key { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        void AddKey(IMetadataTargetKeyValuesMutable key);

        /**
         * Returns the attributes restrictions for the metadata target region
         * @return
         */

        /// <summary>
        /// Gets the attributes restrictions for the metadata target region
        /// </summary>
        IList<IKeyValuesMutable> Attributes { get; set; }

        void AddAttribute(IKeyValuesMutable attribute);
    }
}
