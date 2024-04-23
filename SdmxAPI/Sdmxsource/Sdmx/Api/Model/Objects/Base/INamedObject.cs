// -----------------------------------------------------------------------
// <copyright file="INamedObject.cs" company="EUROSTAT">
//   Date Created : 2024-04-22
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    using System.Collections.Generic;

    /// <summary>
    ///  To support objects that are not necessarily nameable as they may not be identifiable, but have names and possibly descriptions 
    /// </summary> 
    public interface INamedObject : ISdmxObject
    {

        /// <summary> 
        ///  Returns the Id   
        /// </summary>      
        string Id { get; }

        /// <summary> 
        ///  Returns the names for this item.   
        ///  The returned list may be filtered by any LocaleFilters that are in effect.   
        /// </summary>  
        /// <returns></returns>
        IList<ITextTypeWrapper> Names { get; }

        /// <summary>      
        /// Returns the names for this item.      
        /// The returned list may be filtered by any LocaleFilters that are in effect unless the parameter disableLocaleFilter is set to true.   
        /// </summary>
        /// <param name=" disableLocaleFilter"> if true, all names will be returned, if false, if a LocaleFilter is in effect then the returned IList may be filtered by Locale </param>      
        IList<ITextTypeWrapper> GetNames(bool disableLocaleFilter);

        /// <summary>      
        /// /// Returns the descriptions for this item.      
        /// /// The returned list may be filtered by any LocaleFilters that are in effect.   
        /// /// </summary>
        /// <returns></returns> 
        IList<ITextTypeWrapper> Descriptions { get; }

        /// <summary>     
        ///  Returns the descriptions for this item.      
        ///  The returned list may be filtered by any LocaleFilters that are in effect unless the parameter disableLocaleFilter is set to true.      
        /// </summary>
        /// <param name=" disableLocaleFilter"> if true, all descriptions will be returned, if false, if a LocaleFilter is in effect then the returned IList may be filtered by Locale </param>
        /// <returns></returns> 
        IList<ITextTypeWrapper> GetDescriptions(bool disableLocaleFilter);

        /// <summary>Returns the name in the default locale</summary>
        /// <returns></returns> 
        string Name { get; }

        /// <summary>   
        ///  Returns the name in the given locale</summary>
        /// <returns></returns> 
        string GetName(string locale);

        /// <summary>  
        /// Returns the description in the default locale </summary>
        /// <returns> first locale value it finds or null if there are none </returns> 
        string Description { get; }

    }

}