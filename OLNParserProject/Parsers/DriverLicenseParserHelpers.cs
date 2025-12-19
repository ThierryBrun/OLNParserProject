using System.Globalization;

namespace OLNParserTestProject
{
    public static partial class DriverLicenseParser
    {
        // Example, Parse line like:
        // "RAC/W    SEX/M  EYE/Green    HAI/Brown     HGT/510      WGT/200"
        
        private static Dictionary<string, string> ParseKeyValueRun(string line)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(line))
                return dict;

            int i = 0;
            int len = line.Length;

            while (i < len)
            {
                // Skip leading spaces
                while (i < len && char.IsWhiteSpace(line[i]))
                    i++;

                if (i >= len)
                    break;

                // Read key until '/'
                int keyStart = i;
                int slashPos = -1;
                while (i < len)
                {
                    if (line[i] == '/')
                    {
                        slashPos = i;
                        break;
                    }
                    i++;
                }

                if (slashPos == -1)
                    break; // no more key/value

                var key = line.Substring(keyStart, slashPos - keyStart).Trim();
                i = slashPos + 1; // move past '/'

                // Skip whitespace before value
                while (i < len && char.IsWhiteSpace(line[i]))
                    i++;

                int valueStart = i;

                // Scan until we detect the start of a *new* key or reach end-of-line
                while (i < len)
                {
                    if (line[i] == ' ')
                    {
                        int temp = i;
                        // Skip spaces
                        while (temp < len && line[temp] == ' ')
                            temp++;

                        int candidateStart = temp;
                        if (candidateStart < len && char.IsUpper(line[candidateStart]))
                        {
                            // We *might* be at a new key (e.g. 'SEX/M' or 'ELIG DATE/...')
                            int cursor = candidateStart;
                            bool plausibleKey = true;
                            bool foundSlash = false;

                            while (cursor < len)
                            {
                                if (line[cursor] == '/')
                                {
                                    foundSlash = true;
                                    break;
                                }

                                if (!(char.IsUpper(line[cursor]) || line[cursor] == ' '))
                                {
                                    plausibleKey = false;
                                    break;
                                }

                                cursor++;
                            }

                            if (plausibleKey && foundSlash)
                            {
                                // Value ends before the spaces 
                                var value = line.Substring(valueStart, i - valueStart).Trim();
                                if (!string.IsNullOrEmpty(key))
                                    dict[key] = value;

                                // Continue with next key from candidateStart
                                i = candidateStart;
                                goto ContinueOuter;
                            }
                        }
                    }

                    i++;
                }

                // If we reach here we hit end-of-line; value is rest of line
                if (valueStart < len)
                {
                    var value = line.Substring(valueStart).Trim();
                    if (!string.IsNullOrEmpty(key))
                        dict[key] = value;
                }

                break;

            ContinueOuter:
                ;
            }

            return dict;
        }

        private static DateTime? ParseDateFlexible(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            raw = raw.Trim();

            // try a couple of common date formats explicitly first
            string[] formats =
            {
                "MM/dd/yyyy",
                "M/d/yyyy",
                "yyyy-MM-dd",
                "yyyyMMdd"
            };

            if (DateTime.TryParseExact(
                    raw,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var dt))
            {
                return dt;
            }

            // as a last resort, let DateTime try to parse it
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;

            return null;
        }

        private static string Get(Dictionary<string, string> dict, string key)
        {
            return dict.TryGetValue(key, out var v) ? v : "";
        }

        private static DateTime? ParseYyyyMMdd(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            raw = raw.Trim();
            if (raw == "00000000")
                return null;

            if (DateTime.TryParseExact(raw, "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dt))
            {
                return dt;
            }

            return null;
        }
    }
}