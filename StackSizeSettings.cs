using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;

namespace DSPMultiplyStackSize
{
    // Preserve the JSON object format used by the original mod (item ID -> absolute stack size).
    internal static class StackSizeSettings
    {
        private static DataContractJsonSerializer CreateSerializer()
        {
            return new DataContractJsonSerializer(typeof(Dictionary<string, int>), new DataContractJsonSerializerSettings { UseSimpleDictionaryFormat = true });
        }

        public static Dictionary<int, int> Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json.Trim() == "\"{}\"" || json.Trim() == "null")
                return new Dictionary<int, int>();

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var values = (Dictionary<string, int>)CreateSerializer().ReadObject(stream);
                var result = new Dictionary<int, int>();
                foreach (var pair in values)
                {
                    if (int.TryParse(pair.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) && id > 0 && pair.Value > 0)
                        result[id] = pair.Value;
                }
                return result;
            }
        }

        public static string Serialize(Dictionary<int, int> values)
        {
            var serialized = values.ToDictionary(pair => pair.Key.ToString(CultureInfo.InvariantCulture), pair => pair.Value);
            using (var stream = new MemoryStream())
            {
                CreateSerializer().WriteObject(stream, serialized);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public static Dictionary<int, int> Load(string path)
        {
            return File.Exists(path) ? Deserialize(File.ReadAllText(path)) : new Dictionary<int, int>();
        }

        public static void Save(string path, Dictionary<int, int> values)
        {
            File.WriteAllText(path, Serialize(values));
        }
    }
}
