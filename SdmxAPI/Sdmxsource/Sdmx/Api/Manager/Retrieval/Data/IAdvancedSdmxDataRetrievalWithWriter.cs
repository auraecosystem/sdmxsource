// -----------------------------------------------------------------------
// <copyright file="IAdvancedSdmxDataRetrievalWithWriter.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Data
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

    #endregion

    /// <summary>
    ///     The AdvancedSdmxDataRetrievalWithWriter is capable of executing ComplexDataQuery and writing the
    ///     response to DataWriterEngine.
    ///     This AdvancedSdmxDataRetrievalWithWriter does not need to concern itself with the response format -
    ///     as this is handled by the DataWriterEngine
    /// </summary>
    public interface IAdvancedSdmxDataRetrievalWithWriter
    {
        /// <summary>
        /// get data
        /// </summary>
        /// <param name="dataQuery">The data query</param>
        /// <param name="dataWriter">The data writer</param>
        void GetData(IComplexDataQuery dataQuery, IDataWriterEngine dataWriter);
    }
}