// -----------------------------------------------------------------------
// <copyright file="ComplexDataQuerySelectionImpl.cs" company="EUROSTAT">
//   Date Created : 2013-06-04
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxObjects.
// 
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    public class ComplexDataQuerySelectionImpl : IComplexDataQuerySelection
    {
        #region Fields

        string _componentId;

	    private ISet<IComplexComponentValue> _values = new HashSet<IComplexComponentValue>();
	
	    #endregion

        #region Constructors and Destructors

	    public ComplexDataQuerySelectionImpl(string componentId, IList<IComplexComponentValue> value)
        {
		    if(!ObjectUtil.ValidString(componentId)) 
            {
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConcept);
		    }
		    this._componentId = componentId;
		
		    if (value == null || value.Count == 0) 
            {
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConceptValue);
		    }
		    //check 
		    foreach (IComplexComponentValue currentValue in value) 
            {
			    _values.Add(currentValue);
		    }
	    }
	
	    public ComplexDataQuerySelectionImpl(string componentId, ISet<IComplexComponentValue> values) 
        {
		    if(!ObjectUtil.ValidString(componentId)) 
            {
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConcept);
		    }

		    this._componentId = componentId;

		    if(!ObjectUtil.ValidCollection(values)) 
            {
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionMissingConceptValue);
		    }
		    this._values = new HashSet<IComplexComponentValue>(values);
	    }

        #endregion

        #region Public Properties
    
        public string  ComponentId
        {
	        get { return _componentId; }
        }

        public IComplexComponentValue  Value
        {
	        get 
            { 
                if(_values.Count > 1) 
                {
			        throw new ArgumentException("More than one value exists for this selection");
		        }
		        return (IComplexComponentValue)_values.ToArray()[0]; 
            }
        }

        public ISet<IComplexComponentValue>  Values
        {
	        get { return _values; }
        }

        public bool  HasMultipleValues()
        {
 	        return _values.Count > 1;
        }

        #endregion

        #region Public Methods and Operators

	    public void AddValue(IComplexComponentValue value) 
        {
		    this._values.Add(value);
	    }

	    public override bool Equals(Object obj) 
        {
            var selection = obj as IComplexDataQuerySelection;
            return selection != null && this.ComponentId.Equals(selection.ComponentId) && this.Values.SetEquals(selection.Values);
        }

	    public override int GetHashCode() 
        {
		    return ToString().GetHashCode();
	    }
	
	    public override string ToString() 
        {
		    StringBuilder sb = new StringBuilder();
		    sb.Append("");
		    sb.Append(_componentId);
		    sb.Append("");
		    sb.Append(" : ");
		    string concat = "";
		    foreach(IComplexComponentValue currentValue in _values) 
            {
			    sb.Append(concat);
			    sb.Append(currentValue.Value);
			    concat = ",";
		    }
		    return sb.ToString();
	    }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
        }

        #endregion
    }
}