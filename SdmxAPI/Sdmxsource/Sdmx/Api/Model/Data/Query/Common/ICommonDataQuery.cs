// -----------------------------------------------------------------------
// <copyright file="ICommonDataQuery.cs" company="EUROSTAT">
//   Date Created : 2024-11-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;  
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    /// <summary> 
    ///  Contains all properties needed for a data query. 
    /// 
    ///  Use this instead of older <see cref="IBaseDataQuery"/>, <see cref="IDataQuery"/> and <see cref="IComplexDataQuery"/> interfaces. 
    /// </summary> 
    public interface ICommonDataQuery
    {

        DataType DataType { get; }

        CommonDataQueryType QueryType { get; }

        /// <summary> 
        /// Returns the Key Family (Data Structure Definition) that this query is returning data for. 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        IList<IDataStructureObject> DataStructures { get; }

        /// <summary> 
        /// Returns the Dataflow that the query is returning data for. 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        IList<IDataflowObject> Dataflows { get; }

        bool IncludeHistory { get; }

        bool AnnotationsRequested { get; }

        /// <summary> 
        ///  Returns the suggested maximum response size or null if unspecified 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        int DefaultLimit { get; }

        /// <summary> 
        ///  This method accomplishes the following criteria :match data based on when they were last updated 
        ///  The date points to the start date or the range that the queried date must occur within and/ or to the end period of the range 
        ///  It returns null if unspecified. 
        /// </summary>      
        IList<ITimeRange> LastUpdatedDateTimeRange { get; }

        /// <summary> 
        ///  
        ///  This is set only in REST and SOAP 2.0 requests 
        ///  
        ///  Returns the type of observations to be returned.
        ///  Defaults to ACTIVE 
        /// </summary>       
        ObservationAction ObservationAction { get; }

        /// <summary> 
        ///  Returns the id of the dimension to be attached at the observation level, 
        ///  if not specified the returned data will be time series. 
        /// </summary>      
        string DimensionAtObservation { get; }

        /// <summary> 
        ///  Returns the detail of the query.  The detail specifies whether to return just the series keys, just the data or everything. 
        ///  Defaults to FULL (everything)  
        ///  For REST V2.0 requests, {@link #Attributes}  and {@link #SpecificAttributes} are used instead 
        /// </summary>      
        DataQueryDetail DataQueryDetail { get; }

        /// <summary> 
        ///  Gets the attributes param of the query. 
        ///  Defaults to DSD  
        /// </summary>
        /// <returns>
        ///  the ATTRIBUTES 
        /// </returns> 
        Attributes Attributes { get; }

        /// <summary> 
        ///  Gets the values of the attributes param of the query if it has specific values 
        /// </summary>
        /// <returns>
        ///  the ATTRIBUTES 
        /// </returns> 
        IList<string> SpecificAttributes { get; }

        /// <summary> 
        ///  Gets the measures param of the query. 
        ///  Defaults to ALL 
        /// </summary>
        /// <returns>
        ///  the MEASURES 
        /// </returns> 
        Measures Measures { get; }

        /// <summary> 
        ///  Gets the values of the measures param of the query if it has specific values 
        /// </summary>
        /// <returns>
        ///  the MEASURES 
        /// </returns> 
        IList<string> SpecificMeasures { get; }

        /// <summary>         
        ///  This is set only in SOAP 2.1 requests    
        ///  Returns the Provision Agreement that the query is returning data for or null if unspecified 
        /// </summary>       
        IProvisionAgreementObject ProvisionAgreement { get; }

        /// <summary> 
        ///  Returns the first 'n' observations, for each series key,  to return as a result of a data query. 
        /// </summary>
        /// <returns>
        ///  first 'n' observations or null if unspecified 
        /// </returns> 
        int FirstNObservations { get; }

        /// <summary> 
        ///  Returns the last 'n' observations, for each series key, to return as a result of a data query. 
        /// </summary>
        /// <returns>
        ///  last 'n' observations or null if unspecified 
        /// </returns> 
        int LastNObservations { get; }

        /// <summary> 
        ///  Returns a list of selection groups. The list is empty if no selection groups have been added. 
        /// </summary>        
        IList<IComplexDataQuerySelectionGroup> SelectionGroups { get; }

        IList<ComponentFilter> ComponentFilters { get; }

        /// <summary> 
        ///  Returns a list of time dimension filters 
        /// </summary>
        /// <returns>
        ///  The list of <see cref="ICommonTimePeriodFilter"/>
        /// </returns> 
        IList<ICommonTimePeriodFilter> TimeFilters { get; }
    }

}