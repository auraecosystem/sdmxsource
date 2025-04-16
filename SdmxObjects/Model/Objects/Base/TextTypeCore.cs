// -----------------------------------------------------------------------
// <copyright file="TextTypeCore.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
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
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Base
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Util;

    public class TextTypeCore : SdmxObjectCore, ITextTypeObject
    {

        private IList<ITextTypeWrapper> _textTypes = new List<ITextTypeWrapper>();
        private string property;

        /// <summary> 
        /// </summary>
        /// <param name=" property"> - the property on the owning Object, for example Name, Description 
        /// </param>
        /// <param name=" ImutableObject"> 
        /// </param>
        /// <param name=" parent"> 
        /// </param> 
        public TextTypeCore(string property, ITextTypeMutableObject ImutableObject, ISdmxObject parent) 
            : base(ImutableObject, parent)
        {
            this.property = property;
            if (ImutableObject.Text != null)
            {
                foreach (ITextTypeWrapperMutableObject mutable in ImutableObject.Text)
                {
                    if (ObjectUtil.ValidString(mutable.Value))
                    {
                        //NOTE SDMXSOURCE_SDMXCORE CHANGE no property field in TextTypeWrapperImpl
                        _textTypes.Add(new TextTypeWrapperImpl(mutable, this));
                        //_textTypes.add(new TextTypeWrapperImpl(mutable, "Name", this));
                    }
                }
            }
            this._textTypes = new List<ITextTypeWrapper>(_textTypes).AsReadOnly();
            Validate();
        }

        //@Override
        //NOTE SDMXSOURCE_SDMXCORE CHANGE
        public override string BeanKey => null;


        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        //@Override
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                ITextTypeObject that = (ITextTypeObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(this._textTypes, that.Text, includeFinalProperties, property, diffReport))
                {
                    returnVal = false;
                }
                return returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (!ObjectUtil.ValidCollection(_textTypes))
            {
                throw new SdmxSemmanticException("Missing text values for " + property);
            }
        }

        /// <inheritdoc/>  
        protected override ISet<ISdmxObject> GetCompositesInternal() 
        {
            return ImmutableHashSet<ISdmxObject>.Empty;
        } 

        /// <inheritdoc/>
        public IList<ITextTypeWrapper> Text => _textTypes;


        /// <inheritdoc/>
        public string TextForCurrentLanguage
        {
            get
            {
                ITextTypeWrapper wrapper = TextTypeUtil.GetDefaultLocale(_textTypes);
                if (wrapper != null)
                {
                    return wrapper.Value;
                }
                return null;
            }          
        }
    }

}