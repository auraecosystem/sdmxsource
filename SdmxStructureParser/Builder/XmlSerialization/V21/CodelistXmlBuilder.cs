// -----------------------------------------------------------------------
// <copyright file="CodelistXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The codelist xml bean builder.
    /// </summary>
    public class CodelistXmlBuilder : ItemSchemeAssembler, IBuilder<CodelistType, ICodelistObject>
    {
        /// <summary>
        ///     The code bean assembler bean.
        /// </summary>
        private readonly CodeAssembler _codeAssemblerBean = new CodeAssembler();

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="CodelistType" />.
        /// </returns>
        public virtual CodelistType Build(ICodelistObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new CodelistType();

            if (buildFrom.Partial)
            {
                builtObj.isPartial = true;
            }

            // Populate it from inherited super
            this.AssembleItemScheme(builtObj, buildFrom);

            // Populate it using this class's specifics
            IList<ICode> codes = buildFrom.Items;
            if (codes.Count > 0)
            {
                foreach (ICode codeBean in codes)
                {
                    var newCode = new Code();
                    builtObj.Item.Add(newCode);
                    this._codeAssemblerBean.Assemble(newCode.Content, codeBean);
                }
            }

            return builtObj;
        }
    }
}