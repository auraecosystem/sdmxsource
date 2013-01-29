// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IItemObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   An Item is an abstract supertype of elements such as <c>ICode</c> and must exist within an ItemScheme such as
//   a <c>CodeListObject</c>
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    /// <summary>
    ///     An Item is an abstract supertype of elements such as <c>ICode</c> and must exist within an ItemScheme such as
    ///     a <c>CodeListObject</c>
    /// </summary>
    public interface IItemObject : INameableObject
    {
    }
}