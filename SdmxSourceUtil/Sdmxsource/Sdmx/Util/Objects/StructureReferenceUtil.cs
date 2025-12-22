// -----------------------------------------------------------------------
// <copyright file="StructureReferenceUtil.cs" company="EUROSTAT">
//   Date Created : 2025-12-22
//   Copyright (c) 2025 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtil.
// 
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System.Text.RegularExpressions;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    /// <summary>
    /// Structure Reference util class
    /// </summary>
    public static class StructureReferenceUtil
    {
        /// <summary>
        /// Returns a value indicating if two structure reference match, when considering wildcards in id, agency and/or version
        /// Note in version it should ignore the -draft
        /// </summary>
        /// <param name="first">The first <see cref="IStructureReference"/></param>
        /// <param name="second">The second <see cref="IStructureReference"/></param>
        /// <returns><c>true</c> if both match; otherwise false</returns>
        public static bool IsMatchWithWildcards(IStructureReference first, IStructureReference second)
        {
            if (first == null)
            {
                return second != null;
            }

            if (second == null)
            {
                return false;
            }

            // if they are not equal then we check the wildcards in version
            if (first.MaintainableStructureEnumType.EnumType == SdmxStructureEnumType.Any || second.MaintainableStructureEnumType.EnumType == SdmxStructureEnumType.Any 
                || second.MaintainableStructureEnumType == first.MaintainableStructureEnumType)
            {
                // equals checks if they are exactly the same
                if (first.Equals(second))
                {
                    return true;
                }

                if ( first.HasAgencyId() && second.HasAgencyId())
                {
                    // If the AgencyId has the wildcard character then we will use Java's matches method to see if the value matches
                    // otherwise just use the equals method. Only use 'matches' when the wildcard is present to avoid any other side-effects
                    // of RegEx (e.g. the dot character)
                    if (!IsMatchWithWildcards(first.AgencyId, second.AgencyId))
                    {
                        return false;
                    }
                }

                if (first.HasMaintainableId() && second.HasMaintainableId())
                {
                    if (!IsMatchWithWildcards(first.MaintainableId, second.MaintainableId))
                    {
                        return false;
                    }
                }

                if (first.HasVersion() && second.HasVersion())
                {
                    if (!WildcardHelper.IsWildcard(second.Version) && !WildcardHelper.IsWildcard(first.Version))
                    {
                        if (!VersionableUtil.IsMatch(second.Version, first.Version))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            return false;
        }


        /// <summary>
        /// Returns a value indicating whether an AgencyID or ID match, considering the '*' wildcard character if present
        /// </summary>
        /// <param name="first">The first id or agency id </param>
        /// <param name="second">The second id or agency id </param>
        /// <returns><c>true</c> if both match; otherwise false</returns>
        public static bool IsMatchWithWildcards(string first, string second)
        {
            if (HasWildcard(first))
            {
                if (!TryMatchWithWildcard(first, second))
                {
                    return false;
                }
            }
            else if (HasWildcard(second))
            {
                if (!TryMatchWithWildcard(second, first))
                {
                    return false;
                }
            }
            else if (!first.Equals(second))
            {
                return false;
            }

            return true;
        }

        private static bool HasWildcard(string source)
        {
            return source.Contains("*");
        }
        private static bool TryMatchWithWildcard(string source, string target)
        {
            // If the source has the wildcard character then we will use Java's/.NET's matches method to see if the value matches
            // otherwise just use the equals method. Only use 'matches' when the wildcard is present to avoid any other side-effects
            // of RegEx (e.g. the dot character)
            string y = Regex.Replace(source, "\\*", ".*");
            if (!Regex.IsMatch(target, y))
            {
                return false;
            }

            return true;
        }
    }
}