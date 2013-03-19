// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetKeyValuesMutable.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IMetadataTargetKeyValuesMutable : IKeyValuesMutable
    {
        /// <summary>
        /// 
        /// </summary>
        IList<IStructureReference> ObjectReferences { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sRef"></param>
        void AddObjectReference(IStructureReference sRef);

        /// <summary>
        /// 
        /// </summary>
        IList<IDataSetReferenceMutableObject> DatasetReferences { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reference"></param>
        void AddDatasetReference(IDataSetReferenceMutableObject reference);
    }
}
