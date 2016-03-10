// -----------------------------------------------------------------------
// <copyright file="ComponentSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     ComponentSuperObject
    /// </summary>
    public abstract class ComponentSuperObject : IdentifiableSuperObject, IComponentSuperObject
    {
        private readonly ICodelistSuperObject _codelistBean;

        private readonly IComponent _componentBean;

        private readonly IConceptSuperObject _conceptSuperBean;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentSuperObject" /> class.
        /// </summary>
        /// <param name="componentBean">The component bean.</param>
        /// <param name="codelistBean">The codelist bean.</param>
        /// <param name="conceptSuperBean">The concept super bean.</param>
        public ComponentSuperObject(
            IComponent componentBean, 
            ICodelistSuperObject codelistBean, 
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

        public IComponent BuiltFrom
        {
            get
            {
                return _componentBean;
            }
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

        public IConceptSuperObject Concept
        {
            get
            {
                return _conceptSuperBean;
            }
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