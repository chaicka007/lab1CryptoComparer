using System.Security.Cryptography;

namespace CryptoComparer.Models;

/// <summary>
/// Описывает одну тестируемую комбинацию: алгоритм + режим работы.
/// Перечислены только режимы, реально поддерживаемые в .NET 8.
/// </summary>
public class AlgorithmConfig
{
    public string     DisplayName   { get; set; } = string.Empty; // Отображаемое название алгоритма
    public string     AlgorithmId   { get; set; } = string.Empty; // Внутренний идентификатор
    public CipherMode Mode          { get; set; }                 // Режим шифрования (ECB, CBC, CFB)
    public int        KeySizeBits   { get; set; }                 // Длина ключа в битах
    public int        BlockSizeBits { get; set; }                 // Размер блока в битах

    public override string ToString() => $"{DisplayName} / {Mode}";

    /// <summary>
    /// Возвращает список всех допустимых комбинаций алгоритм + режим.
    /// </summary>
    public static IReadOnlyList<AlgorithmConfig> All()
    {
        var list = new List<AlgorithmConfig>();

        // ── DES (ключ 64 бит, блок 64 бит) ──────────────────────────
        foreach (var mode in new[] { CipherMode.ECB, CipherMode.CBC, CipherMode.CFB })
            list.Add(new AlgorithmConfig { DisplayName = "DES",      AlgorithmId = "DES",      Mode = mode, KeySizeBits = 64,  BlockSizeBits = 64  });

        // ── 3DES / TripleDES (ключ 192 бит, блок 64 бит) ─────────────
        foreach (var mode in new[] { CipherMode.ECB, CipherMode.CBC, CipherMode.CFB })
            list.Add(new AlgorithmConfig { DisplayName = "3DES",     AlgorithmId = "3DES",     Mode = mode, KeySizeBits = 192, BlockSizeBits = 64  });

        // ── Rijndael / AES (ключ 256 бит, блок 128 бит) ──────────────
        foreach (var mode in new[] { CipherMode.ECB, CipherMode.CBC, CipherMode.CFB })
            list.Add(new AlgorithmConfig { DisplayName = "Rijndael", AlgorithmId = "Rijndael", Mode = mode, KeySizeBits = 256, BlockSizeBits = 128 });

        // ── RC2 (ключ 128 бит, блок 64 бит) ──────────────────────────
        // Режим CFB намеренно исключён: .NET 8 не поддерживает RC2/CFB
        foreach (var mode in new[] { CipherMode.ECB, CipherMode.CBC })
            list.Add(new AlgorithmConfig { DisplayName = "RC2",      AlgorithmId = "RC2",      Mode = mode, KeySizeBits = 128, BlockSizeBits = 64  });

        return list;
    }
}
