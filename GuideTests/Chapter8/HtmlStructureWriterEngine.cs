// -----------------------------------------------------------------------
// <copyright file="HtmlStructureWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2015-05-14
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of GuideTests.
//     GuideTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     GuideTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with GuideTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System.IO;

using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace GuideTests.Chapter8
{
    public class HtmlStructureWriterEngine : IStructureWriterEngine
    {
        private readonly TextWriter _writer;

        public HtmlStructureWriterEngine(Stream stream)
        {
            _writer = new StreamWriter(stream);
            PrintHtmlTable();
        }

        public void WriteStructure(IMaintainableObject maintainableObject)
        {
            PrintMaintainable(maintainableObject);
            Close();
        }

        public void WriteStructures(ISdmxObjects sdmxObjects)
        {
            foreach (var maintainableObject in sdmxObjects.GetAllMaintainables())
            {
                PrintMaintainable(maintainableObject);
            }

            Close();
        }

        public void Dispose()
        {
           Dispose(true); 
        }

        protected virtual void Dispose(bool managed)
        {
            if (managed)
            {
                _writer.Dispose();
            }
        }
	
        private void Close()
        {
            _writer.WriteLine("</table>");
            _writer.Close();
        }

        private void PrintMaintainable(IMaintainableObject maintainableObject)
        {
            _writer.WriteLine("<tr><td>{0}</td>", maintainableObject.AgencyId);
            _writer.WriteLine("<td>{0}</td>", maintainableObject.StructureType.StructureType);
            _writer.WriteLine("<td>{0}</td>", maintainableObject.Name);
            _writer.WriteLine("<td>{0}</td>", maintainableObject.IdentifiableComposites.Count);
            _writer.WriteLine("</tr>");
        }

        private void PrintHtmlTable()
        {
            _writer.WriteLine("<table border='1' width='100%' id='output'>");
            _writer.WriteLine("<th>Agency Id</th>");
            _writer.WriteLine("<th>Structure Type</th>");
            _writer.WriteLine("<th>Structure Name</th>");
            _writer.WriteLine("<th># Identifiable Composites</th>");
        }
    }
}
