// -----------------------------------------------------------------------
// <copyright file="IDataSetReference.cs" company="">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IDataSetReference :ISdmxObject
    {
        /// <summary>
        /// Gets the dataset id
        /// </summary>
        string DatasetId { get; }

        /// <summary>
        /// Gets the Data Provider Reference
        /// </summary>
        ICrossReference DataProviderReference { get; }
    }
}
