// -----------------------------------------------------------------------
// <copyright file="SdmxException.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class SdmxException : BaseUncheckedException
    {
        private string serverErrorCode;

        public SdmxException(string errorMessage, string errorCode) :base(errorMessage)
        {
            this.serverErrorCode = errorCode;
        }

        public SdmxException(String errorMessage, SdmxErrorCode errorCode)
            : base(errorMessage)
        {
            
            this.ErrorCode = errorCode;
        }

        public string ServerErrorCode
        {
            get { return serverErrorCode; }
        }

        public override string ErrorType
        {
            get
            {
                return "SdmxException";
            }
        }
    }
}
