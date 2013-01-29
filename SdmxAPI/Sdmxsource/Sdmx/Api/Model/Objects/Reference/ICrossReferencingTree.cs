// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICrossReferencingTree.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Defines a tree structure of Identifiable along with a set of all the structures that cross reference the Identifiable
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Defines a tree structure of Identifiable along with a set of all the structures that cross reference the Identifiable
    /// </summary>
    public interface ICrossReferencingTree
    {
        #region Public Properties

        /// <summary>
        ///     Gets the maintainable for which the structures are referencing
        /// </summary>
        /// <value> </value>
        IMaintainableObject Maintainable
        { 
            get;
        }

        /// <summary>
        ///     Gets a set of maintainables that reference the given identifiable
        /// </summary>
        /// <value> </value>
        IList<ICrossReferencingTree> ReferencingStructures { get; }

        #endregion
    }
}