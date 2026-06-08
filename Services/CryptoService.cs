using System.Diagnostics;
using System.Security.Cryptography;
using CryptoComparer.Models;

namespace CryptoComparer.Services;

/// <summary>
/// Создаёт экземпляры симметричных алгоритмов и замеряет время шифрования/дешифрования.
/// </summary>
public static class CryptoService
{
    // ------------------------------------------------------------------
    //  Публичный метод запуска — перебирает все конфигурации
    // ------------------------------------------------------------------
    public static async Task<List<BenchmarkResult>> RunAllAsync(
        string filePath,
        IProgress<(int current, int total, string label)>? progress = null,
        CancellationToken ct = default)
    {
        var configs = AlgorithmConfig.All();
        var results = new List<BenchmarkResult>();
        int total   = configs.Count;

        for (int i = 0; i < total; i++)
        {
            ct.ThrowIfCancellationRequested(); // проверяем, не нажал ли пользователь «Стоп»

            var cfg = configs[i];
            progress?.Report((i + 1, total, $"{cfg.DisplayName} / {cfg.Mode}")); // обновляем прогресс-бар

            // каждый тест запускаем в отдельном потоке, чтобы не блокировать UI
            var result = await Task.Run(() => Benchmark(filePath, cfg), ct);
            results.Add(result);
        }

        return results;
    }

    // ------------------------------------------------------------------
    //  Один тест: шифрование + дешифрование с замером времени
    // ------------------------------------------------------------------
    private static BenchmarkResult Benchmark(string filePath, AlgorithmConfig cfg)
    {
        var result = new BenchmarkResult
        {
            Algorithm     = cfg.DisplayName,
            Mode          = cfg.Mode.ToString(),
            KeySize       = cfg.KeySizeBits,
            FileSizeBytes = new FileInfo(filePath).Length
        };

        try
        {
            byte[] plaintext = File.ReadAllBytes(filePath); // читаем файл целиком в память

            using var alg = CreateAlgorithm(cfg); // создаём нужный алгоритм

            // ── Замер шифрования ──────────────────────────────────────
            byte[] ciphertext;
            var sw = Stopwatch.StartNew(); // запускаем секундомер
            using (var ms = new MemoryStream())
            {
                alg.GenerateKey(); // генерируем случайный ключ
                alg.GenerateIV();  // генерируем случайный вектор инициализации
                using var enc = alg.CreateEncryptor();
                using var cs  = new CryptoStream(ms, enc, CryptoStreamMode.Write);
                cs.Write(plaintext, 0, plaintext.Length);
                cs.FlushFinalBlock();         // записываем последний блок с паддингом
                ciphertext = ms.ToArray();    // сохраняем зашифрованные данные
            }
            sw.Stop();
            result.EncryptMs = sw.Elapsed.TotalMilliseconds; // сохраняем время

            // ── Замер дешифрования ────────────────────────────────────
            sw.Restart();
            using (var ms = new MemoryStream(ciphertext))
            {
                using var dec = alg.CreateDecryptor();
                using var cs  = new CryptoStream(ms, dec, CryptoStreamMode.Read);
                using var buf = new MemoryStream();
                cs.CopyTo(buf); // читаем и расшифровываем поток
            }
            sw.Stop();
            result.DecryptMs = sw.Elapsed.TotalMilliseconds;

            result.Success = true;
        }
        catch (Exception ex)
        {
            result.Success      = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    // ------------------------------------------------------------------
    //  Фабрика алгоритмов — создаёт нужный объект по конфигурации
    // ------------------------------------------------------------------
    private static SymmetricAlgorithm CreateAlgorithm(AlgorithmConfig cfg)
    {
        SymmetricAlgorithm alg = cfg.AlgorithmId switch
        {
            "DES"      => DES.Create(),
            "3DES"     => TripleDES.Create(),
            "Rijndael" => Aes.Create(),  // в .NET 8 Rijndael реализован через класс Aes
            "RC2"      => RC2.Create(),
            _          => throw new NotSupportedException(cfg.AlgorithmId)
        };

        alg.Mode    = cfg.Mode;
        alg.KeySize = cfg.KeySizeBits;

        // Для режима CFB необходимо явно задать размер обратной связи
        if (cfg.Mode == CipherMode.CFB)
            alg.FeedbackSize = cfg.BlockSizeBits == 128 ? 128 : 8;

        // PKCS7 — стандартный метод дополнения для всех блочных шифров в .NET
        alg.Padding = PaddingMode.PKCS7;

        return alg;
    }
}
