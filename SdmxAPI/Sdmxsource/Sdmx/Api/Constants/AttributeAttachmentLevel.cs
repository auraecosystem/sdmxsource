// -----------------------------------------------------------------------
// <copyright file="AttributeAttachmentLevel.cs" company="EUROSTAT">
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
    /// <summary>
    ///     Defines all the attachment levels of attributes in a key family
    /// </summary>
    public enum AttributeAttachmentLevel
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Attribute is relevant to the entire dataset
        /// </summary>
        DataSet, 

        /// <summary>
        ///     Attribute is relevant to a Group, in which case the group identifier is needed to define the group the attribute
        ///     attaches to
        /// </summary>
        Group, 

        /// <summary>
        ///     Attribute is relevant to a Group of Dimensions (no formally specified in a Group)
        /// </summary>
        DimensionGroup, 

        /// <summary>
        ///     Attribute is relevant to a single Observation
        /// </summary>
        Observation
    }
}