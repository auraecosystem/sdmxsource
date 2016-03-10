// -----------------------------------------------------------------------
// <copyright file="ReflectionExtensionMethods.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    ///     Extensions related to Reflection
    /// </summary>
    public static class ReflectionExtensionMethods
    {
        /// <summary>
        ///     Get public instance properties of <paramref name="type" />. Works with interface inheritance
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>The public properties of <paramref name="type" /></returns>
        /// <remarks>Credit goes to <a href="http://stackoverflow.com/a/2444090">An answer at SO</a></remarks>
        public static PropertyInfo[] GetPublicProperties(this Type type)
        {
            if (type.IsInterface)
            {
                var propertyInfos = new HashSet<PropertyInfo>();

                var considered = new HashSet<Type>();
                var queue = new Queue<Type>();
                considered.Add(type);
                queue.Enqueue(type);
                while (queue.Count > 0)
                {
                    var subType = queue.Dequeue();
                    foreach (var subInterface in subType.GetInterfaces())
                    {
                        if (!considered.Contains(subInterface))
                        {
                            considered.Add(subInterface);
                            queue.Enqueue(subInterface);
                        }
                    }

                    var typeProperties =
                        subType.GetProperties(
                            BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.Instance);

                    propertyInfos.UnionWith(typeProperties);
                }

                return propertyInfos.ToArray();
            }

            return type.GetProperties(BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.Instance);
        }
    }
}