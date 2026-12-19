using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Diagnostics;

namespace Haimen_Hospital_System
{
    // Double-click an attachment: its bytes go to a temp file, and Windows opens it with the usual app
    public static class AttachmentOpener
    {
        public static void Open(Control from, Attachment attachment)
        {
            var form = from.FindForm();
            try
            {
                var bytes = new RecordService(new SqlRecordRepository()).ContentOf(attachment);
                var folder = Path.Combine(Path.GetTempPath(), "Haimen Hospital");
                Directory.CreateDirectory(folder);
                // The id in front keeps two files with the same name apart
                var path = Path.Combine(folder, attachment.AttachmentId.ToString("N")[..8] + "-" + Path.GetFileName(attachment.Name));
                File.WriteAllBytes(path, bytes);
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (InvalidOperationException ex) { if (form != null) Toast.Show(form, ex.Message, isError: true); }
            catch (SqlException) { if (form != null) Toast.Show(form, "Can't reach the database. Is LocalDB running?", isError: true); }
            catch (IOException) { if (form != null) Toast.Show(form, "That file is already open. Close it first", isError: true); }
            catch (Win32Exception) { if (form != null) Toast.Show(form, $"No app on this computer opens .{attachment.Format} files", isError: true); }
        }
    }
}
