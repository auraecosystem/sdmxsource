// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataReaderPositionManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   TODO
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Manager
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion


    /// <summary>
    /// TODO
    /// </summary>
    public interface IDataWriterManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns a {@link DataWriterEngine} that can write the given {@link DATA_TYPE}.
        /// </summary>
        /// <param name="dataFormat">
        /// DataFormat defines the data format to write the output in
        /// </param>
        /// <param name="outPutStream">
        /// The {@link OutputStream} to write the data to
        /// </param>
        /// <returns>
        /// The data writer engine
        /// </returns>
        /// throws SdmxNotImplementedException if no {@link DataWriterEngine} could be found to write the requested data
        IDataWriterEngine GetDataWriterEngine(IDataFormat dataFormat, 
                                              Stream outPutStream);

        #endregion
    }
}
