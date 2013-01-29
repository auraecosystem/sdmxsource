// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAnnotableMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The AnnotableMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The AnnotableMutableObject interface.
    /// </summary>
    public interface IAnnotableMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the annotations.
        /// </summary>
        IList<IAnnotationMutableObject> Annotations { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The add annotation.
        /// </summary>
        /// <param name="annotation">
        /// The annotation.
        /// </param>
        void AddAnnotation(IAnnotationMutableObject annotation);

        #endregion
    }
}