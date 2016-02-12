/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    ///     NameableSuperBeanImpl
    /// </summary>
    public abstract class NameableSuperBeanImpl : IdentifiableSuperBeanImpl, INameableSuperObject
    {
        private static long serialVersionUID = 1L;


        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableSuperBeanImpl" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public NameableSuperBeanImpl(INameableObject identifiable) : base(identifiable)
        {
            Names = LocaleUtil.BuildLocalMap(identifiable.Names);
            Descriptions = LocaleUtil.BuildLocalMap(identifiable.Descriptions);
        }

        public string Description
        {
            get
            {
                if (Descriptions == null || Descriptions.Count == 0)
                {
                    return null;
                }
                var returnStr = LocaleUtil.GetStringByDefaultLocale(Descriptions);
                if (returnStr == null && Descriptions.Count > 0)
                {
                    return Descriptions.Values.ElementAt(0);
                }
                return returnStr;
            }
        }

        public IDictionary<CultureInfo, string> Descriptions { get; private set; }

        public string Name
        {
            get
            {
                if (Names == null || Names.Count == 0)
                {
                    return null;
                }
                var returnStr = LocaleUtil.GetStringByDefaultLocale(Names);
                if (returnStr == null)
                {
                    return Names.Values.ElementAt(0);
                }
                return returnStr;
            }
        }

        public IDictionary<CultureInfo, string> Names { get; private set; }

        public string GetDescription(CultureInfo loc)
        {
            var returnStr = Descriptions[loc];
            if (returnStr == null && Descriptions.Count > 0)
            {
                return Descriptions.Values.ElementAt(0);
            }
            return returnStr;
        }

        public string GetName(CultureInfo loc)
        {
            return Names[loc];
        }
    }
}