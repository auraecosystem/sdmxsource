// -----------------------------------------------------------------------
// <copyright file="StructureMapV3Core.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Time;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;

    // Describes a mapping relationship between two Dataflows or data structures (DSDs).
    // Ultimately the mapping rules are defined for the DSD, even if the structure map is in the context of a Dataflow.
    public class StructureMapV3Core : MaintainableObjectCore<IStructureMapV3Object, IStructureMapV3Mutable>, IStructureMapV3Object
    {
        private static readonly long serialVersionUID = 2L;
        private ICrossReference _sourceRef;
        private ICrossReference _targetRef;
        private ICrossReference _timeFormatMapping;
        private Dictionary<string, string> _fixedOutputs = new Dictionary<string, string>();
        private Dictionary<string, string> _fixedInputs = new Dictionary<string, string>();
        private List<IComponentMapV3Object> _componentMap = new List<IComponentMapV3Object>();
        private List<ITimePatternMapObject> _timePatternMap = new List<ITimePatternMapObject>();
        private List<IEpochMapObject> _epochMap = new List<IEpochMapObject>();

        // Stub constructor
        private StructureMapV3Core(IStructureMapV3Object bean, Uri actualLocation, bool isServiceUrl) : base(bean, actualLocation, isServiceUrl)
        {
        }

        public StructureMapV3Core(IStructureMapV3Mutable bean) : base(bean)
        {
            if (bean.SourceRef != null)
            {
                this._sourceRef = new CrossReferenceImpl(this, bean.SourceRef);
            }
            if (bean.TargetRef != null)
            {
                this._targetRef = new CrossReferenceImpl(this, bean.TargetRef);
            }
            if (bean.TimeFormatMapping != null)
            {
                this._timeFormatMapping = new CrossReferenceImpl(this, bean.TimeFormatMapping);
            }
            if (bean.ComponentMaps != null)
            {
                foreach (var map in bean.ComponentMaps)
                {
                    this._componentMap.Add(new ComponentMapV3Core(map, this));
                }
            }
            if (bean.TimePatternMaps != null)
            {
                foreach (var map in bean.TimePatternMaps)
                {
                    this._timePatternMap.Add(new TimePatternMapCore(map, this));
                }
            }
            if (bean.EpochMap != null)
            {
                foreach (var map in bean.EpochMap)
                {
                    this._epochMap.Add(new EpochMapCore(map, this));
                }
            }
            if (bean.FixedOutputs != null)
            {
                this._fixedOutputs = new Dictionary<string, string>(bean.FixedOutputs);
            }
            if (bean.FixedInputs != null)
            {
                this._fixedInputs = new Dictionary<string, string>(bean.FixedInputs);
            }
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError);
            }
        }

        // Validation method
        private void Validate()
        {
            if (!this.IsExternalReference.IsTrue)
            {
                ValidateReference(_sourceRef);
                ValidateReference(_targetRef);
                if (_sourceRef == null)
                {
                    throw new SdmxSemmanticException("Structure Map missing source structure reference");
                }
                if (_targetRef == null)
                {
                    throw new SdmxSemmanticException("Structure Map missing target structure reference");
                }
                if (_sourceRef.TargetReference != _targetRef.TargetReference)
                {
                    throw new SdmxSemmanticException("Source and target must both reference the same structure type");
                }
                if (_timeFormatMapping != null)
                {
                    if (_timeFormatMapping.TargetReference != SdmxStructureEnumType.RepresentationMapV30)
                    {
                        throw new SdmxSemmanticException("Illegal reference to '" + _timeFormatMapping.TargetReference + "'.  Reference expected to either a Codelist or Valuemap");
                    }
                }
            }
        }

        public override IStructureMapV3Object GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new StructureMapV3Core(this, actualLocation, isServiceUrl);
        }

        private void ValidateReference(ICrossReference reference)
        {
            if (reference != null)
            {
                switch (reference.TargetReference.EnumType)
                {
                    case SdmxStructureEnumType.Dataflow:
                    case SdmxStructureEnumType.Dsd:  //OK
                        break;
                    default:
                        throw new SdmxSemmanticException("Illegal reference to '" + reference.TargetUrn + "'.  Reference expected to either a Dataflow or DSD");
                }
            }
        }

        // DeepEquals method
        public override bool DeepEquals(ISdmxObject bean, bool includeFinalProperties, IDiffReport diff)
        {
            if (bean == null)
            {
                return false;
            }
            if (bean.StructureType == this.StructureType)
            {
                IStructureMapV3Object that = (IStructureMapV3Object)bean;
                bool returnVal = true;
                if (!base.Equivalent(_sourceRef, that.SourceRef, diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(_targetRef, that.TargetRef, diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(_timeFormatMapping, that.TimeFormatMapping, diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.ComponentMaps, that.ComponentMaps, includeFinalProperties, nameof(ComponentMaps), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.TimePatternMaps, that.TimePatternMaps, includeFinalProperties, nameof(TimePatternMaps), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.EpochMap, that.EpochMap, includeFinalProperties, nameof(EpochMap), diff))
                {
                    returnVal = false;
                }

                //TODO needs changes to EquivalentMap
                //if (!base.EquivalentMap(bean, this.FixedOutputs, that.FixedOutputs, nameof(FixedOutputs), diff))
                //{
                //    returnVal = false;
                //}
                //if (!base.EquivalentMap(bean, this.FixedInputs, that.FixedInputs, nameof(FixedInputs), diff))
                //{
                //    returnVal = false;
                //}
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////REFERENCES				             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public override ISet<ICrossReference> CrossReferences
        {
            get
            {
                HashSet<ICrossReference> references = new HashSet<ICrossReference>();
                references.Add(_sourceRef);
                references.Add(_targetRef);
                if (_timeFormatMapping != null)
                {
                    references.Add(_timeFormatMapping);
                }
                return references;
            }
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES				             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public override ISet<ISdmxObject> Composites
        {
            get 
            {
                ISet<ISdmxObject> composites = base.Composites;
                base.AddToCompositeSet(_componentMap, composites);
                return composites; 
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override IStructureMapV3Mutable MutableInstance => new StructureMapV3MutableCore(this);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference SourceRef => this._sourceRef;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference TargetRef => this._targetRef;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<IComponentMapV3Object> ComponentMaps => this._componentMap;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<ITimePatternMapObject> TimePatternMaps => this._timePatternMap;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<IEpochMapObject> EpochMap => this._epochMap;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference TimeFormatMapping => this._timeFormatMapping;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Dictionary<string, string> FixedOutputs => this._fixedOutputs;
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public Dictionary<string, string> FixedInputs => this._fixedInputs;
    }
}
