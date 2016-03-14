// -----------------------------------------------------------------------
// <copyright file="CodelistSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist
{
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Util;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     CodelistSuperObject class
    /// </summary>
    public class CodelistSuperObject : MaintainableSuperObject, ICodelistSuperObject
    {
        /// <summary>
        /// The _log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(CodelistSuperObject));

        /// <summary>
        /// The _code value map
        /// </summary>
        private readonly IDictionary<string, ICodeSuperObject> _codeValueMap =
            new Dictionary<string, ICodeSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistSuperObject" /> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        public CodelistSuperObject(ICodelistObject codelist)
            : base(codelist)
        {
            _log.Debug("Create Codelist Super Bean");
            BuiltFrom = codelist;
            Codes = new List<ICodeSuperObject>();
            var allCodes = codelist.Items;
            if (allCodes != null)
            {
                var codeChildMap = new Dictionary<ICode, List<ICode>>();
                _log.Debug("Create code Child Map");
                foreach (var currentCode in allCodes)
                {
                    if (ObjectUtil.ValidString(currentCode.ParentCode))
                    {
                        var parent = codelist.GetCodeById(currentCode.ParentCode);

                        // Add the child to the parent to the key, and the child to the value
                        List<ICode> children;
                        codeChildMap.TryGetValue(parent, out children);
                        if (children == null)
                        {
                            children = new List<ICode>();
                            codeChildMap.Add(parent, children);
                        }

                        children.Add(currentCode);
                    }
                }

                _log.Debug("Map Created");

                foreach (var currentCode in allCodes)
                {
                    if (!ObjectUtil.ValidString(currentCode.ParentCode))
                    {
                        _log.Debug("Create Top Level Code Super Bean: " + currentCode.Id);
                        var code = new CodeSuperObject(this, currentCode, codeChildMap, null);
                        _log.Debug("Create Top Level Code Super Bean Created: " + currentCode.Id);
                        Codes.Add(code);
                    }
                }
            }

            BuildCodeValueMap(Codes);
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public ICodelistObject BuiltFrom { get; private set; }

        /// <summary>
        /// Gets the codes in this codelist. As codes are hierarchical only the top level codes, with no parents, will be
        /// returned.
        /// </summary>
        /// <value>
        /// the codes in this codelist.
        /// </value>
        public IList<ICodeSuperObject> Codes { get; private set; }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                return returnSet;
            }
        }

        /// <summary>
        /// Iterates through the code hierarchy and returns the ICodeSuperObject that has the same id as that supplied.
        /// </summary>
        /// <param name="id">the id of a ICodeSuperObject to search for.</param>
        /// <returns>
        /// the matching ICodeSuperObject or null if there was no match.
        /// </returns>
        public ICodeSuperObject GetCodeByValue(string id)
        {
            return _codeValueMap[id];
        }

        /// <summary>
        /// Builds the code value map.
        /// </summary>
        /// <param name="codes">The codes.</param>
        private void BuildCodeValueMap(IList<ICodeSuperObject> codes)
        {
            foreach (var currentCode in codes)
            {
                if (currentCode.HasChildren())
                {
                    BuildCodeValueMap(currentCode.Children);
                }

                _codeValueMap.Add(currentCode.Id, currentCode);
            }
        }
    }
}