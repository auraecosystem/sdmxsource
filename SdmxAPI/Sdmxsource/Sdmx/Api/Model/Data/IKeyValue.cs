// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IKeyValue.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A Dimensions point ties a code and concept together to represent an identifier
//   for an item of data
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Data
{
    #region Using directives

    using System;

    #endregion

    /// <summary>
    ///     A Dimensions point ties a code and concept together to represent an identifier
    ///     for an item of data
    /// </summary>
    public interface IKeyValue : IComparable<IKeyValue>
    {
        #region Public Properties

        /// <summary>
        ///     Gets the code that the value is for
        /// </summary>
        /// <value> </value>
        string Code { get; }

        /// <summary>
        ///     Gets the key (concept/dimension) that this KeyValue is for
        /// </summary>
        /// <value> </value>
        string Concept { get; }

        #endregion
    }
}