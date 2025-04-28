// -----------------------------------------------------------------------
// <copyright file="StructureMapV3MutableCore.cs" company="EUROSTAT">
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
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    public class StructureMapV3MutableCore : MaintainableMutableCore<IStructureMapV3Object>, IStructureMapV3Mutable
    {
        private static readonly long serialVersionUID = 1L;
        private IStructureReference _sourceRef;
        private IStructureReference _targetRef;
        private IStructureReference _timeFormatMapping;
        private Dictionary<string, string> _fixedOutputs = new Dictionary<string, string>();
        private Dictionary<string, string> _fixedInputs = new Dictionary<string, string>();
        private List<IComponentMapV3MutableObject> _componentMaps = new List<IComponentMapV3MutableObject>();
        private List<ITimePatternMapMutableObject> _timePatternMaps = new List<ITimePatternMapMutableObject>();
        private List<IEpochMapMutableObject> _epochMap = new List<IEpochMapMutableObject>();

        public StructureMapV3MutableCore() : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.StructureMapV30))
        {
        }

        public StructureMapV3MutableCore(IStructureMapV3Object structureMap)
            : base(structureMap)
        {
            this._sourceRef = new StructureReferenceImpl(structureMap.SourceRef.TargetUrn);
            this._targetRef = new StructureReferenceImpl(structureMap.TargetRef.TargetUrn);
            this._timeFormatMapping = structureMap.TimeFormatMapping;          
            foreach (var compMap in structureMap.ComponentMaps)
            {
                _componentMaps.Add(new ComponentMapV3MutableCore(compMap, this));
            }
            this._fixedOutputs = new Dictionary<string, string>(structureMap.FixedOutputs);
            this._fixedInputs = new Dictionary<string, string>(structureMap.FixedInputs);
            foreach (ITimePatternMapObject timePatternMapBean in structureMap.TimePatternMaps)
            {
                _timePatternMaps.Add(new TimePatternMapMutableCore(timePatternMapBean, this));
            }
            foreach (IEpochMapObject epochMaps in structureMap.EpochMap)
            {
                _epochMap.Add(new EpochMapMutableCore(epochMaps, this));
            }
        }


        public override IStructureMapV3Object ImmutableInstance
        {
            get
            {
                return new StructureMapV3Core(this);
            }
        }

        public IStructureMapV3Mutable ReverseMapping()
        {
            IStructureReference sourceRefCopy = _sourceRef;
            IStructureReference targetRefCopy = _targetRef;
            Dictionary<string, string> fixedInputsCopy = new Dictionary<string, string>(_fixedInputs);
            Dictionary<string, string> fixedOutputsCopy = new Dictionary<string, string>(_fixedOutputs);
            _sourceRef = targetRefCopy;
            _targetRef = sourceRefCopy;
            _fixedInputs = fixedOutputsCopy;
            _fixedOutputs = fixedInputsCopy;
            foreach (var compMap in _componentMaps)
            {
                compMap.ReverseMapping();
            }
            return this;
        }

        public IStructureReference SourceRef => _sourceRef;

        public IStructureMapV3Mutable SetSourceRef(IStructureReference sourceRef)
        {
            this._sourceRef = sourceRef;
            return this;
        }

        public IStructureReference TargetRef => _targetRef;

        public IStructureMapV3Mutable SetTargetRef(IStructureReference targetRef)
        {
            this._targetRef = targetRef;
            return this;
        }

        public IStructureReference TimeFormatMapping => _timeFormatMapping;

        public IStructureMapV3Mutable SetTimeFormatMapping(IStructureReference timeFormatMapping)
        {
            this._timeFormatMapping = timeFormatMapping;
            return this;
        }

        public Dictionary<string, string> FixedOutputs => _fixedOutputs;

        public IStructureMapV3Mutable AddFixedOutput(string componentId, string outputValue)
        {
            if (_fixedOutputs == null)
            {
                _fixedOutputs = new Dictionary<string, string>();
            }
            _fixedOutputs[componentId] = outputValue;
            return this;
        }

        public void SetFixedOutputs(Dictionary<string, string> outputs)
        {
            _fixedOutputs = outputs;
        }

        public Dictionary<string, string> FixedInputs => _fixedInputs;

        public IStructureMapV3Mutable AddFixedInput(string componentId, string outputValue)
        {
            if (_fixedInputs == null)
            {
                _fixedInputs = new Dictionary<string, string>();
            }
            _fixedInputs[componentId] = outputValue;
            return this;
        }

        public void SetFixedInputs(Dictionary<string, string> inputs)
        {
            _fixedInputs = inputs;
        }


        public List<IComponentMapV3MutableObject> ComponentMaps => _componentMaps;

        public IStructureMapV3Mutable SetComponentMaps(List<IComponentMapV3MutableObject> componentMaps)
        {
            this._componentMaps = componentMaps;
            return this;
        }

        public IComponentMapV3MutableObject AddComponentMap()
        {
            if (_componentMaps == null)
            {
                _componentMaps = new List<IComponentMapV3MutableObject>();
            }
            var newBean = new ComponentMapV3MutableCore();
            _componentMaps.Add(newBean);
            return newBean;
        }


        public List<ITimePatternMapMutableObject> TimePatternMaps => _timePatternMaps;


        public ITimePatternMapMutableObject AddTimePatternMap()
        {
            if (_timePatternMaps == null)
            {
                _timePatternMaps = new List<ITimePatternMapMutableObject>();
            }
            var newBean = new TimePatternMapMutableCore();
            _timePatternMaps.Add(newBean);
            return newBean;
        }

        public List<IEpochMapMutableObject> EpochMap => _epochMap;

        public IEpochMapMutableObject AddEpochMap()
        {
            if (_epochMap == null)
            {
                _epochMap = new List<IEpochMapMutableObject>();
            }
            var newBean = new EpochMapMutableCore();
            _epochMap.Add(newBean);
            return newBean;
        }
    }


}
