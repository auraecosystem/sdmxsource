namespace Org.Sdmxsource.Translator
{
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// 
    /// </summary>
    public interface ITranslator
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="textTypeWrapperList"></param>
        /// <returns></returns>
        string GetTranslation(IList<ITextTypeWrapper> textTypeWrapperList);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cultureInfoDictionary"></param>
        /// <returns></returns>
        string GetTranslation(IDictionary<CultureInfo, string> cultureInfoDictionary);
    }
}
