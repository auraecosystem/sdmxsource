// -----------------------------------------------------------------------
// <copyright file="ComponentMapV3Core.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping
{
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class ComponentMapV3Core : AnnotableCore, IComponentMapV3Object
    {
        private List<string> _sourceComponents = new List<string>();
        private List<string> _targetComponents = new List<string>();
        private ICrossReference _representationMapRef;
        private string key;

        public ComponentMapV3Core(IComponentMapV3MutableObject bean, IStructureMapV3Object parent) : base(bean, parent)
        {
            if (bean.SourceComponents != null)
            {
                _sourceComponents = new List<string>(bean.SourceComponents);
            }
            if (bean.TargetComponents != null)
            {
                _targetComponents = new List<string>(bean.TargetComponents);
            }
            if (bean.RepresentationMapRef != null)
            {
                _representationMapRef = new CrossReferenceImpl(this, bean.RepresentationMapRef);
            }
            Validate();
        }

        private void Validate()
        {
            if (!_sourceComponents.Any())
            {
                throw new SdmxSemmanticException("Component Map missing source component");
            }

            if (!_targetComponents.Any())
            {
                throw new SdmxSemmanticException("Component Map missing target component");
            }
            if (_representationMapRef != null && _representationMapRef.TargetReference != SdmxStructureEnumType.RepresentationMapV30)
            {
                throw new SdmxSemmanticException("Component Map illegal reference '" + _representationMapRef.TargetUrn + "'. Expecting a reference to a Representation Map");
            }

            _sourceComponents = _sourceComponents.AsReadOnly().ToList();
            _targetComponents = _targetComponents.AsReadOnly().ToList();

            string sourceComponentsStr = string.Join(":", _sourceComponents);
            string targetComponentsStr = string.Join(":", _targetComponents);
            key = $"{sourceComponentsStr}-{targetComponentsStr}";
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="bean"></param>
        /// <param name="includeFinalProperties"></param>
        /// <param name="diff"></param>
        /// <returns></returns>
        public override bool DeepEquals(ISdmxObject bean, bool includeFinalProperties, IDiffReport diff)
        {
            if (bean == null || bean.StructureType != StructureType)
            {
                return false;
            }

            ComponentMapV3Core that = (ComponentMapV3Core)bean;
            bool returnVal = true;

            if (!EquivalentCollection(this,_sourceComponents, that._sourceComponents, nameof(SourceComponents), diff))
            {
                returnVal = false;
            }
            if (!EquivalentCollection(this, _targetComponents, that._targetComponents, nameof(TargetComponents), diff))
            {
                returnVal = false;
            }
            if (!Equivalent(_representationMapRef, that._representationMapRef, diff))
            {
                returnVal = false;
            }

            return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
        }

        public string Key => key;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override ISet<ICrossReference> CrossReferences
        {
            get
            {
                HashSet<ICrossReference> references = new HashSet<ICrossReference>();
                if (_representationMapRef != null)
                {
                    references.Add(_representationMapRef);
                }
                return references;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<string> SourceComponents { get { return _sourceComponents; } }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<string> TargetComponents {  get { return _targetComponents; } }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference RepresentationMapRef {  get { return _representationMapRef; } }

        
    }

}
