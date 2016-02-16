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
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Util.Extensions;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    /// SuperObject
    /// </summary>
    public abstract class SuperObject : ISuperObject
    {
        private static long _serialVersionUid = -4753953853772865900L;
        private readonly ISdmxObject _builtFrom;

        /// <summary>
        /// Initializes a new instance of the <see cref="SuperObject"/> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <exception cref="SdmxSemmanticException">Super Bean missing the required SDMXBean that it is built from</exception>
        public SuperObject(ISdmxObject builtFrom)
        {
            if (builtFrom == null)
            {
                throw new SdmxSemmanticException("Super Bean missing the required SDMXBean that it is built from");
            }
            _builtFrom = builtFrom;
        }

        public ISdmxObject BuiltFrom
        {
            get { return _builtFrom; }
        }

        public virtual ISet<IMaintainableObject> CompositeObjects
        {
            get { return new HashSet<IMaintainableObject>(); }
        }

        /// <summary>
        /// Adds to set.
        /// </summary>
        /// <typeparam name="TV">The type of the v.</typeparam>
        /// <param name="returnSet">The return set.</param>
        /// <param name="superBeans">The super beans.</param>
        protected void AddToSet<TV>(ISet<IMaintainableObject> returnSet, List<TV> superBeans) where TV : ISuperObject
        {
            if (superBeans != null)
            {
                foreach (var superBean in superBeans)
                {
                    returnSet.AddAll(superBean.CompositeObjects);
                }
            }
        }
    }
}