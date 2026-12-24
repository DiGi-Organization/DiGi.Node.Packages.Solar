using DiGi.GIS.PostgreSQL.Solar.Classes;
using System;
using System.Text.Json;

namespace DiGi.Node.Packages.Solar
{
    public static partial class Create
    {
        /// <summary>
        /// Makes the options of the solve from the parameters of the job, checked against the rules of the schema in <c>NodePackage.json</c>.
        /// <para><c>countyIds</c>, <c>skipExisting</c> and <c>tileSize</c> are checked and not used: the server applies them when it makes the tiles.</para>
        /// </summary>
        /// <param name="parametersJson">The parameters as JSON text.</param>
        /// <returns>The options with the defaults for what is missing, or null when a parameter is unknown, of another type or out of range, or <c>countyIds</c> is missing.</returns>
        public static BuildingSolarRadiationSolveOptions? BuildingSolarRadiationSolveOptions(string? parametersJson)
        {
            if (string.IsNullOrWhiteSpace(parametersJson))
            {
                return null;
            }

            JsonDocument jsonDocument;
            try
            {
                jsonDocument = JsonDocument.Parse(parametersJson);
            }
            catch (JsonException)
            {
                return null;
            }

            // A whole number may be written as 50.0, as in the check of the server.
            static bool TryGetInteger(JsonElement jsonElement, int min, int max, out int value)
            {
                bool result = jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetDouble(out double number) && number >= min && number <= max && number == Math.Floor(number);
                value = result ? (int)jsonElement.GetDouble() : 0;
                return result;
            }

            using (jsonDocument)
            {
                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                BuildingSolarRadiationSolveOptions result = new() { Radii = [0, 50, 100] };
                bool hasCountyIds = false;
                foreach (JsonProperty jsonProperty in jsonDocument.RootElement.EnumerateObject())
                {
                    JsonElement jsonElement = jsonProperty.Value;
                    int value;
                    switch (jsonProperty.Name)
                    {
                        case "countyIds":
                            if (jsonElement.ValueKind != JsonValueKind.Array || jsonElement.GetArrayLength() is 0 or > 50)
                            {
                                return null;
                            }

                            foreach (JsonElement jsonElement_CountyId in jsonElement.EnumerateArray())
                            {
                                if (!TryGetInteger(jsonElement_CountyId, int.MinValue, int.MaxValue, out _))
                                {
                                    return null;
                                }
                            }

                            hasCountyIds = true;
                            break;

                        case "radii":
                            if (jsonElement.ValueKind != JsonValueKind.Array || jsonElement.GetArrayLength() == 0)
                            {
                                return null;
                            }

                            result.Radii = [];
                            foreach (JsonElement jsonElement_Radius in jsonElement.EnumerateArray())
                            {
                                if (!TryGetInteger(jsonElement_Radius, 0, 500, out value))
                                {
                                    return null;
                                }

                                result.Radii.Add(value);
                            }

                            break;

                        case "skipExisting" when jsonElement.ValueKind is JsonValueKind.True or JsonValueKind.False:
                        case "tileSize" when TryGetInteger(jsonElement, 50, 1000, out _):
                            break;

                        case "buildingCountMax" when jsonElement.ValueKind == JsonValueKind.Null:
                            result.BuildingCountMax = null;
                            break;

                        case "buildingCountMax" when TryGetInteger(jsonElement, 1, int.MaxValue, out value):
                            result.BuildingCountMax = value;
                            break;

                        case "buildingBatchSize" when TryGetInteger(jsonElement, 10, 1000, out value):
                            result.BuildingBatchSize = value;
                            break;

                        case "receiverCountMax" when TryGetInteger(jsonElement, int.MinValue, int.MaxValue, out value):
                            result.ReceiverCountMax = value;
                            break;

                        case "casterTriangleCountMax" when TryGetInteger(jsonElement, int.MinValue, int.MaxValue, out value):
                            result.CasterTriangleCountMax = value;
                            break;

                        case "maxDegreeOfParallelism" when TryGetInteger(jsonElement, 0, int.MaxValue, out value):
                            // The job may run on any machine, so more than this one has means all of it.
                            result.MaxDegreeOfParallelism = Math.Min(value, Environment.ProcessorCount);
                            break;

                        default:
                            return null;
                    }
                }

                return hasCountyIds ? result : null;
            }
        }
    }
}
