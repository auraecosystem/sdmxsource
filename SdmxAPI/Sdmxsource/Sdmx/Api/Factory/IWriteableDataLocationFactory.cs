// -----------------------------------------------------------------------
// <copyright file="IWriteableDataLocationFactory.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// Used to create WriteableDataLocation
    /// </summary>
    public interface IWriteableDataLocationFactory
    {
        /// <summary>
        /// Returns a writeable data location, where data can be written to for temporary purposes
        /// </summary>
        /// <returns></returns>
        IWriteableDataLocation GetTemporaryWriteableDataLocation(); 
    }
}
