using System.Text;
using CryptoComparer.Models;

namespace CryptoComparer.Services;

/// <summary>
/// Экспортирует результаты тестов в файл формата CSV.
/// </summary>
public static class ResultsExporter
{
    public static void ExportCsv(IEnumerable<BenchmarkResult> results, string path)
    {
        var sb = new StringBuilder();

        // Заголовок CSV
        sb.AppendLine("Algorithm,Mode,KeySize(bits),FileSize(bytes),Encrypt(ms),Decrypt(ms),Total(ms),EncryptSpeed(MB/s),DecryptSpeed(MB/s),Success,Error");

        // Каждая строка — один результат теста
        foreach (var r in results)
        {
            sb.AppendLine(string.Join(",",
                r.Algorithm,
                r.Mode,
                r.KeySize,
                r.FileSizeBytes,
                r.EncryptMs.ToString("F3"),
                r.DecryptMs.ToString("F3"),
                r.TotalMs.ToString("F3"),
                r.Success ? r.EncryptMBps.ToString("F2") : "N/A",
                r.Success ? r.DecryptMBps.ToString("F2") : "N/A",
                r.Success,
                r.ErrorMessage ?? string.Empty
            ));
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }
}
