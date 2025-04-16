// -----------------------------------------------------------------------
// <copyright file="GenericMetadataException.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.IO;
using Io.Fmr.Validation.Service.Report;
using log4net;
using Org.Sdmxsource.Sdmx.Api.Exception;

namespace Io.Fmr.Validation.Util
{
    public class GenericMetadataException : IExceptionHandler
    {
        private string _fullId;
        private List<Exception> _exceptions = new List<Exception>();
        private string _filename;
        private string _reportName;
        private static readonly Dictionary<string, IList<string>> _reportError = new Dictionary<string, IList<string>>();
        private const string OUTPUT_MSG = "Validation of the generic file failed, please check the errors in ";
        private static readonly ILog _logger = LogManager.GetLogger(typeof(GenericMetadataException));
        
        public void SetFilename(string filepath)
        {
            FileInfo f = new FileInfo(filepath);
            this._filename = f.Name;
        }

        public string Filename => _filename;     
     
        public string ReportName 
        {
            set => this._reportName = value + "Error-" + this._filename + ".json"; 
            get => _reportName;
        }
       
        public string FullId => _fullId;
        
        public bool HasErrors => _exceptions.Count > 0;
     
        public List<string> Errors
        {
            get
            {
                List<string> errorMessages = new List<string>();
                foreach (var entry in this._exceptions)
                {
                    errorMessages.Add(entry.Message);
                }
                return errorMessages;
            }
        }

        public void HandleException(Exception ex)
        {
            _exceptions.Add(ex);
        }

        public void HandleException(List<Exception> ex)
        {
            _exceptions = ex;
        }

        public void WriteError(Exception th, string label)
        {
            HandleException(th);
            WriteError(label);
        }

        public void WriteError(string label)
        {
            _reportError[label] = this.Errors;
            ReportName = label;
            MetadataValidationReportWriter report = new MetadataValidationReportWriter();
            try
            {
                using (FileStream fs = new FileStream(ReportName, FileMode.Create))
                {
                    report.WriteValidationReport(_reportError, fs);
                }
            }
            catch (FileNotFoundException ex)
            {
                throw new SdmxSyntaxException("Could not generate errors report.");
            }
        }

        public void LogFinalError()
        {
            _logger.Error(OUTPUT_MSG + ReportName);
        }
    }
}