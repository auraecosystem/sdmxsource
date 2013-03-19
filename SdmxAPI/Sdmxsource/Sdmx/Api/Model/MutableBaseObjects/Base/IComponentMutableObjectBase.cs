// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponentMutableObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A component is something that can be conceptualised and where the values of the component
//   can also be taken from a Codelist, an example is a Dimensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableBaseObjects.ConceptScheme;

    #endregion

    /// <summary>
    ///     A component is something that can be conceptualised and where the values of the component
    ///     can also be taken from a Codelist, an example is a Dimensions
    /// </summary>
    public interface IComponentMutableObjectBase : IIdentifiableMutableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the codelist object.
        /// </summary>
        ICodelistMutableObjectBase CodelistObject { get; set; }

        /// <summary>
        ///     Gets or sets the concept object base.
        /// </summary>
        IConceptMutableObjectBase ConceptObjectBase { get; set; }

        #endregion
    }
}