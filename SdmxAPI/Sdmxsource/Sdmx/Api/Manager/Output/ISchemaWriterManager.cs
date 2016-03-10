// -----------------------------------------------------------------------
// <copyright file="ISchemaWriterManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Output
{
    #region Using directives

    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;

    #endregion

    /// <summary>
    /// The schema writer manager interface
    /// </summary>
    public interface ISchemaWriterManager
    {
        /// <summary>
        ///     Generates a cross-sectional schema in the format specified by the data type for the key family
        ///     which is written to the specified OutputStream.
        /// </summary>
        /// <param name="outPutStream">
        ///     The OutputStream to write the schema to  this is closed on completion
        /// </param>
        /// <param name="dsd">
        ///     The DSD to generate the schema for
        /// </param>
        /// <param name="outputFormat">
        ///     The schema type to generate
        /// </param>
        /// <param name="targetNamespace">
        ///     The target namespace to use
        /// </param>
        /// <param name="crossSectionalDimensionId">
        ///     The id of the dimension that will be used at the observation level
        /// </param>
        /// <param name="constraintsMap">
        ///     The map key is the dimension id, values is the valid codes for the dimension
        /// </param>
        void GenerateCrossSectionalSchema(
            Stream outPutStream, 
            IDataStructureSuperObject dsd, 
            ISchemaFormat outputFormat, 
            string targetNamespace, 
            string crossSectionalDimensionId, 
            IDictionary<string, ISet<string>> constraintsMap);

        /// <summary>
        ///     Generates a time-series schema in the format specified by the data type for the key family
        ///     which is written to the specified OutputStream.
        /// </summary>
        /// <param name="outPutStream">
        ///     The output stream
        /// </param>
        /// <param name="dsd">
        ///     The DSD to generate the schema for
        /// </param>
        /// <param name="outputFormat">
        ///     The schema type to generate
        /// </param>
        /// <param name="targetNamespace">
        ///     The target namespace to use
        /// </param>
        /// <param name="constraintsMap">
        ///     The map key is the dimension id, values is the valid codes for the dimension
        /// </param>
        void GenerateSchema(
            Stream outPutStream, 
            IDataStructureSuperObject dsd, 
            ISchemaFormat outputFormat, 
            string targetNamespace, 
            IDictionary<string, ISet<string>> constraintsMap);
    }
}