// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IIdentifiableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Identifiable Object is one which can be identified uniquely with a URN.
//   <p />
//   An identifiable also has other attributes such as name and description
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base
{
    using System;

    /// <summary>
    ///     An Identifiable Object is one which can be identified uniquely with a URN.
    ///     <p />
    ///     An identifiable also has other attributes such as name and description
    /// </summary>
    public interface IIdentifiableObjectBase : IAnnotableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the Id of the Identifiable Object
        /// </summary>
        /// <value> </value>
        string Id { get; }

        /// <summary>
        ///     Gets the URN of the Identifiable Object
        /// </summary>
        /// <value> </value>
        Uri Urn { get; }

        #endregion
    }
}