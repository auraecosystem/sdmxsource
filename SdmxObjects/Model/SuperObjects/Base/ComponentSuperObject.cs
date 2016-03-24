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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Util.Extensions;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    /// ComponentSuperObject
    /// </summary>
    public abstract class ComponentSuperObject : IdentifiableSuperObject, IComponentSuperObject
    {
        private readonly ICodelistSuperObject _codelistBean;
        private readonly IComponent _componentBean;
        private readonly IConceptSuperObject _conceptSuperBean;

        /// <summary>
        /// Initializes a new instance of the <see cref="ComponentSuperObject"/> class.
        /// </summary>
        /// <param name="componentBean">The component bean.</param>
        /// <param name="codelistBean">The codelist bean.</param>
        /// <param name="conceptSuperBean">The concept super bean.</param>
        public ComponentSuperObject(IComponent componentBean, ICodelistSuperObject codelistBean,
            IConceptSuperObject conceptSuperBean)
            : base(componentBean)
        {
            _componentBean = componentBean;
            _codelistBean = codelistBean;
            if (codelistBean == null)
            {
                _codelistBean = conceptSuperBean.CoreRepresentation;
            }
            _conceptSuperBean = conceptSuperBean;
        }

        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(_componentBean.MaintainableParent);
                if (_codelistBean != null)
                {
                    returnSet.AddAll(_codelistBean.CompositeObjects);
                }
                if (_conceptSuperBean != null)
                {
                    returnSet.AddAll(_conceptSuperBean.CompositeObjects);
                }
                return returnSet;
            }
        }

        public IComponent BuiltFrom
        {
            get { return _componentBean; }
        }

        public IConceptSuperObject Concept
        {
            get { return _conceptSuperBean; }
        }

        public ITextFormat TextFormat
        {
            get
            {
                if (_componentBean.Representation != null)
                {
                    return _componentBean.Representation.TextFormat;
                }
                return null;
            }
        }

        public ICodelistSuperObject GetCodelist(bool useConceptIfRequired)
        {
            if (_codelistBean == null)
            {
                return _conceptSuperBean.CoreRepresentation;
            }
            return _codelistBean;
        }

        /// <summary>
        ///     Gets the codelist.
        /// </summary>
        /// <returns></returns>
        public ICodelistSuperObject GetCodelist()
        {
            return GetCodelist(true);
        }
    }
}