// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataReaderPositionManager.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
//   Moves the data reader position backwards or forwards
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Manager
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion


    /// <summary>
    /// Moves the data reader position backwards or forwards
    /// </summary>
    public interface IDataReaderPositionManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Moves the data reader engine to the position at the given index
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="datasetIndex">
        /// The dataset to read the key for
        /// </param>
        /// <param name="keyPosition">
        /// The key index in the dataset
        /// </param>
        /// <returns>
        /// The position
        /// </returns>
        IKeyable MoveToPosition(IDataReaderEngine dataReaderEngine, 
                                int datasetIndex, 
                                int keyPosition);
    
        /// <summary>
        /// Moves the data reader engine to the observation at the given index, from the key otained by the given index
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="datasetIndex">
        /// The dataset to read the key for
        /// </param>
        /// <param name="keyPosition">
        /// The key index that the observation belongs to
        /// </param>
        /// <param name="obsNum">
        /// The observation index in the key
        /// </param>
        /// <returns>
        /// The observation
        /// </returns>
        IObservation MoveToObs(IDataReaderEngine dataReaderEngine, 
                               int datasetIndex, 
                               int keyPosition, 
                               int obsNum);

        #endregion
    }
}
