// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataflowMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataflowMutableObjectBase interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base;

    #endregion

    /// <summary>
    ///     The DataflowMutableObjectBase interface.
    /// </summary>
    public interface IDataflowMutableObjectBase : IMaintainableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the data structure.
        /// </summary>
        IDataStructureMutableObjectBase DataStructure { get; set; }

        #endregion
    }
}