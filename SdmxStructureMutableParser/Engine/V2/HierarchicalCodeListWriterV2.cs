// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodeListWriterV2.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureMutableParser.
//     SdmxStructureMutableParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureMutableParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureMutableParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

using Estat.Sri.SdmxParseBase.Model;
using Estat.Sri.SdmxXmlConstants;

using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;

namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    /// <summary>
    ///     The hierarchical code list writer v 2.
    /// </summary>
    internal class HierarchicalCodeListWriterV2 : StructureWriterBaseV2, IMutableWriter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="HierarchicalCodeListWriterV2" /> class.
        /// </summary>
        /// <param name="writer">
        ///     The writer.
        /// </param>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        public HierarchicalCodeListWriterV2(XmlWriter writer, SdmxNamespaces namespaces)
            : base(writer, namespaces)
        {
        }

        /// <summary>
        ///     Write.the specified <paramref name="structure" />
        /// </summary>
        /// <param name="structure">
        ///     The structure.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="structure"/> is <see langword="null" />.</exception>
        public void Write(IMutableObjects structure)
        {
            if (structure == null)
            {
                throw new ArgumentNullException("structure");
            }

            WriteHierarchicalCodeLists(structure.HierarchicalCodelists);
        }

        /// <summary>
        ///     Traverse the HCL CodeRef hierarchy tree and write each CodeRef starting from
        ///     the given ICodeRefMutableObject object.
        /// </summary>
        /// <param name="item">
        ///     The root ICategoryMutableObject object
        /// </param>
        private void TraverseCodeRefTree(ICodeRefMutableObject item)
        {
            var parents = new Stack<ICodeRefMutableObject>();
            var open = new Dictionary<ICodeRefMutableObject, Queue<ICodeRefMutableObject>>();
            WriteCodeRef(item);

            parents.Push(item);
            open.Add(item, new Queue<ICodeRefMutableObject>(item.CodeRefs));
            while (parents.Count > 0)
            {
                ICodeRefMutableObject parent = parents.Peek();
                Queue<ICodeRefMutableObject> remainingCodeRef = open[parent];
                while (remainingCodeRef.Count > 0)
                {
                    ICodeRefMutableObject current = remainingCodeRef.Dequeue();
                    WriteCodeRef(current);
                    parents.Push(current);
                    remainingCodeRef = new Queue<ICodeRefMutableObject>(current.CodeRefs);
                    open.Add(current, remainingCodeRef);

                    // parent = parents.Peek();
                }

                parent = parents.Pop();
                WriteCodeRefTrailingElements(parent);
                WriteEndElement();
            }
        }

        /// <summary>
        ///     The write codelist ref.
        /// </summary>
        /// <param name="codelistRef">
        ///     The codelist ref.
        /// </param>
        private void WriteCodelistRef(ICodelistRefMutableObject codelistRef)
        {
            WriteStartElement(DefaultNS, ElementNameTable.CodelistRef);
            TryToWriteElement(DefaultNS, ElementNameTable.URN, codelistRef.CodelistReference.MaintainableUrn);
            TryToWriteElement(
                DefaultNS, 
                ElementNameTable.AgencyID, 
                codelistRef.CodelistReference.MaintainableReference.AgencyId);
            TryToWriteElement(
                DefaultNS, 
                ElementNameTable.CodelistID, 
                codelistRef.CodelistReference.MaintainableReference.MaintainableId);
            TryToWriteElement(
                DefaultNS, 
                ElementNameTable.Version, 
                codelistRef.CodelistReference.MaintainableReference.Version);
            TryToWriteElement(DefaultNS, ElementNameTable.Alias, codelistRef.Alias);
            WriteEndElement();
        }

        /// <summary>
        ///     The write code ref.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        private void WriteCodeRef(ICodeRefMutableObject codeRef)
        {
            WriteStartElement(DefaultNS, ElementNameTable.CodeRef);

            // this.TryToWriteElement(this.DefaultNS, ElementNameTable.URN, codeRef.Urn);
            TryToWriteElement(DefaultNS, ElementNameTable.CodelistAliasRef, codeRef.CodelistAliasRef);
            TryToWriteElement(DefaultNS, ElementNameTable.CodeID, codeRef.Id);
        }

        /// <summary>
        ///     The write code ref trailing elements.
        /// </summary>
        /// <param name="codeRef">
        ///     The code ref.
        /// </param>
        private void WriteCodeRefTrailingElements(ICodeRefMutableObject codeRef)
        {
            var level = string.IsNullOrEmpty(codeRef.LevelReference) ? null : codeRef.LevelReference.Split('.').Last();
            TryToWriteElement(DefaultNS, ElementNameTable.LevelRef, level);
            TryToWriteElement(DefaultNS, ElementNameTable.NodeAliasID, codeRef.CodeId);

            ////TryToWriteElement(this.DefaultNS, ElementNameTable.Version, codeRef.Version);
            TryToWriteElement(DefaultNS, ElementNameTable.ValidFrom, codeRef.ValidFrom);
            TryToWriteElement(DefaultNS, ElementNameTable.ValidTo, codeRef.ValidTo);
        }

        /// <summary>
        ///     Write the codelists inside the <paramref name="hierarchicalCodelists"/>
        /// </summary>
        /// <param name="hierarchicalCodelists">
        ///     The collection of <c>Hierarchical Codelists</c>
        /// </param>
        private void WriteHierarchicalCodeLists(IEnumerable<IHierarchicalCodelistMutableObject> hierarchicalCodelists)
        {
            WriteStartElement(RootNamespace, ElementNameTable.HierarchicalCodelists);
            foreach (IHierarchicalCodelistMutableObject hcl in hierarchicalCodelists)
            {
                WriteMaintainableArtefact(ElementNameTable.HierarchicalCodelist, hcl);
                foreach (ICodelistRefMutableObject codelistRef in hcl.CodelistRef)
                {
                    WriteCodelistRef(codelistRef);
                }

                foreach (IHierarchyMutableObject hierachy in hcl.Hierarchies)
                {
                    WriteHierarchy(hierachy);
                }

                WriteAnnotations(ElementNameTable.Annotations, hcl.Annotations);
                WriteEndElement();
            }

            WriteEndElement();
        }

        /// <summary>
        ///     Writes the hierarchy.
        /// </summary>
        /// <param name="hierarchy">
        ///     The hierarchy.
        /// </param>
        private void WriteHierarchy(IHierarchyMutableObject hierarchy)
        {
            WriteStartElement(DefaultNS, ElementNameTable.Hierarchy);
            WriteIdentifiableArtefactAttributes(hierarchy);

            ////TryWriteAttribute(AttributeNameTable.version, hierarchy.Version);
            ////TryWriteAttribute(AttributeNameTable.validFrom, hierarchy.ValidFrom);
            ////TryWriteAttribute(AttributeNameTable.validTo, hierarchy.ValidTo);
            ////TryWriteAttribute(AttributeNameTable.isFinal, hierarchy.FinalStructure);
            WriteIdentifiableArtefactContent(hierarchy);
            foreach (ICodeRefMutableObject codeRef in hierarchy.HierarchicalCodeObjects)
            {
                TraverseCodeRefTree(codeRef);
            }

            ILevelMutableObject current = hierarchy.ChildLevel;
            int order = 1;
            while (current != null)
            {
                WriteLevel(current, order++);
                current = current.ChildLevel;
            }

            WriteAnnotations(ElementNameTable.Annotations, hierarchy.Annotations);
            WriteEndElement();
        }

        /// <summary>
        ///     The write level.
        /// </summary>
        /// <param name="level">
        ///     The level.
        /// </param>
        /// <param name="order">
        ///     The level order
        /// </param>
        private void WriteLevel(ILevelMutableObject level, int order)
        {
            WriteStartElement(DefaultNS, ElementNameTable.Level);
            WriteIdentifiableArtefactAttributes(level);
            WriteIdentifiableArtefactContent(level);
            WriteElement(DefaultNS, ElementNameTable.Order, order);
            if (level.CodingFormat != null)
            {
                WriteTextFormat(ElementNameTable.CodingType, level.CodingFormat);
            }

            WriteAnnotations(ElementNameTable.Annotations, level.Annotations);
            WriteEndElement();
        }
    }
}