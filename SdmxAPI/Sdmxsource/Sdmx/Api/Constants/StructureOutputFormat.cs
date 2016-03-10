// -----------------------------------------------------------------------
// <copyright file="StructureOutputFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The structure output format enumeration type.
    /// </summary>
    public enum StructureOutputFormatEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The sdmx v 1 structure document.
        /// </summary>
        SdmxV1StructureDocument, 

        /// <summary>
        ///     The sdmx v 2 structure document.
        /// </summary>
        SdmxV2StructureDocument, 

        /// <summary>
        ///     The sdmx v 2 registry submit document.
        /// </summary>
        SdmxV2RegistrySubmitDocument, 

        /// <summary>
        ///     The sdmx v 2 registry query response document.
        /// </summary>
        SdmxV2RegistryQueryResponseDocument, 

        /// <summary>
        ///     The sdmx v 21 structure document.
        /// </summary>
        SdmxV21StructureDocument, 

        /// <summary>
        ///     The sdmx v 21 registry submit document.
        /// </summary>
        SdmxV21RegistrySubmitDocument, 

        /// <summary>
        ///     The sdmx v 21 query response document.
        /// </summary>
        SdmxV21QueryResponseDocument, 

        /// <summary>
        ///     The edi.
        /// </summary>
        Edi, 

        /// <summary>
        ///     The CSV.
        /// </summary>
        Csv, 

        /// <summary>
        ///     The XLSX
        /// </summary>
        Xlsx
    }

    /// <summary>
    ///     The structure output format.
    /// </summary>
    public class StructureOutputFormat : BaseConstantType<StructureOutputFormatEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<StructureOutputFormatEnumType, StructureOutputFormat> Instances =
            new Dictionary<StructureOutputFormatEnumType, StructureOutputFormat>
                {
                    {
                        StructureOutputFormatEnumType
                        .SdmxV1StructureDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV1StructureDocument, 
                        SdmxSchemaEnumType.VersionOne, 
                        false, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV2StructureDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV2StructureDocument, 
                        SdmxSchemaEnumType.VersionTwo, 
                        false, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV2RegistrySubmitDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV2RegistrySubmitDocument, 
                        SdmxSchemaEnumType.VersionTwo, 
                        false, 
                        true)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV2RegistryQueryResponseDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV2RegistryQueryResponseDocument, 
                        SdmxSchemaEnumType.VersionTwo, 
                        true, 
                        true)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV21StructureDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV21StructureDocument, 
                        SdmxSchemaEnumType.VersionTwoPointOne, 
                        false, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV21RegistrySubmitDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV21RegistrySubmitDocument, 
                        SdmxSchemaEnumType.VersionTwoPointOne, 
                        false, 
                        true)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .SdmxV21QueryResponseDocument, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .SdmxV21QueryResponseDocument, 
                        SdmxSchemaEnumType.VersionTwoPointOne, 
                        true, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType.Edi, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .Edi, 
                        SdmxSchemaEnumType.Edi, 
                        false, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType.Csv, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .Csv, 
                        SdmxSchemaEnumType.Csv, 
                        false, 
                        false)
                    }, 
                    {
                        StructureOutputFormatEnumType
                        .Xlsx, 
                        new StructureOutputFormat(
                        StructureOutputFormatEnumType
                        .Xlsx, 
                        SdmxSchemaEnumType.Xlsx, 
                        false, 
                        false)
                    }
                };

        /// <summary>
        ///     The _is query response.
        /// </summary>
        private readonly bool _isQueryResponse;

        /// <summary>
        ///     The _is registry document.
        /// </summary>
        private readonly bool _isRegistryDocument;

        /// <summary>
        ///     The _output version.
        /// </summary>
        private readonly SdmxSchemaEnumType _outputVersion;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureOutputFormat" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The enumeration type.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="isQueryResponse">
        ///     The is query response.
        /// </param>
        /// <param name="isRegistryDocument">
        ///     The is registry document.
        /// </param>
        private StructureOutputFormat(
            StructureOutputFormatEnumType enumType, 
            SdmxSchemaEnumType version, 
            bool isQueryResponse, 
            bool isRegistryDocument)
            : base(enumType)
        {
            this._outputVersion = version;
            this._isQueryResponse = isQueryResponse;
            this._isRegistryDocument = isRegistryDocument;
        }

        /// <summary>
        ///     Gets all instances
        /// </summary>
        public static IEnumerable<StructureOutputFormat> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether is query response.
        /// </summary>
        public bool IsQueryResponse
        {
            get
            {
                return this._isQueryResponse;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether is registry document.
        /// </summary>
        public bool IsRegistryDocument
        {
            get
            {
                return this._isRegistryDocument;
            }
        }

        /// <summary>
        ///     Gets the output version.
        /// </summary>
        public SdmxSchema OutputVersion
        {
            get
            {
                return SdmxSchema.GetFromEnum(this._outputVersion);
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="StructureOutputFormat" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="StructureOutputFormat" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static StructureOutputFormat GetFromEnum(StructureOutputFormatEnumType enumType)
        {
            StructureOutputFormat output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }
    }
}