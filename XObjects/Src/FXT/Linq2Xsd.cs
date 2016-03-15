// -----------------------------------------------------------------------
// <copyright file="Linq2Xsd.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of XObjects.
//     XObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     XObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with XObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Xml.Fxt
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public static class FxtLinq2XsdInterpreter
    {
        public static FxtLog Run(XmlSchemaSet schemas, XElement trafo)
        {
            return FxtInterpreter.Run(schemas, trafo, interpret);
        }

        private static void interpret(XmlSchemaSet schemas, XElement trafo, FxtLog log, List<IFxtTransformation> trafos)
        {
            foreach (var child in trafo.Elements())
            {
                if (child.Name == FxtInterpreter.FxtNs + "Deanonymize" && child.Elements().Count() == 0)
                {
                    bool strict = (bool?)child.Attribute("strict") ?? false;
                    foreach (var x in schemas.Deanonymize(new FxtScope(), strict, log))
                    {
                        trafos.Add(x);
                    }

                    continue;
                }

                throw FxtInterpreter.ex;
            }
        }
    }
}