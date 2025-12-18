//Copyright (c) Microsoft Corporation.  All rights reserved.

using System;
using System.Xml.Schema;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.CodeDom;
using System.Globalization;

namespace Xml.Schema.Linq.CodeGen {
    internal class XCodeTypeReference : CodeTypeReference
    {
        public string fullTypeName;
        public XCodeTypeReference(string typeName) : base(typeName)
        {
        }
        public XCodeTypeReference(string typeName, params CodeTypeReference[] typeArguments) : base(typeName, typeArguments)
        {
        }

     }

    internal abstract class ClrBasePropertyInfo : ContentInfo {
        protected string propertyName;
        protected string schemaName;
        protected string propertyNs;

        protected bool hasSet;
        protected XCodeTypeReference returnType;
        protected bool isVirtual;
        protected bool isOverride;

        //Intellisense type information
        protected List<ClrAnnotation> annotations;
                       
        public ClrBasePropertyInfo() {
            IsVirtual = false;
            isOverride = false;
            returnType = null;
            annotations = new List<ClrAnnotation>();
        }

        internal string PropertyName {
            get {
                return propertyName;
            }
            set {
                propertyName = value;
            }
        }
        
        internal string SchemaName {
            get {
                return schemaName;
            }
            set {
                schemaName = value;
            }
        }

        internal string PropertyNs {
            get {
                return propertyNs;
            }
            set {
                propertyNs = value;
            }
        }

        internal virtual bool IsList {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }

        internal bool HasSet {
            get {
                return hasSet;
            }
            set {
                hasSet = value;
            }
        }

        internal virtual bool FromBaseType {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }
        
        internal virtual bool IsNew {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }
        
        internal virtual bool IsDuplicate {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }

        internal virtual bool IsNullable {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }
        
        internal virtual bool VerifyRequired {
            get {
                return false;
            }
            set {
                throw new InvalidOperationException();
            }
        }

        internal virtual XCodeTypeReference ReturnType {
            get {
                return returnType;
            }
            set {
                returnType = value;
            }
        }

        internal virtual string ClrTypeName {
            get {
                return null;
            }
        }

        internal bool IsVirtual {
            get {
                return isVirtual;
            }
            set {
                isVirtual = value;
            }
        }

        internal bool IsOverride {
            get {
                return isOverride;
            }
            set {
                isOverride = value;
            }
        }

        internal virtual bool IsUnion {
            get {
                throw new InvalidOperationException();
            }
            set {
                throw new InvalidOperationException();
            }
        }

        internal virtual bool IsSchemaList {
            get {
                throw new InvalidOperationException();
            }
            set {
                throw new InvalidOperationException();
            }

        }

        internal List<ClrAnnotation> Annotations {
            get {
                return annotations;
            }
        }


        internal abstract CodeMemberProperty AddToType(CodeTypeDeclaration decl, List<ClrAnnotation> annotations);
        internal abstract void AddToContentModel(CodeObjectCreateExpression contentModelExpression);
        internal abstract void AddToConstructor(CodeConstructor functionalConstructor);
        
        internal virtual void ApplyAnnotations(CodeMemberProperty propDecl, List<ClrAnnotation> typeAnnotations)
        {
            TypeBuilder.ApplyAnnotations(propDecl, this, typeAnnotations);
        }
      
    }

    internal partial class ClrWildCardPropertyInfo : ClrBasePropertyInfo {
        string namespaces;
        string targetNamespace;

        bool addToTypeDef;

        public bool AddToTypeDef {
            get { return addToTypeDef; }
            set { addToTypeDef = value; }
        }
               
       
        internal string Namespaces {
            get { return namespaces; }
        }

        internal string TargetNamespace {
            get { return targetNamespace; }
            
        }

        internal override XCodeTypeReference ReturnType => new XCodeTypeReference("IEnumerable", new CodeTypeReference(Constants.XElement));

        internal ClrWildCardPropertyInfo(string ns, string targetNs, bool addToType, Occurs schemaOccurs) {
            namespaces = ns;
            targetNamespace = targetNs;
            contentType = ContentType.WildCardProperty;
            addToTypeDef = addToType;
            occursInSchema = schemaOccurs;

        }
                
        internal override CodeMemberProperty AddToType(CodeTypeDeclaration decl, List<ClrAnnotation> annotations) {
            if (!addToTypeDef) return null; 
            
            CodeMemberProperty property = CodeDomHelper.CreateProperty(ReturnType, false);
            property.Name = PropertyName;
            property.Attributes = (property.Attributes & ~MemberAttributes.AccessMask) | MemberAttributes.Public;   
            
            AddGetStatements(property.GetStatements);

            ApplyAnnotations(property, annotations);

            decl.Members.Add(property);
            return property;
         
        }

        internal static void AddGetStatements(CodeStatementCollection getStatements) {
            getStatements.Add(
                new CodeMethodReturnStatement(CodeDomHelper.CreateMethodCall(CodeDomHelper.This(), "GetWildCards", 
                                               CodeDomHelper.CreateFieldReference(Constants.WildCard, "DefaultWildCard")))
                );
          
            
        }

        internal override void AddToConstructor(CodeConstructor functionalConstructor) {
            throw new InvalidOperationException();
        }

        internal override void AddToContentModel(CodeObjectCreateExpression contentModelExpression) {
            throw new InvalidOperationException();
        }
    }

    internal class ClrWrappingPropertyInfo : ClrBasePropertyInfo {
        string wrappedFieldName;
        const int propertySuffixIndex = 1;
        MemberAttributes wrappedPropertyAttributes;
        CodeCommentStatementCollection codeCommentStatementCollection;
        
        public ClrWrappingPropertyInfo() {
            contentType = ContentType.Property;
        }

        public void Init(CodeMemberProperty property) {
            propertyName = property.Name;
            returnType = (XCodeTypeReference)property.Type;
            if(returnType.fullTypeName!=null && returnType.fullTypeName != returnType.BaseType) {
                returnType = new XCodeTypeReference(returnType.fullTypeName);
            }
            hasSet = property.HasSet;
            wrappedPropertyAttributes = property.Attributes;

            codeCommentStatementCollection = property.Comments;
        }

        internal string WrappedFieldName {
            get {
                return wrappedFieldName;
            }
            set {
                wrappedFieldName = value;
            }
        }

        internal override CodeMemberProperty AddToType(CodeTypeDeclaration typeDecl, List<ClrAnnotation> annotations) {
            CodeMemberProperty wrapperProperty = CodeDomHelper.CreateProperty(returnType, hasSet);
            wrapperProperty.Name = CheckPropertyName(typeDecl.Name);
            wrapperProperty.Attributes = wrappedPropertyAttributes;

            AddGetStatements(wrapperProperty.GetStatements);
            
            if (hasSet) {
               AddSetStatements(wrapperProperty.SetStatements);
            }

            ApplyAnnotations(wrapperProperty, annotations);

            typeDecl.Members.Add(wrapperProperty);
            return wrapperProperty;
        }

        private string CheckPropertyName(string className) {
            if (propertyName.Equals(className)) { //This can happen as property names are checked against the wrapped complex type name and not against the global element name
                return propertyName + propertySuffixIndex.ToString(CultureInfo.InvariantCulture.NumberFormat);
            }
            return propertyName;
        }
        
        private void AddGetStatements(CodeStatementCollection getStatements) {
            getStatements.Add(new CodeMethodReturnStatement
               (new CodePropertyReferenceExpression(
                        new CodeFieldReferenceExpression(
                            new CodeThisReferenceExpression(),
                            wrappedFieldName),
                        propertyName)));
         }

        private void AddSetStatements(CodeStatementCollection setStatements) {
            setStatements.Add(new CodeAssignStatement(
            new CodePropertyReferenceExpression(
                new CodeFieldReferenceExpression(
                    new CodeThisReferenceExpression(),
                    wrappedFieldName),
                propertyName),
            CodeDomHelper.SetValue()));
    

        }

        internal override void AddToConstructor(CodeConstructor functionalConstructor) {
            //Do nothing for now
            //If wrapped property has setter, then add it to func const
        }

        internal override void AddToContentModel(CodeObjectCreateExpression contentModelExpression) {
            throw new InvalidOperationException();
        }

        internal override void ApplyAnnotations(CodeMemberProperty propDecl, List<ClrAnnotation> annotations)
        {           
            foreach (CodeCommentStatement comm in codeCommentStatementCollection)
            {
                propDecl.Comments.Add(new CodeCommentStatement(comm.Comment.Text, comm.Comment.DocComment));
            }
        }
    }
    
    internal partial class ClrPropertyInfo : ClrBasePropertyInfo 
    {
        
        ClrTypeReference typeRef;
        PropertyFlags propertyFlags;
        SchemaOrigin propertyOrigin;

        CodeMethodInvokeExpression xNameGetExpression;
        string          parentTypeFullName;
        string          clrTypeName;
        string          fixedDefaultValue;
        string          simpleTypeClrTypeName;

        ArrayList       substitutionMembers;

        internal ClrPropertyInfo(
            string propertyName, 
            string propertyNs, 
            string schemaName, 
            Occurs occursInSchema)
        {
            contentType = ContentType.Property;
            this.propertyName = propertyName;
            this.propertyNs = propertyNs;
            this.schemaName = schemaName;
            hasSet = true;
            returnType = null;
            clrTypeName = null;
            this.occursInSchema = occursInSchema;
            if (this.occursInSchema > Occurs.ZeroOrOne) 
            {
                propertyFlags |= PropertyFlags.IsList;
            }
            if (IsOptional) 
            {
                propertyFlags |= PropertyFlags.IsNullable;
            }
            XNameGetExpression();
        }

        internal void Reset() {
            returnType = null;
            clrTypeName = null;
            fixedDefaultValue = null;
            propertyFlags = PropertyFlags.None;
        }

        internal Type unionDefaultType;

        internal string FixedValue
        {
            get {
                if ((propertyFlags & PropertyFlags.HasFixedValue) != 0) return fixedDefaultValue;
                else return null;
            }
            set {
                if (value != null) {
                    propertyFlags |= PropertyFlags.HasFixedValue;
                    fixedDefaultValue = value;
                }
            }
        }
        
        internal string DefaultValue
        {
            get {
                if ((propertyFlags & PropertyFlags.HasDefaultValue) != 0) return fixedDefaultValue;
                else return null;
            }
            set {
                if (value != null) {
                    propertyFlags |= PropertyFlags.HasDefaultValue;
                    fixedDefaultValue = value;
                }
            }
        }

        internal bool IsRef {
            get { return typeRef.IsTypeRef; }
            
        }

        internal ClrTypeReference TypeReference 
        {
            get 
            {
                return typeRef;
            }
            set 
            {
                typeRef = value;
            }
        }
        
        internal ArrayList SubstitutionMembers {
            get {
                return substitutionMembers;
            }
            set {
                substitutionMembers = value;
            }
        }
        
        internal bool IsSubstitutionHead {
            get {
                return substitutionMembers != null;
            }
        }
        
        internal SchemaOrigin Origin {
            get {
                return propertyOrigin;
            }
            set {
                propertyOrigin = value;
            }
        }
        
        internal override string ClrTypeName {
            get {
                return clrTypeName;
            }
        }

        internal override bool IsList {//This is for repeating elements, not schema list
            get {
                return (propertyFlags & PropertyFlags.IsList) != 0;
            }
            set {
                if (value) {
                    propertyFlags |= PropertyFlags.IsList;
                }
                else {
                    propertyFlags &= ~PropertyFlags.IsList;
                }
            }
        }

        internal override bool IsNullable {
            get {
                return (propertyFlags & PropertyFlags.IsNullable) != 0 && fixedDefaultValue == null;
            }
            set {
                if (value) {
                    propertyFlags |= PropertyFlags.IsNullable;
                }
                else {
                    propertyFlags &= ~PropertyFlags.IsNullable;
                }
            }
        }
        
        internal override bool IsSchemaList {
            get {
                return typeRef.IsSchemaList;
            }
        }

        internal override bool IsUnion {
            get {
                return typeRef.IsUnion;
            }
        }

        internal bool Validation {
            get {
                return typeRef.Validate && !IsRef;
            }
        }

        internal override bool FromBaseType {
            get {
                return (propertyFlags & PropertyFlags.FromBaseType) != 0;
            }
            set {
                if (value) {
                    propertyFlags |= PropertyFlags.FromBaseType;
                }
                else {
                    propertyFlags &= ~PropertyFlags.FromBaseType;
                }
            }
        }

        internal override bool IsDuplicate {
            get {
                return (propertyFlags & PropertyFlags.IsDuplicate) != 0;
            }
            set {
                if (value) {
                    propertyFlags |= PropertyFlags.IsDuplicate;
                }
                else {
                    propertyFlags &= ~PropertyFlags.IsDuplicate;
                }
            }
        }

        internal override bool IsNew 
        {
            get 
            {
                return (propertyFlags & PropertyFlags.IsNew) != 0;
            }
            set 
            {
                if (value) 
                {
                    propertyFlags |= PropertyFlags.IsNew;
                }
                else 
                {
                    propertyFlags &= ~PropertyFlags.IsNew;
                }
            }
        }
        
        internal override bool VerifyRequired 
        {
            get 
            {
                return (propertyFlags & PropertyFlags.VerifyRequired) != 0;
            }
            set 
            {
                if (value) 
                {
                    propertyFlags |= PropertyFlags.VerifyRequired;
                }
                else 
                {
                    propertyFlags &= ~PropertyFlags.VerifyRequired;
                }
            }
        }        
        
        internal override XCodeTypeReference ReturnType { 
            get {
                if (returnType == null) 
                {
                    string fullTypeName = clrTypeName;
                    if (typeRef.IsLocalType && !typeRef.IsSimpleType) 
                    { 
                        //For simple types, return type is always XSD -> CLR mapping
                        fullTypeName = parentTypeFullName + "." + clrTypeName;
                    }
                    if (IsList || !IsRef &&IsSchemaList) {
                        returnType = CreateListReturnType(fullTypeName);
                    }
                    else if (!IsRef && typeRef.IsValueType && IsNullable ) 
                    {
                        returnType = new XCodeTypeReference(
                            "System.Nullable", new CodeTypeReference(fullTypeName));
                    }
                    else 
                    {
                        returnType = new XCodeTypeReference(clrTypeName);
                        returnType.fullTypeName = fullTypeName;
                    }
                }
                return returnType; 
            }
        }

        private XCodeTypeReference CreateListReturnType(string fullTypeName) {
           if (hasSet)  {
               return new XCodeTypeReference("IList",
                                new CodeTypeReference(fullTypeName)); 
            }
            else {
                return new XCodeTypeReference("IEnumerable",
                                new CodeTypeReference(fullTypeName));
            }
          
        }

        internal void UpdateTypeReference(
            string clrFullTypeName, 
            string currentNamespace, 
            Dictionary<XmlSchemaObject, string> nameMappings)
        {
            string refTypeName = null;
            clrTypeName = typeRef.GetClrFullTypeName(
                currentNamespace, nameMappings, out refTypeName);
            if (Validation || IsUnion) 
            { 
                simpleTypeClrTypeName = typeRef.GetSimpleTypeClrTypeDefName(
                    currentNamespace, nameMappings);
            }
            parentTypeFullName = clrFullTypeName;
        }

        internal void SetPropertyAttributes(CodeMemberProperty clrProperty) 
        {             
            if (isVirtual) 
            {
                clrProperty.Attributes = 
                    (  clrProperty.Attributes & 
                        ~MemberAttributes.ScopeMask & 
                        ~MemberAttributes.AccessMask) | 
                    MemberAttributes.Public;
            }
            else if (isOverride) 
            {
                clrProperty.Attributes = 
                    (  clrProperty.Attributes & 
                        ~MemberAttributes.ScopeMask & 
                        ~MemberAttributes.AccessMask) | 
                    MemberAttributes.Public | 
                    MemberAttributes.Override;
            }                
        }

        internal override CodeMemberProperty AddToType(
            CodeTypeDeclaration parentTypeDecl, List<ClrAnnotation> annotations)
        {
            if (IsDuplicate || (FromBaseType && !IsNew)) 
            {
                return null;
            }
            CreateFixedDefaultValue(parentTypeDecl);
            CodeMemberProperty clrProperty = CodeDomHelper.CreateProperty(
                ReturnType, hasSet);
            clrProperty.Name = propertyName;
            SetPropertyAttributes(clrProperty);
            
            if (IsNew) 
            {
                clrProperty.Attributes |= MemberAttributes.New;
            }

            if (IsList) 
            {
                //Create collection type for list
                CodeTypeReference listType = GetListType();
                string listName = NameGenerator.ChangeClrName(
                    propertyName, NameOptions.MakeField);
                AddMemberField(listName, listType, parentTypeDecl);

                //GetStatements
                AddListGetStatements(
                    clrProperty.GetStatements, listType, listName);
                if (hasSet) 
                {
                    AddListSetStatements(clrProperty.SetStatements, listType, listName);
                }
            }
            else 
            {
                AddGetStatements(clrProperty.GetStatements);
                if (hasSet) 
                {
                    AddSetStatements(clrProperty.SetStatements);
                }
            }

            ApplyAnnotations(clrProperty, annotations);
            parentTypeDecl.Members.Add(clrProperty);
            return clrProperty;
        }

        internal override void AddToContentModel(
            CodeObjectCreateExpression contentModelExpression) 
        {
            Debug.Assert(
                contentModelExpression != null && 
                propertyOrigin == SchemaOrigin.Element);

            if (IsSubstitutionHead) 
            { 
                //Need to add member names to content model
                CodeExpression[] substParams = new CodeExpression[
                    substitutionMembers.Count];
                int i = 0;
                foreach(XmlSchemaElement elem in substitutionMembers) 
                {
                    substParams[i++] = CodeDomHelper.XNameGetExpression(
                        elem.QualifiedName.Name, elem.QualifiedName.Namespace);
                }
                contentModelExpression.Parameters.Add(
                    new CodeObjectCreateExpression(
                        Constants.SubstitutedContentModelEntity, substParams));
            }
            else 
            {
                contentModelExpression.Parameters.Add(
                    new CodeObjectCreateExpression(
                        Constants.NamedContentModelEntity, xNameGetExpression));
            }
        }

        internal override void AddToConstructor(CodeConstructor functionalConstructor) 
        {
            if (IsList) 
            {
                functionalConstructor.Parameters.Add(
                    new CodeParameterDeclarationExpression(
                        new CodeTypeReference(
                            "IEnumerable", new CodeTypeReference(clrTypeName)),
                        propertyName));
                if (FromBaseType) 
                {
                    functionalConstructor.BaseConstructorArgs.Add(
                        new CodeVariableReferenceExpression(propertyName));
                }
                else 
                {
                    CodeTypeReference listType = GetListType();
                    functionalConstructor.Statements.Add(
                        new CodeAssignStatement(
                            CodeDomHelper.CreateFieldReference(
                                "this", 
                                NameGenerator.ChangeClrName(
                                    propertyName, NameOptions.MakeField)),
                            new CodeMethodInvokeExpression(
                                new CodeTypeReferenceExpression(listType),
                                Constants.Initialize,
                                GetListParameters(
                                    true /*set*/, true /*constructor*/))));
                }
            }
            else 
            {
                functionalConstructor.Parameters.Add(
                    new CodeParameterDeclarationExpression(
                        ReturnType, propertyName));
                if (FromBaseType) 
                {
                    functionalConstructor.BaseConstructorArgs.Add(
                        new CodeVariableReferenceExpression(propertyName));
                }
                else 
                {
                    functionalConstructor.Statements.Add(
                        new CodeAssignStatement(
                            CodeDomHelper.CreateFieldReference(
                                "this", propertyName),
                            new CodeVariableReferenceExpression(propertyName)));
                }
            }
        }

        private CodeVariableDeclarationStatement GetValueMethodCall() 
        {
            switch (propertyOrigin) 
            {
                case SchemaOrigin.Element:
                    return new CodeVariableDeclarationStatement(
                        "XElement",
                        "x",
                        CodeDomHelper.CreateMethodCall(
                            CodeDomHelper.This(), 
                            "GetElement", 
                            xNameGetExpression));

                case SchemaOrigin.Attribute:
                    return new CodeVariableDeclarationStatement(
                        "XAttribute",
                        "x",
                        CodeDomHelper.CreateMethodCall(
                            CodeDomHelper.This(), 
                            "Attribute", 
                            xNameGetExpression));

                case SchemaOrigin.Text:
                    return new CodeVariableDeclarationStatement(
                        "XElement",
                        "x",
                        new CodePropertyReferenceExpression(
                            CodeDomHelper.This(), Constants.Untyped));

                case SchemaOrigin.None:
                default:
                    throw new InvalidOperationException();
            }
        }
               
        private CodeMethodInvokeExpression SetValueMethodCall() 
        {
            CodeMethodInvokeExpression methodCall = null;
            string setMethodName = "Set";
            bool isUnion = 
                IsUnion && propertyOrigin != SchemaOrigin.Element;
            if (!IsRef && IsSchemaList) 
            {
                setMethodName = string.Concat(setMethodName, "List");
            }
            else if (isUnion) 
            {
                setMethodName = string.Concat(setMethodName, "Union");
            }
            bool validation = Validation;
            bool xNameParm = true;
            switch(propertyOrigin) 
            {
                case SchemaOrigin.Element:
                    setMethodName = string.Concat(setMethodName, "Element");
                    break;
                    
                case SchemaOrigin.Attribute:
                    validation = false;
                    setMethodName = string.Concat(setMethodName, "Attribute");
                    break;
                    
                case SchemaOrigin.Text:
                    setMethodName = string.Concat(setMethodName, "Value");
                    xNameParm = false;
                    break;
                    
                case SchemaOrigin.None:
                default:
                    throw new InvalidOperationException();                                                      
            }
            if (isUnion) 
            {
                if (xNameParm) 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName,
                        CodeDomHelper.SetValue(), 
                        new CodePrimitiveExpression(propertyName), 
                        CodeDomHelper.This(), 
                        xNameGetExpression, 
                        GetSimpleTypeClassExpression());                            
                }
                else 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName, 
                        CodeDomHelper.SetValue(),
                        new CodePrimitiveExpression(propertyName), 
                        CodeDomHelper.This(),
                        GetSimpleTypeClassExpression());
                }
            }
            else if (validation) 
            {
                setMethodName = string.Concat(setMethodName, "WithValidation");
                if (xNameParm) 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName, 
                        xNameGetExpression,
                        CodeDomHelper.SetValue(), 
                        new CodePrimitiveExpression(PropertyName), 
                        GetSimpleTypeClassExpression());                
                }
                else 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName, 
                        CodeDomHelper.SetValue(),
                        new CodePrimitiveExpression(PropertyName), 
                        GetSimpleTypeClassExpression());
                }                                                                
            }
            else 
            {
                if (xNameParm) 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName,
                        xNameGetExpression, 
                        CodeDomHelper.SetValue());
                    if (!IsRef && typeRef.IsSimpleType) 
                    {
                        methodCall.Parameters.Add(
                            GetSchemaDatatypeExpression());
                    }                                                           
                }
                else 
                {
                    methodCall = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.This(), 
                        setMethodName,
                        CodeDomHelper.SetValue(),
                        GetSchemaDatatypeExpression());
                }
            }
            return methodCall;            
        }

        private void AddListGetStatements(
            CodeStatementCollection getStatements, 
            CodeTypeReference listType, 
            string listName)
        {
            if (FixedValue != null) {
                getStatements.Add(
                    new CodeMethodReturnStatement(
                        new CodeFieldReferenceExpression(null,
                        NameGenerator.ChangeClrName(propertyName, NameOptions.MakeFixedValueField)
                       ))
                );
                return;
            }
            getStatements.Add(
                new CodeConditionStatement(
                        new CodeBinaryOperatorExpression(
                            new CodeFieldReferenceExpression(
                                new CodeThisReferenceExpression(),
                                listName),
                            CodeBinaryOperatorType.IdentityEquality,
                            new CodePrimitiveExpression(null)
                        ),
                        new CodeAssignStatement(
                            new CodeFieldReferenceExpression(
                                new CodeThisReferenceExpression(),
                                listName),
                            new CodeObjectCreateExpression(
                                listType,
                                GetListParameters(false /*set*/, false /*constructor*/)
                                
                    ))));
            getStatements.Add(
                    new CodeMethodReturnStatement(
                        new CodeFieldReferenceExpression(
                            new CodeThisReferenceExpression(),
                            listName
                    )));
        }


        private void AddListSetStatements(CodeStatementCollection setStatements, CodeTypeReference listType, string listName) {
            AddFixedValueChecking(setStatements);

            CodeStatement[] trueStatements = 
                new CodeStatement[] {
                    new CodeAssignStatement( //True 1 THen
                        new CodeFieldReferenceExpression(
                            new CodeThisReferenceExpression(),
                            listName),
                        new CodePrimitiveExpression(null)
                    )};

            CodeStatement[] falseStatements = 
            new CodeStatement[] {
                new CodeConditionStatement( //False 1 Else if
                        new CodeBinaryOperatorExpression( // Condition2
                            new CodeFieldReferenceExpression(
                                new CodeThisReferenceExpression(),
                                listName),
                            CodeBinaryOperatorType.IdentityEquality,
                            new CodePrimitiveExpression(null)
                        ),
                        new CodeStatement[] { 
                            new CodeAssignStatement( //Then 2
                                new CodeFieldReferenceExpression(
                                    new CodeThisReferenceExpression(),
                                    listName),
                                new CodeMethodInvokeExpression(
                                    new CodeTypeReferenceExpression(listType),
                                    Constants.Initialize,
                                    GetListParameters(true /*set*/, false /*constructor*/))
                                ) },
                        new CodeStatement[] {
                            new CodeExpressionStatement(
                                new CodeMethodInvokeExpression(
                                    new CodeTypeReferenceExpression("XTypedServices"),
                                    Constants.SetList + "<" + clrTypeName + ">",
                                    new CodeFieldReferenceExpression(
                                        new CodeThisReferenceExpression(),
                                        listName),
                                    CodeDomHelper.SetValue())) 
                        } ) };

            setStatements.Add(
                new CodeConditionStatement(
                    new CodeBinaryOperatorExpression( //if
                        CodeDomHelper.SetValue(),
                        CodeBinaryOperatorType.IdentityEquality,
                        new CodePrimitiveExpression(null)),
                    trueStatements,
                    falseStatements));
        }

        private void AddGetStatements(CodeStatementCollection getStatements) 
        {
            if (IsSubstitutionHead) 
            {
                AddSubstGetStatements(getStatements);
                return;
            }
            CodeExpression returnExp = null;

            if (FixedValue != null) 
            {
                getStatements.Add(
                    new CodeMethodReturnStatement(
                        new CodeFieldReferenceExpression(
                            null,
                            NameGenerator.ChangeClrName(
                                propertyName, 
                                NameOptions.MakeFixedValueField)))
                );
                return;
            }
            getStatements.Add(GetValueMethodCall());
            CheckOccurrence(getStatements);
            CodeVariableReferenceExpression returnValueExp = 
                new CodeVariableReferenceExpression("x");
            if (!IsRef && typeRef.IsSimpleType) 
            {
                //for referencing properties, directly create the object of referenced type
                CodeTypeReference parseType = ReturnType;
                if (typeRef.IsValueType && IsNullable) 
                { 
                    parseType = new CodeTypeReference(clrTypeName);
                }
                if (IsUnion) 
                {
                    returnExp = CodeDomHelper.CreateMethodCall(
                        CodeDomHelper.CreateTypeReferenceExp(Constants.XTypedServices),
                        Constants.ParseUnionValue,
                        returnValueExp,
                        GetSimpleTypeClassExpression());
                }
                else 
                {
                    string parseMethodName = null;
                    CodeExpression simpleTypeExpression = GetSchemaDatatypeExpression();
                    if (IsSchemaList) 
                    {
                        parseMethodName = Constants.ParseListValue;
                        parseType = new CodeTypeReference(clrTypeName);
                    }
                    else 
                    {
                        parseMethodName = Constants.ParseValue;
                    }
                    returnExp = CodeDomHelper.CreateGenericMethodCall(
                        CodeDomHelper.CreateTypeReferenceExp(
                            Constants.XTypedServices),
                        parseMethodName,
                        parseType,
                        returnValueExp,
                        simpleTypeExpression);

                    if(DefaultValue != null)
                    {
                         ((CodeMethodInvokeExpression)returnExp).Parameters.Add(
                            new CodeFieldReferenceExpression(
                                null,
                                NameGenerator.ChangeClrName(
                                    propertyName, 
                                    NameOptions.MakeDefaultValueField)));
                    }
                }
            }
            else {
                returnExp = new CodeCastExpression(ReturnType, returnValueExp);
            }
            getStatements.Add(new CodeMethodReturnStatement(returnExp));
        }

        private void CheckOccurrence(CodeStatementCollection getStatements) 
        {
            Debug.Assert(!IsList);
            CodeStatement returnStatement = null;
            if (IsNullable && DefaultValue == null) 
            {
                if (typeRef.IsValueType) 
                { 
                    // Need to return T?, since parseValue handles only T, 
                    // checking for null
                    returnStatement = new CodeMethodReturnStatement(
                        new CodePrimitiveExpression(null));
                }
            }
            else if (VerifyRequired) 
            {
                Debug.Assert(occursInSchema == Occurs.One);
                string origin = 
                    propertyOrigin == SchemaOrigin.Element ? 
                        "Element" : 
                    propertyOrigin == SchemaOrigin.Attribute ? 
                        "Attribute":
                    // otherwise
                        null;
                returnStatement = new CodeThrowExceptionStatement(new CodeObjectCreateExpression(Constants.LinqToXsdException, new CodePrimitiveExpression("Missing required " + origin)));
            }       
            if (returnStatement != null) {
                getStatements.Add(
                    new CodeConditionStatement(
                        new CodeBinaryOperatorExpression(
                            new CodeVariableReferenceExpression("x"),
                            CodeBinaryOperatorType.IdentityEquality,
                            new CodePrimitiveExpression(null)),
                        returnStatement));                        
            }
        }
        
        private void AddSetStatements(CodeStatementCollection setStatements) {
            AddFixedValueChecking(setStatements);
            setStatements.Add(SetValueMethodCall());
        }

        private void AddSubstGetStatements(CodeStatementCollection getStatements) {
            Debug.Assert(propertyOrigin == SchemaOrigin.Element);
            CodeExpression[] substParams = new CodeExpression[substitutionMembers.Count + 2];
            substParams[0] = CodeDomHelper.This();
            substParams[1] = CodeDomHelper.SingletonTypeManager();
            int i = 2;
            foreach(XmlSchemaElement elem in substitutionMembers) {
                substParams[i++] = CodeDomHelper.XNameGetExpression(elem.QualifiedName.Name, elem.QualifiedName.Namespace);
            }
            getStatements.Add(
                new CodeVariableDeclarationStatement(
                        Constants.XTypedElement,
                        "x",
                        CodeDomHelper.CreateMethodCall(
                                new CodeTypeReferenceExpression(Constants.XTypedServices),
                                Constants.ToSubstitutedXTypedElement,
                                substParams)));
            CheckOccurrence(getStatements);
            getStatements.Add(new CodeMethodReturnStatement(new CodeCastExpression(ReturnType, new CodeVariableReferenceExpression("x"))));                                
        }
        
        private static void AddMemberField(string memberName, CodeTypeReference memberType, CodeTypeDeclaration parentType) {
            // Construct private field
            CodeMemberField mem = new CodeMemberField(memberType, memberName);
            mem.Attributes = MemberAttributes.Private;
            CodeDomHelper.AddBrowseNever(mem);
            parentType.Members.Add(mem);
        }

        private CodeTypeReference GetListType() {
            string listName;
            if (IsSubstitutionHead) {
                listName = Constants.XTypedSubstitutedList;
            }
            else if (typeRef.IsSimpleType) {
                listName = Constants.XSimpleList;
            }
            else {
                listName = Constants.XTypedList;
            }
            return new CodeTypeReference(listName, new CodeTypeReference(clrTypeName));
        }

        private CodeExpression[] GetListParameters(bool set, bool constructor) {
            CodeExpression[] listParameters = null;
            int paramCount = 2; //this, typeM/SD
            CodeExpression typeParam = null;
            CodeExpression nameOrValue = null;
            if (set) { //Value or propertyName in const
                paramCount++;
                if (constructor) {
                    nameOrValue = new CodeVariableReferenceExpression(propertyName);
                }
                else {
                    nameOrValue = CodeDomHelper.SetValue();
                }
            }
            
            if (IsSubstitutionHead) {
                paramCount += substitutionMembers.Count;
                typeParam = CodeDomHelper.SingletonTypeManager();
            }
            else {
                paramCount++; //For XName of element
                if (typeRef.IsSimpleType) {
                    typeParam = GetSchemaDatatypeExpression();
                    if(fixedDefaultValue != null)
                        paramCount++;
                }
                else {
                    typeParam = CodeDomHelper.SingletonTypeManager();
                }
            }
            listParameters = new CodeExpression[paramCount];
            int paramIndex = 0;
            listParameters[paramIndex++] = CodeDomHelper.This();
            listParameters[paramIndex++] = typeParam;
            if (nameOrValue != null) {
                listParameters[paramIndex++] = nameOrValue;
            }
            if (IsSubstitutionHead) {
                foreach(XmlSchemaElement elem in substitutionMembers) {
                    listParameters[paramIndex++] = CodeDomHelper.XNameGetExpression(elem.QualifiedName.Name, elem.QualifiedName.Namespace);
                }
            }
            else {
                listParameters[paramIndex++] = xNameGetExpression;
            }
            if(fixedDefaultValue != null)
            {
                if (FixedValue != null)
                {
                    listParameters[paramIndex++] = new CodeFieldReferenceExpression(null,
                                                      NameGenerator.ChangeClrName(propertyName, NameOptions.MakeFixedValueField));
                }
                else
                {
                    listParameters[paramIndex++] = new CodeFieldReferenceExpression(null,
                                  NameGenerator.ChangeClrName(propertyName, NameOptions.MakeDefaultValueField));
                }
            }
            return listParameters;
        }

        protected CodeExpression GetSchemaDatatypeExpression() {
            return
            new CodeFieldReferenceExpression(CodeDomHelper.CreateMethodCall(
                    CodeDomHelper.CreateTypeReferenceExp(Constants.XmlSchemaType),
                    Constants.GetBuiltInSimpleType,
                    CodeDomHelper.CreateFieldReference(Constants.XmlTypeCode, typeRef.TypeCodeString)),
                    Constants.Datatype); 
        }

        protected CodeExpression GetSimpleTypeClassExpression() 
        {
            Debug.Assert(simpleTypeClrTypeName != null);
            // Debug.Assert(this.simpleTypeClrTypeName != string.Empty);

            return 
                CodeDomHelper.CreateFieldReference(
                    simpleTypeClrTypeName, Constants.SimpleTypeDefInnerType);
        }

        private void XNameGetExpression() {
            CodeExpression xNameExp = new CodePrimitiveExpression(schemaName);
            CodeExpression xNsExp;
            xNsExp = new CodePrimitiveExpression(propertyNs);
            xNameGetExpression = CodeDomHelper.XNameGetExpression(xNameExp, xNsExp);
        }

        internal void SetFixedDefaultValue(ClrWrapperTypeInfo typeInfo) {
            FixedValue = typeInfo.FixedValue;
            DefaultValue = typeInfo.DefaultValue;
        }

        protected void CreateFixedDefaultValue(CodeTypeDeclaration typeDecl)
        {
            if (fixedDefaultValue != null)
            {
                //Add Fixed/Default value wrapping field
                CodeMemberField fixedOrDefaultField = null;
                CodeTypeReference returnType = ReturnType;
                if(unionDefaultType != null)
                {
                    returnType = new CodeTypeReference(unionDefaultType.ToString());
                }
                if (FixedValue != null)
                {
                    fixedOrDefaultField = new CodeMemberField(returnType, NameGenerator.ChangeClrName(PropertyName, NameOptions.MakeFixedValueField));
                }
                else// if (DefaultValue != null)
                {
                    fixedOrDefaultField = new CodeMemberField(returnType, NameGenerator.ChangeClrName(PropertyName, NameOptions.MakeDefaultValueField));
                }

                CodeDomHelper.AddBrowseNever(fixedOrDefaultField);
                fixedOrDefaultField.Attributes = (fixedOrDefaultField.Attributes & ~MemberAttributes.AccessMask & ~MemberAttributes.ScopeMask)
                                                | MemberAttributes.Private | MemberAttributes.Static;

                fixedOrDefaultField.InitExpression = SimpleTypeCodeDomHelper.CreateFixedDefaultValueExpression(returnType, fixedDefaultValue);
                typeDecl.Members.Add(fixedOrDefaultField);
            }
        }

        protected void AddFixedValueChecking(CodeStatementCollection setStatements) {
            if (FixedValue != null) {
                CodeExpression fixedValueExpr =
                    new CodeFieldReferenceExpression(null,
                       NameGenerator.ChangeClrName(propertyName, NameOptions.MakeFixedValueField));
                setStatements.Add(
                    new CodeConditionStatement(
                            CodeDomHelper.CreateMethodCall(
                                new CodePropertySetValueReferenceExpression(),
                                Constants.EqualityCheck,
                                fixedValueExpr
                            ),
                        new CodeStatement[] { },
                        new CodeStatement[]{
                            new CodeThrowExceptionStatement(
                                new CodeObjectCreateExpression(typeof(LinqToXsdFixedValueException), 
                                new CodePropertySetValueReferenceExpression(),
                                fixedValueExpr))
                        }
                    )
                    );
            }
        }
                
        internal virtual void InsertDefaultFixedValueInDefaultCtor(CodeConstructor ctor) {
            if (FixedValue != null) {
                ctor.Statements.Add(
                      new CodeAssignStatement(
                            CodeDomHelper.CreateFieldReference(null, propertyName),
                            CodeDomHelper.CreateFieldReference(null, NameGenerator.ChangeClrName(propertyName, NameOptions.MakeFixedValueField))));
            }
            else if (DefaultValue != null) {
                  ctor.Statements.Add(
                      new CodeAssignStatement(
                            CodeDomHelper.CreateFieldReference(null, propertyName),
                            CodeDomHelper.CreateFieldReference(null, NameGenerator.ChangeClrName(propertyName, NameOptions.MakeDefaultValueField))));
            }
        }

        private CodeStatement CreateDefaultValueAssignStmt(object value) {
            return new CodeAssignStatement(
                            CodeDomHelper.CreateFieldReference(null, propertyName),
                            CodeDomHelper.CreateFieldReference(null, NameGenerator.ChangeClrName(propertyName, NameOptions.MakeDefaultValueField)));
                            
        }

        private static CodeStatement[] ToStmtArray(CodeStatementCollection collection) {
            CodeStatement[] stmts = new CodeStatement[collection.Count];

            for(int i = 0; i<collection.Count; i++) {
                stmts[i] = collection[i];
            }

            return stmts;
        }
    }
}
