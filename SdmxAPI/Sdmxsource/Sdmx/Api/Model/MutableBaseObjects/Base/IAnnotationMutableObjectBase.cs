// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IAnnotationMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///   An Annotation is a piece of information that can be held against an Annotable Object.
    ///   <p />
    ///   It can be thought of as a placeholder for any extraneous information that needs to be stored, where there is no
    ///   other appropriate place to store this.
    /// </summary>
    public interface IAnnotationMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///   Gets the texts.
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Texts { get; }

        /// <summary>
        ///   Gets the title of the annotation
        /// </summary>
        /// <value> </value>
        string Title { get; }

        /// <summary>
        ///   Gets the type of the annotation
        /// </summary>
        /// <value> </value>
        string Type { get; }

        /// <summary>
        ///   Gets the Url of the annotation
        /// </summary>
        /// <value> </value>
        Uri Url { get; }

        #endregion
    }
}