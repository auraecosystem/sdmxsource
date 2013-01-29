// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataflowObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A dataflow is a component that represents the collection of reporting data over time.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Datastructure
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     A dataflow is a component that represents the collection of reporting data over time.
    /// </summary>
    public interface IDataflowObjectBase : IMaintainableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IDataflowObject BuiltFrom { get; }

        /// <summary>
        ///     Gets a Data Structure for this dataflow.
        /// </summary>
        /// <value> </value>
        IDataStructureObjectBase DataStructure { get; }

        #endregion
    }
}