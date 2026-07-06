using Newtonsoft.Json;
using System;
using System.IO;

namespace COE.AI.Patcher.Patches
{
    public class Patch
    {
        protected JsonSerializerSettings ArraySerializerSetting = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.Auto };

        protected JsonSerializerSettings serializerSetting = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.Auto, ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor };

        protected TextWriter GetTextWriter(string patchName)
        {
            var driveName = "C:\\";
            // For each of the computer's drives..
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                {
                    driveName = drive.Name;
                    Console.WriteLine($"Writing logs to drive {driveName}");
                    break;
                }
            }

            DirectoryInfo di = Directory.CreateDirectory($"{driveName}\\Patch Logs\\");
            TextWriter txtWriter = new StreamWriter($"{driveName}\\Patch Logs\\{patchName}_{DateTime.UtcNow.ToString("yyyy_MM_dd_HH_mm_ss")}.txt");
            txtWriter.Log($"Patch {patchName} Started On:{DateTime.UtcNow.ToString()}");
            return txtWriter;
        }
    }
}
