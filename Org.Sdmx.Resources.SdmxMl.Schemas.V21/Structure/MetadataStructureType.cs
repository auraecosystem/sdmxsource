// -----------------------------------------------------------------------
// <copyright file="MetadataStructureType.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure
{
    /// <summary>
    ///     <para>
    ///         MetadataStructureType is used to describe a metadata structure definition, which is defined as a collection of
    ///         metadata concepts, their structure and usage when used to collect or disseminate reference metadata.
    ///     </para>
    /// </summary>
    public partial class MetadataStructureType
    {
        /// <summary>
        ///     Gets or sets the MetadataStructureComponents. MetadataStructureComponents defines the grouping of the sets of the
        ///     components that make up the metadata structure definition. All components and component list (target identifiers,
        ///     identifier components, report structures, and metadata attributes) in the structure definition must have a unique
        ///     identification.
        /// </summary>
        public MetadataStructureComponents MetadataStructureComponents
        {
            get
            {
                return (MetadataStructureComponents)this.Grouping;
            }

            set
            {
                this.Grouping = value;
            }
        }
    }
}