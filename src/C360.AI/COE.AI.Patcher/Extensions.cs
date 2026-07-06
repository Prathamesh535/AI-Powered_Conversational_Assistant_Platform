using System.Diagnostics;
using System.IO;

namespace COE.AI.Patcher
{
    public static class Extensions
    {
        internal static void Log(this TextWriter textWriter, string message)
        {
            Trace.WriteLine(message);
            textWriter.WriteLine(message);
        }
    }
}
