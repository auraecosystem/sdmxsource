// -----------------------------------------------------------------------
// <copyright file="IDataSetReferenceMutableObject.cs" company="">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IDataSetReferenceMutableObject : IMutableObject
    {
        /// <summary>
        /// 
        /// </summary>
        string DatasetId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        IStructureReference DataProviderReference { get; set; }
    }
}
