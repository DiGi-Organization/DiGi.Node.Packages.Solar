namespace DiGi.Node.Packages.Solar.Constants
{
    /// <summary>
    /// The map file of the step. Its columns are those the manifest declares.
    /// </summary>
    public static class MapFile
    {
        /// <summary>
        /// The header: the county part, the building and the one value, in kWh/m² per year.
        /// </summary>
        public const string Header = "countyId,reference,annualIrradiation";

        /// <summary>
        /// The name of the file.
        /// </summary>
        public const string Name = "map.csv";
    }
}
