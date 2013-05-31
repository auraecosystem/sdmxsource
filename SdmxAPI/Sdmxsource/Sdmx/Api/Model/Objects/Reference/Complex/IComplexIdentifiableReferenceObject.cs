// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComplexIdentifiableReferenceObject.cs" company="EUROSTAT">
// TODO: Update copyright text.
// </copyright>
// <summary>
//   Used to idenftify identifiable structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    /// <summary>
    /// Used to idenftify identifiable structures
    /// </summary>
    public interface IComplexIdentifiableReferenceObject : IComplexNameableReference
    {
        /// <summary>
        /// Gets the Id of the item to be returned
        /// </summary>
        IComplexTextReference Id { get; }

        /// <summary>
        /// Gets a child reference, null if there is not child reference 
        /// </summary>
        IComplexIdentifiableReferenceObject ChildReference { get; }

    }
}
