namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist
{
    public interface IGeoGridCodeMutableObject : ICodeMutableObject
    {
        /// <summary>
        ///   Sets or Gets the value used to align the code to one cell in the grid
        /// </summary>
        string GeoCell {  get; set; }
    }

}
