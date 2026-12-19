using System;
using System.Collections.Generic;
using System.IO;
using DSPMultiplyStackSize;

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL " + name);
    Console.WriteLine("PASS " + name);
}

var previous = StackSizeSettings.Deserialize("{\"1001\": 500, \"1210\": 200, \"9999\": 1}");
Check(previous.Count == 3 && previous[1001] == 500 && previous[1210] == 200, "legacy JSON dictionary");
Check(StackSizeSettings.Deserialize("\"{}\"").Count == 0, "legacy quoted empty object");
Check(StackSizeSettings.Deserialize("{}").Count == 0, "empty object");
Check(StackSizeSettings.Deserialize("{\"1001\":0,\"-1\":500,\"bogus\":100,\"1210\":200}").Count == 1, "reject invalid override values and IDs");
string json = StackSizeSettings.Serialize(previous);
var roundtrip = StackSizeSettings.Deserialize(json);
Check(roundtrip.Count == 3 && roundtrip[9999] == previous[9999] && roundtrip[1210] == previous[1210], "JSON round trip");
var path = Path.GetTempFileName();
try
{
    StackSizeSettings.Save(path, previous);
    Check(StackSizeSettings.Load(path)[1001] == 500, "file save/load");
}
finally { File.Delete(path); }
Check(StackSizeMath.MultiplyStackSize(100, 5) == 500, "default multiplier");
Check(StackSizeMath.MultiplyStackSize(0, 5) == 0, "non-stackable items unchanged");
Check(StackSizeMath.MultiplyStackSize(100, 0) == 100, "invalid multiplier falls back to one");
Check(StackSizeMath.MultiplyStackSize(int.MaxValue, 5) == int.MaxValue, "integer overflow clamp");
