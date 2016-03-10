// -----------------------------------------------------------------------
// <copyright file="SuperObjectRefUtil.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /**
    * This class provides utility methods that can be performed on a MaintainableSuperBean
    */
    public class SuperObjectRefUtil<T>
        where T : IMaintainableSuperObject
    {
        /**
	 * For a set of maintainables, this method will return the maintainable that has the same agencyId, Id and version as the reference bean.
	 * <p/>
	 * If the ref bean does not have a agency id, id and then it will result in an error.  If version information is missing, then the latest version
	 * will be assumed.
	 * <p/>
	 * This method will stop at the first match and return it, no checks are performed on the type of maintainables in the set.
	 * <p/>
	 * If no match is found null is returned.  
	 *  
	 * @param maintainables
	 * @param ref
	 * @return
	 */

        /// <summary>
        ///     Resolves the reference.
        /// </summary>
        /// <param name="maintainables">The maintainables.</param>
        /// <param name="bean">The bean.</param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentException">
        ///     Ref is null
        ///     or
        ///     Ref is mising AgencyId
        ///     or
        ///     Ref is mising Id
        /// </exception>
        public static IMaintainableSuperObject ResolveReference<TV>(
            IEnumerable<TV> maintainables, 
            IMaintainableRefObject bean) where TV : IMaintainableSuperObject
        {
            if (bean == null)
            {
                throw new ArgumentException("Ref is null");
            }

            if (!bean.HasAgencyId())
            {
                throw new ArgumentException("Ref is mising AgencyId");
            }

            if (!bean.HasMaintainableId())
            {
                throw new ArgumentException("Ref is mising Id");
            }

            IMaintainableSuperObject latestVersion = null;
            if (maintainables != null)
            {
                foreach (var current in maintainables)
                {
                    if (current.AgencyId.Equals(bean.AgencyId))
                    {
                        if (current.Id.Equals(bean.MaintainableId))
                        {
                            if (!bean.HasVersion())
                            {
                                if (latestVersion == null
                                    || VersionableUtil.IsHigherVersion(current.Version, latestVersion.Version))
                                {
                                    latestVersion = current;
                                }
                            }
                            else if (current.Version.Equals(bean.Version))
                            {
                                return current;
                            }
                        }
                    }
                }
            }

            return latestVersion;
        }

        /// <summary>
        ///     Resolves the references.
        /// </summary>
        /// <param name="maintainables">The maintainables.</param>
        /// <param name="bean">The bean.</param>
        /// <returns></returns>
        public ISet<T> ResolveReferences(IEnumerable<T> maintainables, IMaintainableRefObject bean)
        {
            var returnSet = new HashSet<T>();

            if (bean == null)
            {
                bean = new MaintainableRefObjectImpl();
            }

            var hasAgencyFilter = ObjectUtil.ValidString(bean.AgencyId);
            var hasIdFilter = ObjectUtil.ValidString(bean.MaintainableId);
            var hasVersionFilter = ObjectUtil.ValidString(bean.Version);

            var agencyId = bean.AgencyId;
            var id = bean.MaintainableId;
            var version = bean.Version;

            if (maintainables != null)
            {
                foreach (var current in maintainables)
                {
                    if (hasAgencyFilter && !agencyId.Equals(current.AgencyId))
                    {
                        continue;
                    }

                    if (hasIdFilter && !id.Equals(current.Id))
                    {
                        continue;
                    }

                    if (hasVersionFilter && !version.Equals(current.Version))
                    {
                        continue;
                    }

                    returnSet.Add(current);
                }
            }

            return returnSet;
        }
    }
}