// -----------------------------------------------------------------------
// <copyright file="CodelistRefAssembler.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The codelist ref bean assembler.
    /// </summary>
    public class CodelistRefAssembler : AbstractAssembler, IAssembler<IncludedCodelistReferenceType, ICodelistRef>
    {
        /// <summary>
        ///     Assemble from <paramref name="assembleFrom" /> into <paramref name="assembleInto" />.
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from.
        /// </param>
        public virtual void Assemble(IncludedCodelistReferenceType assembleInto, ICodelistRef assembleFrom)
        {
            // Populate it from inherited super
            ICrossReference codelistReference = assembleFrom.CodelistReference;
            if (codelistReference != null)
            {
                var codelistRefType = new CodelistRefType();
                assembleInto.SetTypedRef(codelistRefType);
                this.SetReference(codelistRefType, codelistReference);
            }

            // Populate it using this class's specifics
            string value = assembleFrom.Alias;
            if (!string.IsNullOrWhiteSpace(value))
            {
                assembleInto.alias = assembleFrom.Alias;
            }
        }
    }
}