using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitCiBuilder
{
    public static class PayloadSigner
    {
        public static string ComputeSha256(string payload)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool IsValidIso19650Name(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            var parts = fileName.Split('-');
            return parts.Length >= 6;
        }
    }

    [Transaction(TransactionMode.ReadOnly)]
    public class ExportAuditCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var collector = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType();

            var report = new
            {
                project_file = doc.Title,
                iso19650_compliant = PayloadSigner.IsValidIso19650Name(doc.Title),
                element_count = collector.GetElementCount(),
                timestamp_utc = DateTime.UtcNow.ToString("O")
            };

            string json = JsonSerializer.Serialize(report);
            string sha256 = PayloadSigner.ComputeSha256(json);
            TaskDialog.Show("Revit CISecOps", "$"Verified BIM Payload:\nSHA-256: {sha256}\nElements: {report.element_count}");
            return Result.Succeeded;
        }
    }
}
