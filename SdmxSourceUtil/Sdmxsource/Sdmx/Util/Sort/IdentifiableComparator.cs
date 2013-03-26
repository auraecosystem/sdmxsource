// -----------------------------------------------------------------------
// <copyright file="IdentifiableComparator.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Sort
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class IdentifiableComparator : IComparer<IIdentifiableObject>
    {
        public int Compare(IIdentifiableObject x, IIdentifiableObject y)
        {
            string id1 = x.Id;
            string id2 = y.Id;

            return String.Compare(id1, id2, System.StringComparison.Ordinal);
        }
    }
}
