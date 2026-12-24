using DiGi.GIS.Classes;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace DiGi.Node.Packages.Solar
{
    public static partial class Create
    {
        /// <summary>
        /// Makes the map file of a tile: a line for each solved building, with its value at the largest radius it was solved for, where the shading is most complete.
        /// <para>A building is left out when it has no value, or when its reference holds a comma, a quote or a line break: one such line would make the server refuse the whole output.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationTileResult">The results of the tile.</param>
        /// <returns>The text as <c>text/csv</c>, the numbers in invariant culture, or null when there is no result.</returns>
        public static string? MapText(this BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult)
        {
            if (buildingSolarRadiationTileResult is null)
            {
                return null;
            }

            StringBuilder stringBuilder = new();
            stringBuilder.Append(Constants.MapFile.Header).Append('\n');

            List<BuildingSolarRadiationResult> buildingSolarRadiationResults = buildingSolarRadiationTileResult.GetBuildingSolarRadiationResults(false) ?? [];
            foreach (IGrouping<(int CountyId, string? Reference), BuildingSolarRadiationResult> grouping in buildingSolarRadiationResults.GroupBy(x => (x.CountyId, x.Reference)))
            {
                string? reference = grouping.Key.Reference;
                if (string.IsNullOrWhiteSpace(reference) || reference.IndexOfAny([',', '"', '\r', '\n']) >= 0 || grouping.MaxBy(x => x.Radius).AnnualIrradiation() is not double annualIrradiation)
                {
                    continue;
                }

                stringBuilder.Append(CultureInfo.InvariantCulture, $"{grouping.Key.CountyId},{reference},{annualIrradiation}").Append('\n');
            }

            return stringBuilder.ToString();
        }
    }
}
