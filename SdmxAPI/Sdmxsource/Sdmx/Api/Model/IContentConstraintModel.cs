// -----------------------------------------------------------------------
// <copyright file="IContentConstraintModel.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IContentConstraintModel
    {
        /// <summary>
        /// Returns true if the observation is valid with respect to the constraint
        /// </summary>
        /// <param name="obs"></param>
        /// <returns></returns>
        bool IsValidObservation(IObservation obs);

        /// <summary>
        /// Returns true if the key is valid with respect to the constraint
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        bool IsValidKey(IKeyable key);

        /// <summary>
        /// Returns true if the key value pair are valid with respect to the constraint
        /// </summary>
        /// <param name="kv"></param>
        /// <returns></returns>
        bool IsValidKeyValue(IKeyValue kv);
    }
}
