// -----------------------------------------------------------------------
// <copyright file="ContentModel.cs" company="EUROSTAT">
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
    using System.Xml.Schema;

    public abstract class ContentModelEntity
    {
        public static readonly ContentModelEntity Default = new OrderUnawareContentModelEntity();

        public virtual void AddElementToParent(
            XName name, 
            object value, 
            XElement parentElement, 
            bool addToExisting, 
            XmlSchemaDatatype datatype)
        {
            Debug.Assert(value != null);
            if (addToExisting)
            {
                parentElement.Add(GetNewElement(name, value, datatype, parentElement));
            }
            else
            {
                XElement existingElement = parentElement.Element(name);
                if (existingElement == null)
                {
                    parentElement.Add(GetNewElement(name, value, datatype, parentElement));
                }
                else if (datatype != null)
                {
                    // Update simple type value
                    existingElement.Value = XTypedServices.GetXmlString(value, datatype, existingElement);
                }
                else
                {
                    existingElement.AddBeforeSelf(XTypedServices.GetXElement(value as XTypedElement, name));
                    existingElement.Remove();
                }
            }
        }

        private XElement GetNewElement(XName name, object value, XmlSchemaDatatype datatype, XElement parentElement)
        {
            XElement newElement = null;
            if (datatype != null)
            {
                string stringValue = XTypedServices.GetXmlString(value, datatype, parentElement);
                newElement = new XElement(name, stringValue);
            }
            else
            {
                newElement = XTypedServices.GetXElement(value as XTypedElement, name);
            }

            return newElement;
        }
    }

    public class OrderUnawareContentModelEntity : ContentModelEntity
    {
    }

    public class NamedContentModelEntity : ContentModelEntity
    {
        internal XName name;

        private int elementPosition = -1;

        private SchemaAwareContentModelEntity parentContentModel;

        public NamedContentModelEntity(XName name)
        {
            this.name = name;
        }

        internal int ElementPosition
        {
            get
            {
                return elementPosition;
            }

            set
            {
                elementPosition = value;
            }
        }

        internal XName Name
        {
            get
            {
                return name;
            }
        }

        internal SchemaAwareContentModelEntity ParentContentModel
        {
            get
            {
                return this.parentContentModel;
            }

            set
            {
                this.parentContentModel = value;
            }
        }

        public override void AddElementToParent(
            XName name, 
            object value, 
            XElement parentElement, 
            bool addToExisting, 
            XmlSchemaDatatype datatype)
        {
            throw new InvalidOperationException();
        }
    }

    public class SubstitutedContentModelEntity : NamedContentModelEntity
    {
        private readonly XName[] members;

        public SubstitutedContentModelEntity(params XName[] names)
            : base(names[names.Length - 1])
        {
            // this.name = names[names.Length -1]; //The last one is the name of the head element
            this.members = names;
        }

        internal XName[] Members
        {
            get
            {
                return members;
            }
        }
    }

    public abstract class SchemaAwareContentModelEntity : ContentModelEntity
    {
        internal Dictionary<XName, NamedContentModelEntity> elementPositions;

        private readonly int last;

        protected SchemaAwareContentModelEntity(params ContentModelEntity[] items)
        {
            elementPositions = new Dictionary<XName, NamedContentModelEntity>();

            foreach (ContentModelEntity cmEntity in items)
            {
                NamedContentModelEntity named = cmEntity as NamedContentModelEntity;
                if (named != null)
                {
                    if (!elementPositions.ContainsKey(named.Name))
                    {
                        // Pick the first position for a repeating name
                        named.ElementPosition = last++;
                        named.ParentContentModel = this;
                        elementPositions.Add(named.Name, named);

                        // Add subst members to the same position as head if this a substitution head
                        CheckSubstitutionGroup(named);
                    }
                }
                else
                {
                    // cmEntity is choice or sequence
                    SchemaAwareContentModelEntity scmEntity = cmEntity as SchemaAwareContentModelEntity;
                    Debug.Assert(scmEntity != null);
                    foreach (NamedContentModelEntity childEntity in scmEntity.ElementPositions.Values)
                    {
                        if (!elementPositions.ContainsKey(childEntity.Name))
                        {
                            childEntity.ElementPosition = last++; // Update position w.r.t parent
                            elementPositions.Add(childEntity.Name, childEntity);
                        }
                    }
                }
            }
        }

        internal virtual ContentModelType ContentModelType
        {
            get
            {
                return ContentModelType.None;
            }
        }

        internal Dictionary<XName, NamedContentModelEntity> ElementPositions
        {
            get
            {
                if (elementPositions == null)
                {
                    elementPositions = new Dictionary<XName, NamedContentModelEntity>();
                }

                return elementPositions;
            }
        }

        public override void AddElementToParent(
            XName name, 
            object value, 
            XElement parentElement, 
            bool addToExisting, 
            XmlSchemaDatatype datatype)
        {
            Debug.Assert(value != null);
            if (datatype != null)
            {
                AddValueInPosition(name, parentElement, addToExisting, value, datatype);
            }
            else
            {
                AddElementInPosition(name, parentElement, addToExisting, value as XTypedElement);
            }
        }

        internal void AddElementInPosition(XName name, XElement parentElement, bool addToExisting, XTypedElement xObj)
        {
            NamedContentModelEntity namedEntity = GetNamedEntity(name);
            if (namedEntity == null)
            {
                // See http://linqtoxsd.codeplex.com/WorkItem/View.aspx?WorkItemId=3542
                throw new LinqToXsdException(
                    "Name does not belong in content model. Cannot set value for child " + name.LocalName);
            }

            EditAction editAction = EditAction.None;
            XElement elementMarker = FindElementPosition(namedEntity, parentElement, addToExisting, out editAction);

            XElement newElement = XTypedServices.GetXElement(xObj, name);
            Debug.Assert(xObj != null);

            switch (editAction)
            {
                case EditAction.Append:
                    parentElement.Add(newElement);
                    break;

                case EditAction.Update:
                    elementMarker.AddBeforeSelf(newElement);
                    elementMarker.Remove();
                    break;

                case EditAction.AddBefore:
                    elementMarker.AddBeforeSelf(newElement);
                    break;
            }
        }

        internal void AddValueInPosition(
            XName name, 
            XElement parentElement, 
            bool addToExisting, 
            object value, 
            XmlSchemaDatatype datatype)
        {
            NamedContentModelEntity namedEntity = GetNamedEntity(name);
            if (namedEntity == null)
            {
                throw new LinqToXsdException(
                    "Name does not belong in content model. Cannot set value for child " + namedEntity.Name);
            }

            EditAction editAction = EditAction.None;
            XElement elementMarker = FindElementPosition(namedEntity, parentElement, addToExisting, out editAction);
            Debug.Assert(datatype != null); // Simple typed value add or set

            switch (editAction)
            {
                case EditAction.Append:
                    parentElement.Add(new XElement(name, XTypedServices.GetXmlString(value, datatype, parentElement)));
                    break;

                case EditAction.Update:
                    Debug.Assert(elementMarker != null);
                    elementMarker.Value = XTypedServices.GetXmlString(value, datatype, elementMarker);
                    break;

                case EditAction.AddBefore:
                    Debug.Assert(elementMarker != null);
                    elementMarker.AddBeforeSelf(
                        new XElement(name, XTypedServices.GetXmlString(value, datatype, elementMarker)));
                    break;

                default:
                    throw new InvalidOperationException();
            }
        }

        internal XElement FindElementPosition(
            NamedContentModelEntity namedEntity, 
            XElement parentElement, 
            bool addToExisting, 
            out EditAction editAction)
        {
            Debug.Assert(namedEntity != null);
            editAction = EditAction.None;
            int newElementPos = namedEntity.ElementPosition;
            XElement lastElement = GetLastElement(parentElement);
            if (lastElement != null)
            {
                // Optimization to check last first
                int lastElementPos = GetNamedEntity(lastElement.Name).ElementPosition;
                if (newElementPos == lastElementPos)
                {
                    if (addToExisting)
                    {
                        editAction = EditAction.Append;
                    }
                    else
                    {
                        editAction = EditAction.Update;
                    }

                    return lastElement;
                }

                if (newElementPos > lastElementPos)
                {
                    // We need to add the new element at the end
                    editAction = EditAction.Append;
                    return lastElement;
                }
            }

            int instanceElementPos = -1;
            XElement instanceElem = null;
            IEnumerator<XElement> enumerator = parentElement.Elements().GetEnumerator();

            while (enumerator.MoveNext())
            {
                instanceElem = enumerator.Current;
                instanceElementPos = GetElementPosition(instanceElem.Name);
                if (instanceElementPos == newElementPos)
                {
                    if (!addToExisting)
                    {
                        // Matching element found for update
                        editAction = EditAction.Update;
                        return instanceElem;
                    }
                }
                else if (instanceElementPos > newElementPos)
                {
                    // Found first element greater than new position
                    editAction = EditAction.AddBefore;
                    return instanceElem;
                }
            }

            // Either its the first element being added or Scanned the whole list, end of list reached         
            editAction = EditAction.Append;
            return instanceElem;
        }

        internal int GetElementPosition(XName name)
        {
            NamedContentModelEntity named = GetNamedEntity(name);
            if (named != null)
            {
                return named.ElementPosition;
            }

            return -1;
        }

        internal NamedContentModelEntity GetNamedEntity(XName name)
        {
            NamedContentModelEntity namedEntity = null;
            elementPositions.TryGetValue(name, out namedEntity);
            return namedEntity;
        }

        private void CheckSubstitutionGroup(NamedContentModelEntity named)
        {
            SubstitutedContentModelEntity substEntity = named as SubstitutedContentModelEntity;
            if (substEntity != null)
            {
                foreach (XName name in substEntity.Members)
                {
                    // Add Subst members to the lookup table
                    if (!elementPositions.ContainsKey(name))
                    {
                        elementPositions.Add(name, named);
                    }
                }
            }
        }

        private XElement GetLastElement(XElement parentElement)
        {
            XNode lastNode = parentElement.LastNode;
            XElement lastElement = lastNode as XElement;
            return lastElement;
        }
    }

    public class SequenceContentModelEntity : SchemaAwareContentModelEntity
    {
        public SequenceContentModelEntity(params ContentModelEntity[] items)
            : base(items)
        {
        }

        internal override ContentModelType ContentModelType
        {
            get
            {
                return ContentModelType.Sequence;
            }
        }
    }

    public class ChoiceContentModelEntity : SchemaAwareContentModelEntity
    {
        public ChoiceContentModelEntity(params ContentModelEntity[] items)
            : base(items)
        {
        }

        internal override ContentModelType ContentModelType
        {
            get
            {
                return ContentModelType.Choice;
            }
        }

        public override void AddElementToParent(
            XName name, 
            object value, 
            XElement parentElement, 
            bool addToExisting, 
            XmlSchemaDatatype datatype)
        {
            base.AddElementToParent(name, value, parentElement, addToExisting, datatype);
            CheckChoiceBranches(name, parentElement);
        }

        private void CheckChoiceBranches(XName currentBranch, XElement parentElement)
        {
            List<XElement> elementsToRemove = new List<XElement>();
            NamedContentModelEntity otherBranch = null;
            foreach (XElement instanceElement in parentElement.Elements())
            {
                if (instanceElement.Name == currentBranch)
                {
                    // This is the element we set just now
                    continue;
                }

                otherBranch = GetNamedEntity(instanceElement.Name);
                if (otherBranch != null)
                {
                    // It is a branch of choice
                    Debug.Assert(otherBranch.ParentContentModel == this);

                        // Currently this should be invoked only for flat choices
                    elementsToRemove.Add(instanceElement);
                }
            }

            foreach (XElement elementToRemove in elementsToRemove)
            {
                elementToRemove.Remove();
            }
        }
    }
}