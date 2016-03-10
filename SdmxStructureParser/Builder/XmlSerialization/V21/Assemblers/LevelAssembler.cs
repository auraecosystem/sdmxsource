// -----------------------------------------------------------------------
// <copyright file="LevelAssembler.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

    /// <summary>
    ///     The level assembler.
    /// </summary>
    public class LevelAssembler : NameableAssembler, IAssembler<LevelType, ILevelObject>
    {
        /// <summary>
        ///     The text format assembler.
        /// </summary>
        private readonly TextFormatAssembler _textFormatAssembler = new TextFormatAssembler();

        /// <summary>
        ///     The assemble method. It assembles from <paramref name="assembleFrom" /> into <paramref name="assembleInto" />
        /// </summary>
        /// <param name="assembleInto">
        ///     The assemble into XSD object.
        /// </param>
        /// <param name="assembleFrom">
        ///     The assemble from SDMX Object.
        /// </param>
        public virtual void Assemble(LevelType assembleInto, ILevelObject assembleFrom)
        {
            var levels = new Stack<KeyValuePair<LevelType, ILevelObject>>();
            levels.Push(new KeyValuePair<LevelType, ILevelObject>(assembleInto, assembleFrom));

            while (levels.Count > 0)
            {
                KeyValuePair<LevelType, ILevelObject> pair = levels.Pop();
                assembleInto = pair.Key;
                assembleFrom = pair.Value;

                this.AssembleNameable(assembleInto, assembleFrom);
                if (assembleFrom.CodingFormat != null)
                {
                    var codingTextFormatType = new CodingTextFormatType();
                    assembleInto.CodingFormat = codingTextFormatType;
                    this._textFormatAssembler.Assemble(codingTextFormatType, assembleFrom.CodingFormat);
                }

                if (assembleFrom.ChildLevel != null)
                {
                    var levelType = new LevelType();
                    assembleInto.Level = levelType;
                    levels.Push(new KeyValuePair<LevelType, ILevelObject>(levelType, assembleFrom.ChildLevel));

                    ////this.Assemble(levelType, assembleFrom.ChildLevel);
                }
            }
        }
    }
}