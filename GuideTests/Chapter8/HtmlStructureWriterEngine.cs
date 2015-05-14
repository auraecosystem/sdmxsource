// -----------------------------------------------------------------------
// <copyright file="HtmlStructureWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2015-05-14
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace GuideTests.Chapter8
{
    using System.Globalization;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    public class HtmlStructureWriterEngine : IStructureWriterEngine
    {
        private readonly TextWriter _writer;

        public HtmlStructureWriterEngine(Stream stream)
        {
            this._writer = new StreamWriter(stream);
            this.PrintHtmlTable();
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
        private void Close()
        {
            this._writer.WriteLine("</table>");
            this._writer.Close();
        }
        private void PrintMaintainable(IMaintainableObject maintainableObject)
        {
            this._writer.WriteLine("<tr><td>{0}</td>", maintainableObject.AgencyId);
            this._writer.WriteLine("<td>{0}</td>", maintainableObject.AgencyId);
            this._writer.WriteLine("<td>{0}</td>", maintainableObject.StructureType.StructureType);
            this._writer.WriteLine("<td>{0}</td>", maintainableObject.Name);
            this._writer.WriteLine("<td>{0}</td>", maintainableObject.IdentifiableComposites.Count.ToString(CultureInfo.InvariantCulture));
            this._writer.WriteLine("</tr>");
        }
        private void PrintHtmlTable()
        {
            this._writer.WriteLine("<table border='1' width='100%' id='output'>");
            this._writer.WriteLine("<th>Agency Id</th>");
            this._writer.WriteLine("<th>Structure Type</th>");
            this._writer.WriteLine("<th>Structure Name</th>");
            this._writer.WriteLine("<th># Identifiable Composites</th>");
        }
    }
}