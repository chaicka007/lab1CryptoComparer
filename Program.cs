using System;
using System.Windows.Forms;
using CryptoComparer.UI;

namespace CryptoComparer;

/// <summary>
/// Точка входа в приложение.
/// </summary>
static class Program
{
    // [STAThread] обязателен для WinForms: COM-диалоги (OpenFileDialog и др.)
    // требуют однопоточной модели STA (Single-Threaded Apartment)
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize(); // настраивает DPI, шрифты и визуальные стили
        Application.Run(new MainForm());        // запускаем главное окно
    }
}
