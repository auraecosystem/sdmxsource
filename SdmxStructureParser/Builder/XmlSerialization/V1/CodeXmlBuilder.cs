// -----------------------------------------------------------------------
// <copyright file="CodeXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V1
{
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The code xml bean builder.
    /// </summary>
    public class CodeXmlBuilder : AbstractBuilder, IBuilder<CodeType, ICode>
    {
        /// <summary>
        ///     Initializes static members of the <see cref="CodeXmlBuilder" /> class.
        /// </summary>
        static CodeXmlBuilder()
        {
            Log = LogManager.GetLogger(typeof(CodeXmlBuilder));
        }

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="CodeType" />.
        /// </returns>
        public virtual CodeType Build(ICode buildFrom)
        {
            var builtObj = new CodeType();

            // IN VERSION 1.0 THE CODE DESCRIPTION IS THE HUMAN READABLE CODE WORD, WE STORE THIS IN THE NAME FEILD (AS IN 2.1)
            IList<ITextTypeWrapper> collection = buildFrom.Names;
            if (ObjectUtil.ValidCollection(collection))
            {
                builtObj.Description = this.GetTextType(buildFrom.Names);
            }

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            string str0 = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(str0))
            {
                builtObj.value = buildFrom.Id;
            }

            return builtObj;
        }
    }
}