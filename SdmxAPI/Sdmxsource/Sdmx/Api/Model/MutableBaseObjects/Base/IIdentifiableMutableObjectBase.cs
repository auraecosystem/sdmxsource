// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Identifiable Object is one which can be identified uniquely with a URN.
//   <p />
//   An identifiable also has other attributes such as name and description
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    using System;

    /// <summary>
    ///     An Identifiable Object is one which can be identified uniquely with a URN.
    ///     <p />
    ///     An identifiable also has other attributes such as name and description
    /// </summary>
    public interface IIdentifiableMutableObjectBase : IAnnotableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the Id of the Identifiable Object
        /// </summary>
        /// <returns> </returns>
        string Id { get; set; }

        /// <summary>
        ///     Gets or sets the URN of the Identifiable Object
        /// </summary>
        /// <returns> </returns>
         Uri Urn { get; set; }

        #endregion
    }
}