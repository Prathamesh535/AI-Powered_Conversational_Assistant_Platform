using System;
using System.Linq;
using System.Reflection;

namespace COE.AI.Patcher
{
    public class Patcher
    {
        public void Execute(string patch, params string[] inputs)
        {
            System.Diagnostics.Trace.TraceInformation("PATCHING STARTED!");

            var methodInfo = Assembly.GetExecutingAssembly()
              .GetTypes()
              .SelectMany(t => t.GetMethods())
              .SingleOrDefault(m => m.GetCustomAttributes(typeof(PatchAttribute), false)
                                      .Cast<PatchAttribute>()
                                      .SingleOrDefault(a => a.Name.Equals(patch, StringComparison.InvariantCultureIgnoreCase)) != null);

            if (methodInfo != null)
            {

                var attr = methodInfo.GetCustomAttributes(typeof(PatchAttribute), false)
                                        .Cast<PatchAttribute>()
                                        .SingleOrDefault(a => a.Name.Equals(patch, StringComparison.InvariantCultureIgnoreCase));

                if (string.IsNullOrEmpty(attr.Message))
                {
                    System.Diagnostics.Trace.TraceError("Missing patch message. Add patch message for verification and try again.");
                    return;
                }

                System.Diagnostics.Trace.TraceInformation("Found method {0} for patch {1}.", methodInfo.Name, patch);
#if DEBUG
                Console.WriteLine("This will apply patch '{0}'. Continue (Y/N)?", attr.Message);

                if (Console.ReadLine().Equals("y", StringComparison.InvariantCultureIgnoreCase))
                {
                    this.Execute(methodInfo, inputs);
                }
                else
                {
                    System.Diagnostics.Trace.TraceInformation("PATCHING SKIPPED!");
                }
#else
                  this.Execute(methodInfo, inputs);
#endif
            }
        }

        private void Execute(MethodInfo methodInfo, string[] inputs)
        {
            try
            {
                var patchInstance = Activator.CreateInstance(methodInfo.DeclaringType) as Patches.Patch;
                methodInfo.Invoke(patchInstance, null);

                System.Diagnostics.Trace.TraceInformation("PATCH APPLIED!");
                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceInformation("PATCH failed!");
                System.Diagnostics.Trace.TraceInformation("The error was {0}", ex.ToString());
                return;
            }
        }
    }
}
