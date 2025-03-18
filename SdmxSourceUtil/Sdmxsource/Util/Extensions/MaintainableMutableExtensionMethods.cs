using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

namespace Org.Sdmxsource.Util.Extensions
{
    /// <summary>
    ///  Extension Methods
    /// </summary>
    public static class MaintainableMutableExtensionMethods
    {

        /// <summary>
        ///   The If-Modified-Since request HTTP header check if it has been last modified after the given date. 
        ///   If the resource has not been modified, it throws an <see cref="SdmxNotImplementedException"/>
        /// </summary>
        /// <param name="objects"></param>       
        /// <exception cref="SdmxNotModifiedException"></exception>
        public static void CheckIfNotModified<T>(this T objects) where T : ISet<IMaintainableMutableObject>
        {
            if (HeaderScope.IfModifiedSince.HasValue)
            {
                bool isModified = false;
                
                foreach (var obj in objects)
                {
                    if (obj.LastModified.HasValue && obj.LastModified.Value > HeaderScope.IfModifiedSince)
                    {
                        isModified = true;                        
                        break;
                    }
                }

                if (!isModified)
                {
                    throw new SdmxNotModifiedException($"The requested data have not been modified", HeaderScope.DataLastUpdate);
                }
            }
        }
    }
}
