// -----------------------------------------------------------------------
// <copyright file="ICrossReferenceTreeMutable.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface ICrossReferenceTreeMutable
    {
        /// <summary>
        /// 
        /// </summary>
        IMaintainableMutableObject MaintianableObject { get; set; }

        /// <summary>
        /// 
        /// </summary>
        IList<ICrossReferenceTreeMutable> ReferencingObjects { get; set; }
    }
}
