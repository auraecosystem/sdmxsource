// -----------------------------------------------------------------------
// <copyright file="IReadableDataLocationFactory.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Factory
{
    using System;
    using System.IO;


    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// Used to create ReadableDataLocations from various sources of information
    /// </summary>
    public interface IReadableDataLocationFactory
    {
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL) 
        /// </summary>
        /// <param name="uriStr"></param>
        /// <returns></returns>
        IReadableDataLocation GetReadableDataLocation(String uriStr);
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL) 
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        IReadableDataLocation GetReadableDataLocation(byte[] bytes);
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL) 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        IReadableDataLocation GetReadableDataLocation(FileStream file);
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL) 
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        IReadableDataLocation GetReadableDataLocation(Uri url);
        /// <summary>
        /// Create a readable data location from a String, this may represent a URI (file or URL) 
        /// </summary>
        /// <param name="streamReader"></param>
        /// <returns></returns>
        IReadableDataLocation GetReadableDataLocation(StreamReader streamReader);
    }
}
