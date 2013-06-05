using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.Data.Query.Complex
{
    public class ComplexComponentValueImpl : IComplexComponentValue
    {
        #region Fields

        private string _value;

	    private TextSearch _textOperator;

	    private OrderedOperator _orderedOperator;

        #endregion

        #region Constructors and Destructors

	    public ComplexComponentValueImpl(string value, TextSearch textOperator, SdmxStructureEnumType componentType)
        {
		    if(componentType.Equals(SdmxStructureEnumType.Dimension) || componentType.Equals(SdmxStructureEnumType.TimeDimension)) 
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);
		
		    this._value = value;
		    if (textOperator != null)
			    this._textOperator = textOperator;
		    else
			    this._textOperator = TextSearch.GetFromEnum(TextSearchEnumType.Equal);
	    }

	    public ComplexComponentValueImpl(string value, OrderedOperator orderedOperator,  SdmxStructureEnumType componentType)
        {
		    if (componentType.Equals(SdmxStructureEnumType.TimeDimension) && orderedOperator.Equals(OrderedOperatorEnumType.NotEqual))
			    throw new SdmxSemmanticException(ExceptionCode.QuerySelectionIllegalOperator);

		    this._value =value;
		    if (orderedOperator!=null)
			    this._orderedOperator = orderedOperator;
		    else
			    this._orderedOperator = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal);
	    }

        #endregion

	    #region Public Properties

        public string  Value
        {
	        get 
            { 
                return _value;
            }
        }

        public TextSearch  TextSearchOperator
        {
	        get 
            { 
                return _textOperator; 
            }
        }

        public OrderedOperator  OrderedOperator
        {
	        get 
            { 
                return _orderedOperator;
            }
        }

        #endregion

        #region Public Methods and Operators
        
        public bool Equals(Object obj)
        {
            if (obj.GetType() == typeof(IComplexComponentValue)
                    && ((IComplexComponentValue)obj).Value.Equals(this._value)
                    && ((IComplexComponentValue)obj).OrderedOperator.Equals(this._orderedOperator)
                    && ((IComplexComponentValue)obj).TextSearchOperator.Equals(this._textOperator))
            {
                return true;
            }
            else
            {
                return false;
            }
	    }

	    public int GetHashCode() 
        {
		    return ToString().GetHashCode();
	    }

	    public string ToString() 
        {
		    StringBuilder sb = new StringBuilder();
		    sb.Append("Operator");
		    sb.Append(" : ");
		    if (_textOperator != null)
			    sb.Append(_textOperator.ToString());
		    if (_orderedOperator != null)
			    sb.Append(_orderedOperator.ToString());
		    sb.Append("applied upon ");
		    sb.Append(_value);
		    return sb.ToString();
        }

        #endregion
    }
}