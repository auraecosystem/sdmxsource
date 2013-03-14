// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetKeyValues.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IMetadataTargetKeyValues : IKeyValues
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IList<ICrossReference> ObjectReferences { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IList<IDataSetReference> DatasetReferences { get; }
    }
}
