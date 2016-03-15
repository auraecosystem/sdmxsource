// -----------------------------------------------------------------------
// <copyright file="FsmXObjects.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of XObjects.
//     XObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     XObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with XObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

 //Defines interfaces involving FSM executions

namespace Xml.Schema.Linq
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public partial class XTypedElement
    {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private int currentState;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        internal FSM ValidationStates
        {
            get
            {
                IXMetaData metaData = this;
                Debug.Assert(metaData != null);
                return metaData.GetValidationStates();
            }
        }

        FSM IXMetaData.GetValidationStates()
        {
            return null;
        }

        internal XElement ExecuteFSM(
            IEnumerator<XElement> enumerator, 
            XName requestingXName, 
            WildCard requestingWildCard)
        {
            XElement currElem = null;
            WildCard matchingWildCard = null;
            XName matchingName = null;

            while (enumerator.MoveNext())
            {
                currElem = enumerator.Current;
                currentState = FsmMakeTransition(currentState, currElem.Name, out matchingName, out matchingWildCard);

                if (currentState != FSM.InvalidState)
                {
                    if ((requestingXName != null) && (matchingName != null))
                    {
                        if (requestingXName.Equals(currElem.Name))
                        {
                            return currElem;
                        }
                    }
                    else if ((requestingWildCard != null) && (matchingWildCard != null))
                    {
                        // requesting for ANY
                        if (requestingWildCard.Allows(currElem.Name))
                        {
                            // Make sure current element is allowed by requesting ANY property
                            return currElem;
                        }
                    }
                }
                else
                {
                    // Get stuck. No recovery attempt is provided for now.
                    return null;
                }
            }

            // No matching elements/wildcards are found
            return null;
        }

        internal XElement ExecuteFSMSubGroup(IEnumerator<XElement> enumerator, XName[] namesInList)
        {
            Debug.Assert(namesInList != null);

            XElement currElem = null;
            WildCard matchingWildCard = null;
            XName matchingName = null;

            while (enumerator.MoveNext())
            {
                currElem = enumerator.Current;
                currentState = FsmMakeTransition(currentState, currElem.Name, out matchingName, out matchingWildCard);

                if (currentState != FSM.InvalidState)
                {
                    if (matchingName != null)
                    {
                        for (int i = 0; i < namesInList.Length; i++)
                        {
                            if (namesInList.GetValue(i).Equals(currElem.Name))
                            {
                                return currElem;
                            }
                        }
                    }
                }
                else
                {
                    // Get stuck. No recovery attempt is provided for now.
                    return null;
                }
            }

            // No matching elements/wildcards are found
            return null;
        }

        internal int FsmMakeTransition(
            int prevState, 
            XName inputSymbol, 
            out XName matchingName, 
            out WildCard matchingWildCard)
        {
            Transitions currTrans = ValidationStates.Trans[prevState];
            return currTrans.GetNextState(inputSymbol, out matchingName, out matchingWildCard);
        }

        internal void StartFsm()
        {
            if (this.ValidationStates != null)
            {
                currentState = ValidationStates.Start;
            }
        }

        protected IEnumerable<XElement> GetWildCards(WildCard requestingWildCard)
        {
            IEnumerator<XElement> enumerator = this.GetUntyped().Elements().GetEnumerator();
            XElement elem = null;
            StartFsm();

            do
            {
                elem = ExecuteFSM(enumerator, null, requestingWildCard);
                if (elem != null)
                {
                    yield return elem;
                }
                else
                {
                    yield break;
                }
            }
            while (elem != null);
        }

        private void FSMSetElement(XName name, object value, bool addToExisting, XmlSchemaDatatype datatype)
        {
            XElement parentElement = this.GetUntyped();
            CheckXsiNil(parentElement);
            if (value == null)
            {
                // Delete existing node
                DeleteChild(name);
            }
            else if (datatype != null)
            {
                // Simple typed element
                XElement pos = this.GetElement(name); // Find out the matching element
                if (pos == null)
                {
                    // happens for incomplete content, or choice
                    parentElement.Add(new XElement(name, XTypedServices.GetXmlString(value, datatype, parentElement)));
                }
                else if (addToExisting)
                {
                    pos.AddAfterSelf(new XElement(name, XTypedServices.GetXmlString(value, datatype, pos)));
                }
                else
                {
                    // Update value in place
                    pos.Value = XTypedServices.GetXmlString(value, datatype, pos);
                }
            }
            else
            {
                // Setting XTypedElement
                XTypedElement xObj = value as XTypedElement;
                XElement newElement = XTypedServices.GetXElement(xObj, name);
                XElement pos = this.GetElement(name); // Find the matching element
                if (pos == null)
                {
                    // happens for incomplete content, or choice
                    parentElement.Add(newElement);
                }
                else
                {
                    pos.AddAfterSelf(newElement);
                    if (!addToExisting)
                    {
                        pos.Remove();
                    }
                }
            }
        }
    }
}