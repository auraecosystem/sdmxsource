// -----------------------------------------------------------------------
// <copyright file="ValueListObjectCore.cs" company="EUROSTAT">
//   Date Created : 2024-04-23
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Valuelist
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Valuelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Diff;
    using Org.Sdmxsource.Util.Extensions;

    [Serializable]
    public class ValueListObjectCore : MaintainableObjectCore<IValueListObject, IValueListMutableObject>, IValueListObject
    {
        private static readonly long serialVersionUID = 2L;

        [NonSerialized]
        private int idMinLength = -1;
        [NonSerialized]
        private int idMaxLength = -1;

        private IList<IValueItemObject> _items = new List<IValueItemObject>();
        private bool _partial;

        [NonSerialized]
        private IDictionary<string, IValueItemObject> byId = null;

        public ValueListObjectCore(IValueListMutableObject sdmxObject) : base(sdmxObject)
        {
            this._partial = sdmxObject.Partial;
            if (sdmxObject.Items != null)
            {
                int i = 1;
                foreach (IValueItemMutableObject currentItem in sdmxObject.Items)
                {
                    _items.Add(new ValueItemObjectCore(currentItem, this, i));
                    i++;
                }
            }
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }

        /// <summary> 
        /// Stub Constructor 
        /// </summary>
        /// <param name=" sdmxObject"> 
        /// </param>
        /// <param name=" actualLocation"> 
        /// </param>
        /// <param name=" isServiceUrl"> 
        /// </param> 
        public ValueListObjectCore(IMaintainableObject sdmxObject, Uri actualLocation, bool isServiceUrl)
            : base(sdmxObject, actualLocation, isServiceUrl)
        {
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
        }
     
        public IList<IValueItemObject> Items => _items;

        public bool IsPartial => _partial;
        public int CodeMinLength => GetCodeMinLength();
        public int CodeMaxLength => GetCodeMaxLength();

        public int GetCodeMinLength()
        {
            if (idMinLength < 1)
            {
                if (_items.Count == 0)
                {
                    return -1;
                }
                idMinLength = int.MaxValue;
                foreach (IValueItemObject currentCode in this._items)
                {
                    int codeLength = currentCode.Id.Length;
                    idMinLength = Math.Min(idMinLength, codeLength);
                }
            }
            return idMinLength;
        }
      
        public int GetCodeMaxLength()
        {
            if (idMaxLength < 1)
            {
                if (_items.Count == 0)
                {
                    return -1;
                }
                foreach (IValueItemObject currentCode in this._items)
                {
                    int codeLength = currentCode.Id.Length;
                    idMaxLength = Math.Max(idMaxLength, codeLength);
                }
            }
            return idMaxLength;
        }
       
        public override IValueListObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new ValueListObjectCore(this, actualLocation, isServiceUrl); 
        }

        public override IValueListMutableObject MutableInstance => new ValueListMutableCore(this);
        
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType != this.StructureType)
            {
                return false;
            }
            IValueListObject that = (IValueListObject)sdmxObject;
            bool returnVal = true;
            if (!base.Equivalent(_items, that.Items, includeFinalProperties, "ValueItem", diff))
            {
                returnVal = false;
            }
            if (!base.Equivalent(this.IsPartial, that.IsPartial, "Is Partial", diff))
            {
                returnVal = false;
            }
            return returnVal && base.DeepEqualsInternal(sdmxObject, includeFinalProperties, diff);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            _items = new ReadOnlyCollection<IValueItemObject>(_items); //Collections.UnmodifiableList(_items);
            this.byId = new Dictionary<string, IValueItemObject>();
            foreach (IValueItemObject currentItem in _items)
            {
                string itemId = currentItem.Id;
                if (this.byId.ContainsKey(itemId))
                {
                    string errorMsg = "Item '" + itemId + "' appears multiple times in the Value IList";
                    throw new SdmxSemmanticException(errorMsg);
                }
                this.byId.Add(itemId, currentItem);
            }
        }

        public IValueItemObject GetItemById(string id)
        {
            if (byId == null)
            {
                BuildByIdMap();
            }
            return byId[id];
        }
        
        public IList<IValueItemObject> GetChildren(string id)
        {
            return Enumerable.Empty<IValueItemObject>().ToList(); 
        }

        public IEnumeratedListObject<IValueItemObject> FilterItems(ICollection<string> items, bool keep)
        {
            if (byId == null)
            {
                BuildByIdMap();
            }
            ISet<string> allIds = (ISet<string>)byId.Keys;
            IValueListMutableObject vlMutable;
            if (items.Count >= allIds.Count && allIds.ContainsAll(items))
            {
                if (keep)
                {
                    //Nothing to Filter
                    return this;
                }
                vlMutable = this.MutableInstance;
                vlMutable.Items = null;
                vlMutable.Partial = true;
                return (IValueListObject)vlMutable.ImmutableInstance;
            }
            vlMutable = this.MutableInstance;

            IList<IValueItemMutableObject> toKeep = new List<IValueItemMutableObject>();
            foreach (IValueItemMutableObject item in vlMutable.Items)
            {
                if (items.Contains(item.Id))
                {
                    if (keep)
                    {
                        toKeep.Add(item);
                    }
                }
                else if (!keep)
                {
                    toKeep.Add(item);
                }
            }
            vlMutable.Items = toKeep;
            vlMutable.Partial = true;
            return (IValueListObject)vlMutable.ImmutableInstance;
        }

        private void BuildByIdMap()
        {
            IDictionary<string, IValueItemObject> byId = new Dictionary<string, IValueItemObject>();
            foreach (IValueItemObject currentItem in _items)
            {
                byId.Put(currentItem.Id, currentItem);
            }
            this.byId = byId;
        }
    }

}