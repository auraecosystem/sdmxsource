// -----------------------------------------------------------------------
// <copyright file="ComplexDataQuerySelectionGroupImpl.cs" company="EUROSTAT">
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
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    public class ComplexDataQuerySelectionGroupImpl : IComplexDataQuerySelectionGroup
    {
        #region Fields

        private ISet<IComplexDataQuerySelection> _complexSelections = new HashSet<IComplexDataQuerySelection>();

	    private ISet<IComplexComponentValue> _primaryMeasureValues = new HashSet<IComplexComponentValue>();
	    
        private IDictionary<string, IComplexDataQuerySelection> _complexSelectionForConcept = new Dictionary<string, IComplexDataQuerySelection>();
	    
        private ISdmxDate _dateFrom;
	    
        private OrderedOperator _dateToOperator;
	    
        private OrderedOperator _dateFromOperator;
	    
        private ISdmxDate _dateTo;

        #endregion

        #region Constructors and Destructors
        
        public ComplexDataQuerySelectionGroupImpl(ISet<IComplexDataQuerySelection> complexSelections, 
                                                    ISdmxDate dateFrom, OrderedOperator dateFromOperator, 
                                                    ISdmxDate dateTo, OrderedOperator dateToOperator, 
                                                    ISet<IComplexComponentValue> primaryMeasureValues)
        {
		    //check if the operator to be applied on the time has not the 'NOT_EQUAL' value
		    if (dateFromOperator.Equals(OrderedOperatorEnumType.NotEqual) || dateToOperator.Equals(OrderedOperatorEnumType.NotEqual))
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);
		
		    if (complexSelections == null) 
            {
			    return;
		    }
		
		    this._dateFrom = dateFrom;
		    this._dateFromOperator = dateFromOperator;
		    this._dateTo = dateTo;
		    this._dateToOperator = dateToOperator;	
		    this._complexSelections = complexSelections;
		    this._primaryMeasureValues = primaryMeasureValues;
		
		    // Add each of the Component Selections to the selection concept map. 
		    foreach (IComplexDataQuerySelection compSel in _complexSelections) 
            {
			    if (_complexSelectionForConcept.ContainsKey(compSel.ComponentId)) 
                {
				    //TODO Does this require a exception, or can the code selections be merged?
				    throw new ArgumentException("Duplicate concept");
			    }
			    _complexSelectionForConcept.Add(compSel.ComponentId, compSel);
		    }		
	    }

        #endregion

        #region Public Properties

        public IComplexDataQuerySelection  GetSelectionsForConcept(string componentId)
        {
 	        return _complexSelectionForConcept[componentId];
        }

        public bool  HasSelectionForConcept(string componentId)
        {
 	        return _complexSelectionForConcept.ContainsKey(componentId);
        }

        public ISet<IComplexDataQuerySelection>  Selections
        {
            get { return _complexSelections; }
        }

        public ISdmxDate  DateFrom
        {
            get { return _dateFrom; }
        }

        public OrderedOperator  DateFromOperator
        {
            get { return _dateFromOperator; }
        }

        public ISdmxDate  DateTo
        {
            get { return _dateTo; }
        }

        public OrderedOperator  DateToOperator
        {
            get { return _dateToOperator; }
        }

        public ISet<IComplexComponentValue>  PrimaryMeasureValue
        {
            get { return _primaryMeasureValues; }
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
        }

        #endregion
    }
}