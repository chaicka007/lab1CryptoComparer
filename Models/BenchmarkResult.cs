namespace CryptoComparer.Models;

/// <summary>
/// Хранит результат одного теста: алгоритм, режим, время и скорость операций.
/// </summary>
public class BenchmarkResult
{
    public string  Algorithm     { get; set; } = string.Empty; // Название алгоритма
    public string  Mode          { get; set; } = string.Empty; // Режим шифрования
    public int     KeySize       { get; set; }                 // Размер ключа в битах
    public long    FileSizeBytes { get; set; }                 // Размер тестового файла в байтах
    public double  EncryptMs     { get; set; }                 // Время шифрования (мс)
    public double  DecryptMs     { get; set; }                 // Время дешифрования (мс)
    public bool    Success       { get; set; }                 // true — тест прошёл успешно
    public string? ErrorMessage  { get; set; }                 // Текст ошибки (если Success = false)

    // Вычисляемые свойства
    public double TotalMs     => EncryptMs + DecryptMs;
    public double EncryptMBps => FileSizeBytes / 1024.0 / 1024.0 / (EncryptMs / 1000.0);
    public double DecryptMBps => FileSizeBytes / 1024.0 / 1024.0 / (DecryptMs / 1000.0);
}
