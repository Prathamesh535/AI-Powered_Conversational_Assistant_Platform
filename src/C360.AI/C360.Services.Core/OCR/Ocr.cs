using C360.Services.Core.OCR.Models;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace C360.Services.Core.OCR
{
    public class Ocr
    {
        static readonly bool IsLocal = false;

        public static async Task<LicenseData> ReadFileUrl(string fileUrl)
        {
            Configuration configuration = new Configuration();
            ComputerVisionClient client = Authenticate(configuration.OCREndpoint, configuration.OCRSubscriptionKey);
            var fileStream = await RotateImage(client, fileUrl);

            // Read text from file stream.
            var textHeaders = await client.ReadInStreamAsync(fileStream);
            // After the request, get the operation location (operation ID)
            string operationLocation = textHeaders.OperationLocation;

            const int numberOfCharsInOperationId = 36;
            string operationId = operationLocation[^numberOfCharsInOperationId..];

            ReadOperationResult results;

            do
            {
                results = await client.GetReadResultAsync(Guid.Parse(operationId));
            }
            while ((results.Status == OperationStatusCodes.Running ||
                results.Status == OperationStatusCodes.NotStarted));

            var textUrlFileResults = results.AnalyzeResult.ReadResults;

            List<string> lines = new List<string>();

            foreach (ReadResult page in textUrlFileResults)
            {
                foreach (Line line in page.Lines)
                {
                    lines.Add(line.Text);
                }
            }

            var licenseData = ParseAndGetLicenseData(lines);
            return licenseData;
        }

        public static ComputerVisionClient Authenticate(string endpoint, string key)
        {
            ComputerVisionClient client =
              new ComputerVisionClient(new ApiKeyServiceClientCredentials(key))
              { Endpoint = endpoint };
            return client;
        }

        public static async Task<Stream> RotateImage(ComputerVisionClient client, string fileUrl)
        {
            using Stream fs = GetFileStream(fileUrl);
            Stream bitmapStream = new MemoryStream();
            fs.CopyTo(bitmapStream);
            fs.Seek(0, SeekOrigin.Begin);
            bitmapStream.Seek(0, SeekOrigin.Begin);

            OcrResult ocrResult = await client.RecognizePrintedTextInStreamAsync(true, fs);
            if (ocrResult.Orientation != "Up")
            {
                Bitmap bitmap;
                try
                {
                    bitmap = (Bitmap)Bitmap.FromStream(bitmapStream);
                }
                catch (Exception e)
                {
                    throw e;
                }

                if (ocrResult.Orientation == "Right")
                {
                    bitmap.RotateFlip(RotateFlipType.Rotate270FlipNone);
                }
                else if (ocrResult.Orientation == "Left")
                {
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                }
                else if (ocrResult.Orientation == "Down")
                {
                    bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                }

                Stream outputStream = new MemoryStream();

                bitmap.Save(outputStream, ImageFormat.Jpeg);
                outputStream.Seek(0, SeekOrigin.Begin);

                return outputStream;
            }

            return bitmapStream;
        }

        public static LicenseData ParseAndGetLicenseData(List<string> lines)
        {
            var sanitizedLines = SanitizeText(lines);

            LicenseData licenseData = new LicenseData
            {
                DriverName = GetDriverName(sanitizedLines),
                DateOfPayment = GetDateOnLastLine(sanitizedLines),
                PermitNumberSuffix = GetPermitNumberSuffix(sanitizedLines),
                PermitNumber = GetPermitNumber(sanitizedLines),
                Class = GetClass(sanitizedLines),
                Sex = GetSex(sanitizedLines),
                DateOfBirth = GetDateOnLastLine(sanitizedLines),
                Transaction = GetTransactionType(sanitizedLines),
                ExpiryDate = GetDateOnLastLine(sanitizedLines),
                IssueDate = GetDateOnLastLine(sanitizedLines)
            };

            var addressLines = GetAddressLines(sanitizedLines);

            licenseData.AddressLine1 = addressLines[0];
            licenseData.AddressLine2 = addressLines[1];
            licenseData.AddressLine3 = addressLines[2];

            return licenseData;
        }

        public static Stream GetFileStream(string url)
        {
            Stream fileStream;
            Bitmap bitmap;

            if (IsLocal)
            {
                fileStream = File.OpenRead(url);
            }
            else
            {
                using WebClient client = new WebClient();
                Console.WriteLine("Downloading file...");
                fileStream = client.OpenRead(url);
                Console.WriteLine("Finished downloading file...");
            }

            bitmap = (Bitmap)Bitmap.FromStream(fileStream);
            Stream bitmapStream = new MemoryStream();
            bitmap.Save(bitmapStream, ImageFormat.Jpeg);
            bitmapStream.Seek(0, SeekOrigin.Begin);

            return bitmapStream;
        }

        public static List<string> SanitizeText(List<string> lines)
        {
            List<string> unnecessaryLines = new List<string>
            {
                "republic of",
                "driver's permit",
                "signature of",
                "scanned with",
            };

            lines = lines.Where(l => !unnecessaryLines.Any(u => l.ToLower().StartsWith(u))).ToList();

            if (!DateTime.TryParse(lines.Last(), CultureInfo.GetCultureInfo("en-IN"), DateTimeStyles.None, out _))
            {
                lines.Remove(lines.Last());
            }

            return lines;
        }

        public static string? GetDriverName(List<string> lines)
        {
            var name = lines.First();
            lines.Remove(name);
            return name?.Trim();
        }

        public static DateTime? GetDateOnLastLine(List<string> lines)
        {
            var lineToParse = lines.Count - 1;
            Regex dateRegex = new Regex("[0-9]{2}-[0-9]{2}-[0-9]{4}");

            if (!lines.Any(l => dateRegex.IsMatch(l)))
            {
                return null;
            }

            var dateMatch = dateRegex.Match(lines[lineToParse]).Value;
            var isParsed = DateTime.TryParse(dateMatch, CultureInfo.GetCultureInfo("en-IN"), DateTimeStyles.None, out DateTime date);

            while (!isParsed)
            {
                dateMatch = dateRegex.Match(lines[lineToParse]).Value;
                isParsed = DateTime.TryParse(dateMatch, CultureInfo.GetCultureInfo("en-IN"), DateTimeStyles.None, out date);
                lineToParse--;
            }

            lines.RemoveRange(lineToParse, lines.Count - lineToParse);
            return isParsed ? (DateTime?)date : null;
        }

        public static string? GetPermitNumberSuffix(List<string> lines)
        {
            var lineToParse = lines.Count - 1;
            Regex permitNumberSuffixRegex = new Regex("^[A-Z]$");
            Regex permitNumberRegex = new Regex("^[0-9]+$");

            if (!lines.Any(l => permitNumberRegex.IsMatch(l)))
            {
                return null;
            }

            while (!permitNumberSuffixRegex.IsMatch(lines[lineToParse]) && !permitNumberRegex.IsMatch(lines[lineToParse]))
            {
                lineToParse--;
            }

            var permitNumberSuffix = permitNumberSuffixRegex.Match(lines[lineToParse]).Value;
            if (!string.IsNullOrEmpty(permitNumberSuffix))
            {
                lines.RemoveRange(lineToParse, lines.Count - lineToParse);
            }

            return permitNumberSuffix;
        }

        public static string? GetPermitNumber(List<string> lines)
        {
            var lineToParse = lines.Count - 1;
            Regex permitNumberRegex = new Regex("^[0-9]{5,}$");

            if (!lines.Any(l => permitNumberRegex.IsMatch(l)))
            {
                return null;
            }

            while (!permitNumberRegex.IsMatch(lines[lineToParse]))
            {
                lineToParse--;
            }

            var permitNumber = permitNumberRegex.Match(lines[lineToParse]).Value;
            if (!string.IsNullOrEmpty(permitNumber))
            {
                lines.RemoveRange(lineToParse, lines.Count - lineToParse);
            }

            return permitNumber;
        }

        public static int GetClass(List<string> lines)
        {
            var limitLine = "permit number";
            var limitLineIndex = lines.FindLastIndex(l => string.Equals(limitLine, l.Trim().ToLower()));
            lines.RemoveRange(limitLineIndex, lines.Count - limitLineIndex);

            Regex permitClassRegex = new Regex("^[1-7]$");
            var lineToParse = lines.Count - 1;

            if (!lines.Any(l => permitClassRegex.IsMatch(l)))
            {
                return 1;
            }

            while (!permitClassRegex.IsMatch(lines[lineToParse]))
            {
                lineToParse--;
            }

            var permitClass = permitClassRegex.Match(lines[lineToParse]).Value;
            if (!string.IsNullOrEmpty(permitClass))
            {
                lines.RemoveRange(lineToParse, lines.Count - lineToParse);
                return int.Parse(permitClass);
            }

            return 1;
        }

        public static Sex GetSex(List<string> lines)
        {
            Regex genderRegex = new Regex("^[FM]$");
            var lineToParse = lines.Count - 1;

            if (!lines.Any(l => genderRegex.IsMatch(l)))
            {
                return Sex.Unknown;
            }

            while (!genderRegex.IsMatch(lines[lineToParse]))
            {
                lineToParse--;
            }

            var gender = genderRegex.Match(lines[lineToParse]).Value;
            if (!string.IsNullOrEmpty(gender))
            {
                lines.RemoveRange(lineToParse, lines.Count - lineToParse);
                return gender == "M" ? Sex.Male : Sex.Female;
            }

            return Sex.Unknown;
        }

        public static TransactionType GetTransactionType(List<string> lines)
        {
            var limitLine = "date of birth";
            var limitLineIndex = lines.FindLastIndex(l => string.Equals(limitLine, l.Trim().ToLower()));
            lines.RemoveRange(limitLineIndex, lines.Count - limitLineIndex);

            Regex transactionTypeRegex = new Regex("^[A-D]$");
            var lineToParse = lines.Count - 1;

            if (!lines.Any(l => transactionTypeRegex.IsMatch(l)))
            {
                return TransactionType.Unknown;
            }

            while (!transactionTypeRegex.IsMatch(lines[lineToParse]))
            {
                lineToParse--;
            }

            var transactionType = transactionTypeRegex.Match(lines[lineToParse]).Value;
            if (!string.IsNullOrEmpty(transactionType))
            {
                lines.RemoveRange(lineToParse, lines.Count - lineToParse);
                return (TransactionType)Enum.Parse(typeof(TransactionType), transactionType);
            }

            return TransactionType.Unknown;
        }

        public static List<string> GetAddressLines(List<string> lines)
        {
            var addressLines = new List<string> { "", "", "" };
            var limitLine = "issue date";
            var limitLineIndex = lines.FindLastIndex(l => string.Equals(limitLine, l.Trim().ToLower()));
            lines.RemoveRange(limitLineIndex, lines.Count - limitLineIndex);

            if (lines.Count > 3)
            {
                lines.RemoveRange(3, lines.Count - 3);
            }

            addressLines[0] = lines.ElementAtOrDefault(0) ?? string.Empty;
            addressLines[1] = lines.ElementAtOrDefault(1) ?? string.Empty;
            addressLines[2] = lines.ElementAtOrDefault(2) ?? string.Empty;

            return addressLines;
        }
    }
}
