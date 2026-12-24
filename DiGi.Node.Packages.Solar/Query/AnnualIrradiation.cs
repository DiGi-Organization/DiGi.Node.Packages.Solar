using DiGi.GIS.Classes;
using System.Collections.Generic;

namespace DiGi.Node.Packages.Solar
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the solar radiation a building receives in a year for each square metre of its receiving surfaces: the energy of all of them over their area, with shading.
        /// </summary>
        /// <param name="buildingSolarRadiationResult">The result of the building at one radius.</param>
        /// <returns>The value in kWh/m², or null when there is no surface with an area or the value is no number.</returns>
        public static double? AnnualIrradiation(this BuildingSolarRadiationResult? buildingSolarRadiationResult)
        {
            double area = 0;
            double energy = 0;
            foreach (SurfaceSolarRadiation surfaceSolarRadiation in buildingSolarRadiationResult?.SurfaceSolarRadiations ?? (IEnumerable<SurfaceSolarRadiation>)[])
            {
                area += surfaceSolarRadiation.Area;
                energy += surfaceSolarRadiation.Energy;
            }

            double result = energy / area;
            return area > 0 && double.IsFinite(result) ? result : null;
        }
    }
}
