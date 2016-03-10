// -----------------------------------------------------------------------
// <copyright file="StructureType.cs" company="EUROSTAT">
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
    // JAVADOC missing

    /// <summary>
    ///     The structure type.
    /// </summary>
    public enum StructureType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The structure.
        /// </summary>
        Structure, 

        /// <summary>
        ///     The metadata report.
        /// </summary>
        MetadataReport, 

        /// <summary>
        ///     The registry interface.
        /// </summary>
        RegistryInterface, 

        /// <summary>
        ///     The query message.
        /// </summary>
        QueryMessage
    }

    /*
     * The only method is the ToString() and it matches the output of The enumeration. So no reason to do this.
    public class StructureType : BaseConstantType<StructureType>
    {
        public static readonly StructureType Structure = new StructureType("Structure");
        public static readonly StructureType MetadataReport = new StructureType("MetadataReport");
        public static readonly StructureType RegistryInterface = new StructureType("RegistryInterface");
        public static readonly StructureType QueryMessage = new StructureType("QueryMessage");

        public static IEnumerable<StructureType> Values
        {
            get
            {
                yield return Structure;
                yield return MetadataReport;
                yield return RegistryInterface;
                yield return QueryMessage;
            }
        }

        private string _nodeName;

        private StructureType(string nodeName)
        {
            this._nodeName = nodeName;
        }

        public override string ToString()
        {
            return this._nodeName;
        }
    }
     */
}