/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
/**
 * 
 */

using System.Collections.Generic;
using log4net;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Util;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist
{
    /// <summary>
    /// CodelistSuperObject
    /// </summary>
    public class CodelistSuperObject : MaintainableSuperObject, ICodelistSuperObject
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof (CodelistSuperObject));
        private readonly IDictionary<string, ICodeSuperObject> _codeValueMap = new Dictionary<string, ICodeSuperObject>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CodelistSuperObject"/> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        public CodelistSuperObject(ICodelistObject codelist) : base(codelist)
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

                        //Add the child to the parent to the key, and the child to the value
                        List<ICode> children;
                        codeChildMap.TryGetValue(parent,out children);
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


        public ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                var returnSet = base.CompositeObjects;
                returnSet.Add(BuiltFrom);
                return returnSet;
            }
        }

        public ICodelistObject BuiltFrom { get; private set; }

        public IList<ICodeSuperObject> Codes { get; private set; }

        public ICodeSuperObject GetCodeByValue(string id)
        {
            return _codeValueMap[id];
        }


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