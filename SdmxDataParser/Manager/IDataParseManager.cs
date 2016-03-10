// -----------------------------------------------------------------------
// <copyright file="IDataParseManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Manager
{
    #region Using directives

    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    ///     The data Manager is responsible for transforming data to adhere to one SMDX schema type to another.
    /// </summary>
    public interface IDataParseManager
    {
        /// <summary>
        ///     Performs a transform from one data format to another data format.
        /// </summary>
        /// <param name="sourceData">
        ///     The location of the input stream which reads the data to transform
        /// </param>
        /// <param name="outPutStream">
        ///     OutputStream to write the transform results to
        /// </param>
        /// <param name="dataFormat">
        ///     The format to transform to
        /// </param>
        /// <param name="retrievalManager">
        ///     RetrievalManager used to get any data structures needed to interpret the data
        /// </param>
        void PerformTransform(
            IReadableDataLocation sourceData, 
            Stream outPutStream, 
            IDataFormat dataFormat, 
            ISdmxObjectRetrievalManager retrievalManager);

        /// <summary>
        ///     Performs a transform from one data format to another data format.
        /// </summary>
        /// <param name="sourceData">
        ///     The location of the input stream which reads the data to transform
        /// </param>
        /// <param name="outPutStream">
        ///     OutputStream to write the transform results to
        /// </param>
        /// <param name="dataFormat">
        ///     The format to transform to
        /// </param>
        /// <param name="dsd">
        ///     The Structure object that specifies the data format
        /// </param>
        /// <param name="dataflowObject">
        ///     DataflowObject (optional) provides extra information about the data
        /// </param>
        void PerformTransform(
            IReadableDataLocation sourceData, 
            Stream outPutStream, 
            IDataFormat dataFormat, 
            IDataStructureObject dsd, 
            IDataflowObject dataflowObject);

        /// <summary>
        ///     Performs a transform from one data format to another data format.
        /// </summary>
        /// <param name="sourceData">
        ///     The location of the input stream which reads the data to transform
        /// </param>
        /// <param name="dsdLocation">
        ///     The location of the structure used to transform the data
        /// </param>
        /// <param name="outPutStream">
        ///     OutputStream to write the transform results to
        /// </param>
        /// <param name="dataFormat">
        ///     The format to transform to
        /// </param>
        void PerformTransform(
            IReadableDataLocation sourceData, 
            IReadableDataLocation dsdLocation, 
            Stream outPutStream, 
            IDataFormat dataFormat);

        /// <summary>
        ///     Performs a transform from one data format to another data format.
        /// </summary>
        /// <param name="sourceData">
        ///     SourceData giving access to the input stream which reads the data to transform
        /// </param>
        /// <param name="dataFormat">
        ///     The format to transform to
        /// </param>
        /// <param name="objectRetrievalManager">
        ///     The object retrieval manager
        /// </param>
        /// <returns>
        ///     The readable data location
        /// </returns>
        IReadableDataLocation PerformTransform(
            IReadableDataLocation sourceData, 
            IDataFormat dataFormat, 
            ISdmxObjectRetrievalManager objectRetrievalManager);

        /// <summary>
        ///     Performs a transform from one data format to another data format.
        /// </summary>
        /// <param name="sourceData">
        ///     The source data
        /// </param>
        /// <param name="dataFormat">
        ///     The data format
        /// </param>
        /// <param name="dsd">
        ///     The data structure object
        /// </param>
        /// <param name="dataflowObject">
        ///     The data flow object
        /// </param>
        /// <returns>
        ///     The readable data location
        /// </returns>
        IReadableDataLocation PerformTransform(
            IReadableDataLocation sourceData, 
            IDataFormat dataFormat, 
            IDataStructureObject dsd, 
            IDataflowObject dataflowObject);

        /// <summary>
        ///     Performs the transform and split.
        /// </summary>
        /// <param name="sourceData">
        ///     The source data
        /// </param>
        /// <param name="dsdLocation">
        ///     The readable data location
        /// </param>
        /// <param name="dataFormat">
        ///     The data format
        /// </param>
        /// <returns>
        ///     The list of readable data location
        /// </returns>
        IList<IReadableDataLocation> PerformTransformAndSplit(
            IReadableDataLocation sourceData, 
            IReadableDataLocation dsdLocation, 
            IDataFormat dataFormat);

        /// <summary>
        ///     Performs the transform and split.
        /// </summary>
        /// <param name="sourceData">
        ///     The source data
        /// </param>
        /// <param name="dataFormat">
        ///     The data format
        /// </param>
        /// <param name="objectRetrievalManager">
        ///     The object retrieval manager
        /// </param>
        /// <returns>
        ///     The list of readable data location
        /// </returns>
        IList<IReadableDataLocation> PerformTransformAndSplit(
            IReadableDataLocation sourceData, 
            IDataFormat dataFormat, 
            ISdmxObjectRetrievalManager objectRetrievalManager);
    }
}