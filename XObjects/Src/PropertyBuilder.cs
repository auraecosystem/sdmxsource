// -----------------------------------------------------------------------
// <copyright file="PropertyBuilder.cs" company="EUROSTAT">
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
namespace Xml.Schema.Linq.CodeGen
{
    using System;
    using System.CodeDom;
    using System.Collections.Generic;

    internal abstract class TypePropertyBuilder
    {
        protected CodeTypeDeclaration decl;

        protected CodeTypeDeclItems declItems;

        public TypePropertyBuilder(CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
        {
            this.decl = decl;
            this.declItems = declItems;
        }

        public virtual bool IsRepeating
        {
            get
            {
                return false;
            }
        }

        public static TypePropertyBuilder Create(
            GroupingInfo groupingInfo, 
            CodeTypeDeclaration decl, 
            CodeTypeDeclItems declItems)
        {
            switch (groupingInfo.ContentModelType)
            {
                case ContentModelType.None:
                case ContentModelType.All:
                    return new DefaultPropertyBuilder(decl, declItems);

                case ContentModelType.Sequence:
                    if (groupingInfo.IsComplex)
                    {
                        return new DefaultPropertyBuilder(decl, declItems);
                    }

                    return new SequencePropertyBuilder(groupingInfo, decl, declItems);

                case ContentModelType.Choice:
                    if (groupingInfo.IsComplex)
                    {
                        return new DefaultPropertyBuilder(decl, declItems);
                    }

                    return new ChoicePropertyBuilder(groupingInfo, decl, declItems);

                default:
                    throw new InvalidOperationException();
            }
        }

        public static TypePropertyBuilder Create(CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
        {
            return new DefaultPropertyBuilder(decl, declItems);
        }

        public virtual void EndCodeGen()
        {
            // Do Nothing
        }

        public virtual void GenerateCode(ClrBasePropertyInfo property, List<ClrAnnotation> annotations)
        {
            property.AddToType(decl, annotations);
        }

        public virtual void StartCodeGen()
        {
        }
    }

    internal abstract class ContentModelPropertyBuilder : TypePropertyBuilder
    {
        protected CodeObjectCreateExpression contentModelExpression;

        protected GroupingInfo grouping;

        public ContentModelPropertyBuilder(GroupingInfo grouping, CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
            : base(decl, declItems)
        {
            this.grouping = grouping; // The grouping the contentmodelbuilder works on
        }

        public abstract CodeObjectCreateExpression CreateContentModelExpression();

        public override void GenerateCode(ClrBasePropertyInfo property, List<ClrAnnotation> annotations)
        {
            GenerateConstructorCode(property);
            property.AddToType(decl, annotations);
            if (!declItems.hasElementWildCards)
            {
                property.AddToContentModel(contentModelExpression);
            }
        }

        public virtual void GenerateConstructorCode(ClrBasePropertyInfo property)
        {
            // Do nothing for sequences and all
        }

        public override void StartCodeGen()
        {
            AddToContentModel();
        }

        private void AddToContentModel()
        {
            contentModelExpression = CreateContentModelExpression();
            CodeObjectCreateExpression typeContentModelExp = declItems.contentModelExpression;
            if (typeContentModelExp == null)
            {
                declItems.contentModelExpression = contentModelExpression;
            }
            else
            {
                typeContentModelExp.Parameters.Add(contentModelExpression);
            }
        }
    }

    internal class SequencePropertyBuilder : ContentModelPropertyBuilder
    {
        public SequencePropertyBuilder(GroupingInfo grouping, CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
            : base(grouping, decl, declItems)
        {
        }

        public override CodeObjectCreateExpression CreateContentModelExpression()
        {
            return new CodeObjectCreateExpression(new CodeTypeReference(Constants.SequenceContentModelEntity));
        }
    }

    internal class ChoicePropertyBuilder : ContentModelPropertyBuilder
    {
        private List<CodeConstructor> choiceConstructors;

        private readonly bool flatChoice; // No nested groups, no child groups and not repeating

        private bool hasDuplicateType;

        private readonly Dictionary<string, ClrBasePropertyInfo> propertyTypeNameTable;

        public ChoicePropertyBuilder(GroupingInfo grouping, CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
            : base(grouping, decl, declItems)
        {
            flatChoice = !grouping.IsNested && !grouping.IsRepeating && !grouping.HasChildGroups;
            hasDuplicateType = false;
            if (flatChoice)
            {
                propertyTypeNameTable = new Dictionary<string, ClrBasePropertyInfo>();
            }
        }

        public override CodeObjectCreateExpression CreateContentModelExpression()
        {
            return new CodeObjectCreateExpression(new CodeTypeReference(Constants.ChoiceContentModelEntity));
        }

        public override void EndCodeGen()
        {
            if (choiceConstructors != null && !hasDuplicateType)
            {
                foreach (CodeConstructor choiceConst in choiceConstructors)
                {
                    decl.Members.Add(choiceConst);
                }
            }
        }

        public override void GenerateConstructorCode(ClrBasePropertyInfo property)
        {
            if (flatChoice && !hasDuplicateType && property.ContentType != ContentType.WildCardProperty)
            {
                ClrBasePropertyInfo prevProperty = null;
                string propertyReturnType = property.ClrTypeName;
                if (propertyTypeNameTable.TryGetValue(propertyReturnType, out prevProperty))
                {
                    hasDuplicateType = true;
                    return;
                }

                this.propertyTypeNameTable.Add(propertyReturnType, property);
                if (choiceConstructors == null)
                {
                    choiceConstructors = new List<CodeConstructor>();
                }

                CodeConstructor choiceConstructor = CodeDomHelper.CreateConstructor(MemberAttributes.Public);
                property.AddToConstructor(choiceConstructor);
                choiceConstructors.Add(choiceConstructor);
            }
        }
    }

    internal class DefaultPropertyBuilder : TypePropertyBuilder
    {
        internal DefaultPropertyBuilder(CodeTypeDeclaration decl, CodeTypeDeclItems declItems)
            : base(decl, declItems)
        {
        }
    }
}