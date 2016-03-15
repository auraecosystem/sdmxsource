// -----------------------------------------------------------------------
// <copyright file="XObjectsQueryExtension.cs" company="EUROSTAT">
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
namespace Xml.Schema.Linq
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Xml.Linq;

    public partial class XTypedElement
    {
        IEnumerable<T> IXTyped.Ancestors<T>()
        {
            XTypedElement parent = getTypedParent();
            while (parent != null)
            {
                T parentT = parent as T;
                if (parentT != null)
                {
                    yield return parentT;
                }

                parent = parent.getTypedParent();
            }
        }

        // XML Query axes
        IEnumerable<T> IXTyped.Descendants<T>()
        {
            XTypedElement currentObject = this;
            Type lookupType = typeof(T);

            // Metadata
            IXMetaData schemaMetaData = currentObject;
            Dictionary<XName, Type> localElementsDict = null;
            ILinqToXsdTypeManager typeManager = schemaMetaData.TypeManager;
            Dictionary<XName, Type> typeDictionary = typeManager.GlobalTypeDictionary;

            // FSM
            XName matchingName = null;
            WildCard matchingWildCard = null;
            int currentState = FSM.InvalidState;

            XElement parentElement = null;
            Stack<XTypedElement> elementStack = new Stack<XTypedElement>();

            while (true)
            {
                schemaMetaData = currentObject;
                FSM fsm = currentObject.ValidationStates;
                if (fsm != null)
                {
                    StartFsm();
                    currentState = fsm.Start;
                }

                Debug.Assert(schemaMetaData != null);
                localElementsDict = schemaMetaData.LocalElementsDictionary;
                parentElement = currentObject.Untyped;

                matchingName = null;
                matchingWildCard = null;

                XTypedElement childObject = null;
                bool validContent = true;

                foreach (XElement childElement in parentElement.Elements())
                {
                    bool isTypeT = IsAnnoatedElemTypeOf<T>(childElement, out childObject);

                    if (fsm != null)
                    {
                        // Always execute FSM no matter whether we find an element of type T
                        currentState = FsmMakeTransition(
                            currentState, 
                            childElement.Name, 
                            out matchingName, 
                            out matchingWildCard);
                        if (currentState == FSM.InvalidState)
                        {
                            validContent = false;
                            break;
                        }
                    }

                    if (!isTypeT)
                    {
                        // check dictionary
                        if (fsm != null && matchingWildCard != null)
                        {
                            childObject = XTypedServices.ToXTypedElement(childElement, typeManager); // Auto-typing
                        }
                        else
                        {
                            childObject = TypeChildElement(childElement, localElementsDict, typeManager);
                        }

                        if (childObject != null)
                        {
                            Type runtimeType = childObject.GetType();
                            if (lookupType.IsAssignableFrom(runtimeType))
                            {
                                isTypeT = true;
                            }
                            else
                            {
                                // Check content type
                                Type contentType = null;
                                if (typeManager.RootContentTypeMapping.TryGetValue(runtimeType, out contentType)
                                    && lookupType.IsAssignableFrom(contentType))
                                {
                                    childObject = GetContentType(childObject);
                                    isTypeT = true;
                                }
                            }
                        }
                    }

                    if (isTypeT)
                    {
                        yield return (T)childObject;
                    }

                    if (childObject != null)
                    {
                        elementStack.Push(childObject);
                    }
                }

                if (validContent && elementStack.Count > 0)
                {
                    currentObject = elementStack.Pop();
                }
                else
                {
                    break;
                }
            }
        }

        IEnumerable<T> IXTyped.SelfAndAncestors<T>()
        {
            T thisT = this as T;
            if (thisT != null)
            {
                yield return thisT;
            }

            foreach (T ancestor in Query.Ancestors<T>())
            {
                yield return ancestor;
            }
        }

        IEnumerable<T> IXTyped.SelfAndDescendants<T>()
        {
            T thisT = this as T;
            if (thisT != null)
            {
                yield return thisT;
            }

            foreach (T descendant in Query.Descendants<T>())
            {
                yield return descendant;
            }
        }

        private XTypedElement GetContentType(XTypedElement clrRootObject)
        {
            IXMetaData childMetaData = clrRootObject;
            Debug.Assert(childMetaData.TypeOrigin == SchemaOrigin.Element);
            XTypedElement content = childMetaData.Content;
            return content;
        }

        private XTypedElement getTypedParent()
        {
            XElement parentElement = this.Untyped.Parent;
            if (parentElement != null)
            {
                XTypedElementAnnotation annotation = parentElement.Annotation<XTypedElementAnnotation>();
                if (annotation != null)
                {
                    return annotation.typedElement;
                }
            }

            return null;
        }

        private bool IsAnnoatedElemTypeOf<T>(XElement element, out XTypedElement childTypedElement)
            where T : XTypedElement
        {
            childTypedElement = null;
            T typedChild = XTypedServices.GetAnnotation<T>(element);
            if (typedChild != null)
            {
                childTypedElement = typedChild;
                return true;
            }

            return false;
        }

        private XTypedElement TypeChildElement(
            XElement element, 
            Dictionary<XName, Type> localElementsDict, 
            ILinqToXsdTypeManager typeManager)
        {
            Type clrType = null;
            XTypedElement childTypedElement = null;
            if (localElementsDict.TryGetValue(element.Name, out clrType))
            {
                Type contentType = null;
                if (typeManager.RootContentTypeMapping.TryGetValue(clrType, out contentType))
                {
                    childTypedElement = XTypedServices.ToXTypedElement(element, typeManager, clrType, contentType);
                }
                else if (typeof(XTypedElement).IsAssignableFrom(clrType))
                {
                    // It can also be simple types
                    childTypedElement = XTypedServices.ToXTypedElement(element, typeManager, clrType);
                }
            }
            else
            {
                // Type not found, fall-back to auto-typing
                childTypedElement = XTypedServices.ToXTypedElement(element, typeManager);
            }

            return childTypedElement;
        }
    }
}