// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataAndMetadataSetReference.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataAndMetadataSetReference interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;

    #endregion

    /// <summary>
    ///     The DataAndMetadataSetReference interface.
    /// </summary>
    public interface IDataAndMetadataSetReference
    {
        #region Public Properties

        /// <summary>
        ///     Gets the dataset referenced by data flow/provider/provision
        /// </summary>
        /// <value> </value>
        ICrossReference DataSetReference { get; }

        /// <summary>
        ///     Gets a value indicating whether the is a dataset reference, false if it is a metadata set reference
        /// </summary>
        /// <value> </value>
        bool IsDataSetReference { get; }

        /// <summary>
        ///     Gets the id of the data or metadata set
        /// </summary>
        /// <value> </value>
        string SetId { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Gets a mutable version
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataAndMetadataSetMutableReference" /> .
        /// </returns>
        IDataAndMetadataSetMutableReference CreateMutableInstance();

        #endregion
    }
}