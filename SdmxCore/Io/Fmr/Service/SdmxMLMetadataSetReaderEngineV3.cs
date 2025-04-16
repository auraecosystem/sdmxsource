// -----------------------------------------------------------------------
// <copyright file="SdmxMLMetadataSetReaderEngineV3.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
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
namespace Io.Fmr.Validation.Service
{
    using System;
    using System.Collections.Generic;
    using Io.Fmr.Validation.Util;
    using Io.Sdmx.Api.Sdmx.Model.Objects;
    using Io.Sdmx.Api.Xml;
    using Io.Sdmx.Core.Sdmx.Api.Engine.Metadata;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
    using Io.Sdmx.Format.Ml.Util;
    using Io.Sdmx.Im.Objects.Container;
    using Io.Sdmx.Utils.Core.Xml;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    public class SdmxMLMetadataSetReaderEngineV3 : IMetadataReaderEngine
    {

        private static readonly string ErrLabel = "xmlParsing";
      
        public IReferenceMetadataContainer Parse(IReadableDataLocation rdl)
        {
            IReferenceMetadataContainer returnContainer = new ReferenceMetadataContainer();
           
            IStaxReader reader = new StaxReader(rdl);          
            returnContainer.Header = StaxMetadataHeaderReaderEngineV3.ReaderHeader(reader);

            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    if ("MetadataSet".Equals(elementName))
                    {
                        ParseMetadataSets(reader, returnContainer, GetNames(rdl));
                    }
                }
            }
            reader.Close();
            return returnContainer;
        }

        public IReferenceMetadataContainer Parse(IReadableDataLocation rdl, GenericMetadataException errHandler)
        {
            IReferenceMetadataContainer returnContainer = new ReferenceMetadataContainer();
            IStaxReader reader = new StaxReader(rdl);

            returnContainer.Header = StaxMetadataHeaderReaderEngineV3.ReaderHeader(reader);

            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    if ("MetadataSet".Equals(elementName))
                    {
                        ParseMetadataSets(reader, returnContainer, GetNames(rdl), errHandler);
                    }
                }
            }
            return returnContainer;
        }

        /// <summary> 
        /// Get the metadataflow or metadata provision agreement reference for each 
        /// metadataset 
        /// 
        /// </summary>
        /// <param name=" rdl"> The generic metadataset file 
        /// </param>
        /// <returns>
        /// the list of references in the order they appear in the file 
        /// </returns> 
        public static IList<IStructureReference> GetReferences(IReadableDataLocation rdl)
        {
            IStaxReader reader = new StaxReader(rdl);
            IList<IStructureReference> references = new List<IStructureReference>();
            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    if ("Metadataflow".Equals(elementName) || "MetadataProvisionAgreement".Equals(elementName))
                    {
                        string urn = reader.GetElementText();
                        references.Add(StructureReferenceImpl.BuildAndVerify(urn, SdmxStructureEnumType.MetadataFlow, SdmxStructureEnumType.MetadataProvisionAgreement));
                    }
                }
            }

            return references;
        }

        public static IList<IStructureReference> GetTargets(IReadableDataLocation rdl)
        {
            IStaxReader reader = new StaxReader(rdl);
            IList<IStructureReference> targets = new List<IStructureReference>();
            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    if ("Target".Equals(elementName))
                    {

                        string urn = reader.GetElementText();
                        targets.Add(StructureReferenceImpl.BuildAndVerify(urn));
                    }
                }
            }
            return targets;
        }

        public static IList<ITextTypeWrapperMutableObject> GetNames(IReadableDataLocation rdl)
        {
            IList<ITextTypeWrapperMutableObject> names = new List<ITextTypeWrapperMutableObject>();

            IStaxReader reader = new StaxReader(rdl);
            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    if ("Name".Equals(elementName))
                    {
                        string lang = StaxStructureUtil.GetLangLocale(reader);
                        string value = reader.GetElementText();
                        if (value == null)
                        {
                            throw new ArgumentNullException(nameof(value));
                        }

                        if (string.IsNullOrEmpty(value))
                        {
                            value = "N/A";
                        }
                        names.Add(new TextTypeWrapperMutableCore(lang, value));
                        //If there is more than 1 name,params  parseMetadataSets failed line 155.[]
                        break;
                    }
                }
            }

            return names;
        }

        private void ParseMetadataSets(IStaxReader reader, IReferenceMetadataContainer returnContainer, IList<ITextTypeWrapperMutableObject> names)
        {
            ParseMetadataSets(reader, returnContainer, names, new GenericMetadataException());
        }

        private void ParseMetadataSets(IStaxReader reader, IReferenceMetadataContainer returnContainer, IList<ITextTypeWrapperMutableObject> names, GenericMetadataException errHandler)
        {
            IReportedMetadataSetMutableObject mds = new ReportedMetadataSetMutableCore();

            try
            {
                StaxMaintainableUtilV3.ProcessObject(mds, reader);
            }
            catch (Exception ex)
            {
                errHandler.ReportName = ErrLabel;
                errHandler.WriteError(new SdmxException(ex.Message), ErrLabel);
                errHandler.LogFinalError();
            }

            if (!errHandler.HasErrors)
            {
                do
                {
                    if (reader.IsStartElement)
                    {
                        string elementName = reader.ElementName;
                        switch (elementName)
                        {
                            case "Metadataflow":
                            case "MetadataProvisionAgreement":
                                {
                                    string urn = reader.GetElementText();
                                    mds.SetStructure(StructureReferenceImpl.BuildAndVerify(urn, SdmxStructureEnumType.MetadataFlow, SdmxStructureEnumType.MetadataProvisionAgreement));
                                    break;
                                }
                            case "Target":
                                ParseTarget(reader, mds);
                                break;
                            case "Attribute":
                                var attribure = ParseRootAttribute(reader);
                                if(attribure != null)
                                {
                                    mds.Attributes.Add(attribure);
                                }

                                break;
                        }
                    }
                    else
                    {
                        if ("MetadataSet".Equals(reader.ElementName))
                        {                         
                            foreach(var name in names)
                            {
                                mds.AddName(name.Locale, name.Value);
                            }

                            var immutableInstance = mds.ImmutableInstance;
                            if (immutableInstance is IReportedMetadataSetObject reportedMetadata)
                            {
                                returnContainer.AddReferenceMetadata(reportedMetadata);
                            }
                            else
                            {
                                throw new InvalidCastException($"Expected IReportedMetadataSetObject but got {immutableInstance?.GetType().Name ?? "null"}");
                            }
                            return;
                        }
                    }
                } while (reader.MoveNextNode());
            }
        }

        private void TrySetFrom(IStaxReader reader, string xmlAttribute, Action<string> setValue)
        {
            string value = reader.GetAttributeValue(xmlAttribute);
            if (ObjectUtil.ValidString(value))
            {
                setValue(value);
            }
        }

        private void ParseTarget(IStaxReader jReader, IReportedMetadataSetMutableObject mds)
        {
            string urn = jReader.GetElementText();
            mds.AddTarget(StructureReferenceImpl.BuildAndVerify(urn));
        }

        public static IList<IReportedMetadataAttributeMutableObject> GetAttributes(IReadableDataLocation rdl)
        {
            IStaxReader reader = new StaxReader(rdl);

            IList<IReportedMetadataAttributeMutableObject> attributes = new List<IReportedMetadataAttributeMutableObject>();
            while (reader.MoveNextNode())
            {
                if (reader.IsStartElement)
                {
                    attributes.Add(ParseRootAttribute(reader));
                }
            }

            return attributes;
        }

        /// <summary> 
        /// Parse a root attribute and all its children 
        /// 
        /// </summary>
        /// <param name=" reader"> the stax reader 
        /// </param>
        /// <returns>
        /// The root attribute sdmxObject with all its children and values 
        /// </returns> 
        private static IReportedMetadataAttributeMutableObject ParseRootAttribute(IStaxReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader), "Staxreader cannot be null");
            }
   
            var stack = new Stack<IReportedMetadataAttributeMutableObject>();
            do
            {
                if (reader.IsStartElement)
                {
                    string elementName = reader.ElementName;
                    switch (elementName)
                    {
                        case "Attribute":
                            IReportedMetadataAttributeMutableObject current = new ReportedMetadataAttributeMutableCore();
                            current.Id = reader.GetAttributeValue("id");
                            if (stack.Count > 0)
                            {
                                // it is a child
                                // get the last parent node
                                IReportedMetadataAttributeMutableObject parent = stack.Peek();
                                if(parent != null)
                                {
                                    parent.AddAttribute(current);
                                }                            
                            }
                            stack.Push(current);
                            break;
                        case "Value":
                            if (stack.Peek() == null)
                            {
                                throw new ArgumentNullException();
                            }

                            stack.Peek().SetValue(reader.GetElementText());                                                                    
                            break;
                        case "Text":
                            {                       
                                string lang = StaxStructureUtil.GetLangLocale(reader);
                                string value = reader.GetElementText();
                                // TODO Text is missing ?
                                if (stack.Peek() == null)
                                {
                                    throw new ArgumentNullException();
                                }

                                stack.Peek().AddStructuredValue(lang, value);
                                break;
                            }
                        case "Name":
                            {
                                //string lang = StaxStructureUtil.getLangLocale(reader);
                                string lang = StaxStructureUtil.GetLangLocale(reader) ?? "en";
                                string value = reader.GetElementText() ?? "N/A";
                                if (stack.Peek() == null)
                                {
                                    throw new ArgumentNullException(nameof(stack));
                                }
                                stack.Peek().SetValue(lang + "" + value);
                            
                                break;
                            }
                        case "Annotations":
                            {
                                if (stack.Count > 0)
                                {
                                    if (stack.Peek() == null)
                                    {
                                        throw new ArgumentNullException(nameof(stack));
                                    }
                                    StaxAnnotableUtilV3.ProcessAnnotations(stack.Peek(), reader);
                                }                            
                                break;
                            }
                        case "StructuredText":
                            {
                                break;
                            }
                    }
                }                
                else
                {
                    if ("Attribute".Equals(reader.ElementName))
                    {
                        IReportedMetadataAttributeMutableObject last = stack.Pop();
                        if (stack.Count == 0)
                        {
                            return last;
                        }
                    }
                }
            } while (reader.MoveNextNode());
        
            throw new SdmxSyntaxException("Could not find end of attribute");
        }

    }
}