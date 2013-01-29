// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAnnotableMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Annotable Object is one which can hold annotations against it.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An Annotable Object is one which can hold annotations against it.
    /// </summary>
    public interface IAnnotableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets a list of annotations that exist for this Annotable Object
        /// </summary>
        ISet<IAnnotationMutableObjectBase> Annotations { get; }

        #endregion
    }
}