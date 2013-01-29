// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICodeObjectBase.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A code is a id/value pair object, the id is typically what data references where the values is typically
//   the semantic meaning of the code
//   human readable form.
//   <p />
//   The BaseObjects representation of a code forms simple hierarchies where they exist, so a code within a codelist can have
//   a single parent, and many children.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Codelist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base;

    #endregion

    /// <summary>
    ///     A code is a id/value pair object, the id is typically what data references where the values is typically
    ///     the semantic meaning of the code
    ///     human readable form.
    ///     <p />
    ///     The BaseObjects representation of a code forms simple hierarchies where they exist, so a code within a codelist can have
    ///     a single parent, and many children.
    /// </summary>
    public interface ICodeObjectBase : IItemObjectBase<ICodelistObjectBase>, IHierarchical<ICodeObjectBase>
    {
    }
}