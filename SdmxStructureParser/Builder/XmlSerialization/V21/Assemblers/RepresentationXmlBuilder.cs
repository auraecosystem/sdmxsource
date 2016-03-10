// -----------------------------------------------------------------------
// <copyright file="RepresentationXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The representation xml bean builder.
    /// </summary>
    /// <typeparam name="TRepresenation">
    ///     The concrete representation type
    /// </typeparam>
    public class RepresentationXmlBuilder<TRepresenation> : AbstractAssembler, 
                                                            IAssembler<TRepresenation, IRepresentation>
        where TRepresenation : RepresentationType, new()
    {
        /// <summary>
        ///     The text format assembler.
        /// </summary>
        private readonly TextFormatAssembler _textFormatAssembler = new TextFormatAssembler();

        /// <summary>
        ///     The assemble.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(TRepresenation assembleInto, IRepresentation assembleFrom)
        {
            if (assembleFrom.Representation != null)
            {
                var itemSchemeRefType = new ItemSchemeReferenceType();
                assembleInto.Enumeration = itemSchemeRefType;
                var schemeRefType = new ItemSchemeRefType();
                itemSchemeRefType.SetTypedRef(schemeRefType);
                this.SetReference(schemeRefType, assembleFrom.Representation);
                if (assembleFrom.TextFormat != null)
                {
                    var codededTextFormatType = new CodededTextFormatType();
                    this._textFormatAssembler.Assemble(codededTextFormatType, assembleFrom.TextFormat);
                    assembleInto.EnumerationFormat = codededTextFormatType;
                }
            }
            else if (assembleFrom.TextFormat != null)
            {
                this._textFormatAssembler.Assemble(assembleInto.AddNewTextFormatType(), assembleFrom.TextFormat);
            }
        }
    }
}