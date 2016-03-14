// -----------------------------------------------------------------------
// <copyright file="CodelistMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     CodelistMutableSuperObject class
    /// </summary>
    public class CodelistMutableSuperObject : MaintainableMutableSuperObject, ICodelistMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistMutableSuperObject" /> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        public CodelistMutableSuperObject(ICodelistSuperObject codelist)
            : base(codelist)
        {
            if (codelist.Codes != null)
            {
                Codes = new List<ICodeMutableSuperObject>();
                foreach (var codeSuperObject in codelist.Codes)
                {
                    Codes.Add(new CodeMutableSuperObject(this, codeSuperObject, null));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistMutableSuperObject" /> class.
        /// </summary>
        public CodelistMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the codes.
        /// </summary>
        public IList<ICodeMutableSuperObject> Codes { get; private set; }
    }
}