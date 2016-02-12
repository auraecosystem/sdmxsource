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
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.CategoryScheme
{
    /// <summary>
    /// CategorisationSuperBeanImpl
    /// </summary>
    public class CategorisationSuperBeanImpl : MaintainableSuperBeanImpl, ICategorisationSuperObject
    {
        private static long serialVersionUID = 1L;

        /// <summary>
        /// Initializes a new instance of the <see cref="CategorisationSuperBeanImpl"/> class.
        /// </summary>
        /// <param name="categorisation">The categorisation.</param>
        /// <param name="retMan">The ret man.</param>
        public CategorisationSuperBeanImpl(ICategorisationObject categorisation, IIdentifiableRetrievalManager retMan)
            : base(categorisation)
        {
            Category = retMan.GetIdentifiableObject<ICategoryObject>(categorisation.CategoryReference);
            Structure = retMan.GetIdentifiableObject(categorisation.StructureReference);

            if (Structure == null)
            {
                throw new CrossReferenceException(categorisation.StructureReference);
            }
            if (Category == null)
            {
                throw new CrossReferenceException(categorisation.CategoryReference);
            }
        }


        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                returnSet.Add(Structure.MaintainableParent);
                returnSet.Add(Category.MaintainableParent);
                return returnSet;
            }
        }

        public new ICategorisationObject BuiltFrom { get; private set; }

        public ICategoryObject Category { get; private set; }

        public IIdentifiableObject Structure { get; private set; }
    }
}