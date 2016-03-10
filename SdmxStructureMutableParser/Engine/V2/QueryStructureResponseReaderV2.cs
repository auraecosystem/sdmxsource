// -----------------------------------------------------------------------
// <copyright file="QueryStructureResponseReaderV2.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Engine.V2
{
    using System.Xml;

    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxStructureMutableParser.Model;
    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     The query structure response reader v 2.
    /// </summary>
    internal class QueryStructureResponseReaderV2 : RegistryInterfaceReaderBaseV2
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryStructureResponseReaderV2" /> class.
        /// </summary>
        /// <param name="namespaces">
        ///     The namespaces.
        /// </param>
        public QueryStructureResponseReaderV2(SdmxNamespaces namespaces)
            : base(namespaces)
        {
        }

        /// <summary>
        ///     Read contents.
        /// </summary>
        /// <param name="reader">
        ///     The reader.
        /// </param>
        /// <param name="rootObject">
        ///     The root object.
        /// </param>
        protected override void ReadContents(XmlReader reader, IRegistryInfo rootObject)
        {
            base.ReadContents(reader, o => this.HandleChildElements(this.RegistryInterface.QueryStructureResponse, o));
        }

        /// <summary>
        ///     Handle QueryStructureResponse Child elements
        /// </summary>
        /// <param name="parent">
        ///     The parent QueryStructureResponseBean object
        /// </param>
        /// <param name="localName">
        ///     The name of the current xml element
        /// </param>
        /// <returns>
        ///     The <see cref="StructureReaderBaseV20.ElementActions" />.
        /// </returns>
        private ElementActions HandleChildElements(IQueryStructureResponseInfo parent, object localName)
        {
            ElementActions actions = null;
            if (NameTableCache.IsElement(localName, ElementNameTable.StatusMessage))
            {
                IStatusMessageInfo status = this.CreateStatusMessage();
                parent.StatusMessage = status;
                actions = this.AddSimpleAction(status, this.HandleTextChildElement);
            }
            else
            {
                if (parent.Structure == null)
                {
                    var structure = new MutableObjectsImpl();
                    parent.Structure = structure;
                }

                this.HandleTopLevelBase(parent.Structure, localName);
            }

            return actions;
        }

        /////// </summary>
        ///////     The initialize type switch.

        /////// <summary>
        ////private void InitializeTypeSwitch()
        ////{
        ////    // add text only element handlers
        ////    this.AddHandleText<IStatusMessageInfo>(this.HandleTextChildElement);

        ////    // add element handlers
        ////    this.AddHandleElement<IQueryStructureResponseInfo>(this.HandleChildElements);
        ////}
    }
}