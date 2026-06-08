using System.Drawing;
using CryptoComparer.Models;
using CryptoComparer.Services;

namespace CryptoComparer.UI;

public partial class MainForm : Form
{
    private List<BenchmarkResult> _results = new(); // список результатов последнего запуска
    private CancellationTokenSource? _cts;          // токен для отмены теста

    public MainForm()
    {
        InitializeComponent(); // инициализация элементов из Designer.cs
        BuildGridColumns();    // настройка колонок таблицы
    }

    // ----------------------------------------------------------------
    //  Настройка колонок DataGridView
    // ----------------------------------------------------------------
    private void BuildGridColumns()
    {
        dgvResults.AutoGenerateColumns = false; // колонки задаём вручную

        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "Algorithm", HeaderText = "Алгоритм", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mode", HeaderText = "Режим", Width = 60 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "KeySize", HeaderText = "Ключ (бит)", Width = 80 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "EncryptMs", HeaderText = "Шифр. (мс)", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "DecryptMs", HeaderText = "Дешифр. (мс)", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalMs", HeaderText = "Итого (мс)", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "EncryptMBps", HeaderText = "Шифр. МБ/с", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "DecryptMBps", HeaderText = "Дешифр. МБ/с", Width = 90 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "Success", HeaderText = "OK", Width = 45 });
        dgvResults.Columns.Add(new DataGridViewTextBoxColumn { Name = "ErrorMessage", HeaderText = "Ошибка", Width = 150 });
    }

    // ----------------------------------------------------------------
    //  Кнопка «Обзор» — выбор файла для тестирования
    // ----------------------------------------------------------------
    private void BtnBrowse_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Выберите файл для тестирования",
            Filter = "Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        txtFilePath.Text = dlg.FileName;
        lblFileSize.Text = FormatSize(new FileInfo(dlg.FileName).Length);
        btnRun.Enabled = true; // разрешаем запуск только после выбора файла
    }

    // ----------------------------------------------------------------
    //  Кнопка «Запустить тест»
    // ----------------------------------------------------------------
    private async void BtnRun_Click(object sender, EventArgs e)
    {
        if (!File.Exists(txtFilePath.Text))
        {
            MessageBox.Show("Выберите файл.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetRunning(true);      // блокируем кнопки на время теста
        _results.Clear();
        dgvResults.Rows.Clear();

        _cts = new CancellationTokenSource();

        // Progress<T> гарантирует вызов обработчика в потоке UI
        var progress = new Progress<(int cur, int tot, string lbl)>(r =>
        {
            progressBar.Value = (int)((double)r.cur / r.tot * 100);
            lblProgress.Text = $"[{r.cur}/{r.tot}]  {r.lbl}…";
        });

        try
        {
            _results = await CryptoService.RunAllAsync(txtFilePath.Text, progress, _cts.Token);
        }
        catch (OperationCanceledException)
        {
            lblProgress.Text = "Тест прерван пользователем.";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetRunning(false); // возвращаем кнопки в нормальное состояние
        }

        if (_results.Count > 0)
        {
            FillGrid();
            ColorizeGrid();
            pnlChart.Invalidate(); // перерисовываем диаграмму
            int ok = _results.Count(r => r.Success);
            lblProgress.Text = $"Готово! Комбинаций: {_results.Count}, успешно: {ok}.";
            btnExport.Enabled = true;
        }
    }

    // ----------------------------------------------------------------
    //  Кнопка «Остановить»
    // ----------------------------------------------------------------
    private void BtnCancel_Click(object sender, EventArgs e) => _cts?.Cancel();

    // ----------------------------------------------------------------
    //  Кнопка «Экспорт CSV»
    // ----------------------------------------------------------------
    private void BtnExport_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "CSV|*.csv",
            FileName = "benchmark_results.csv"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        ResultsExporter.ExportCsv(_results, dlg.FileName);
        MessageBox.Show("Файл сохранён:\n" + dlg.FileName, "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ----------------------------------------------------------------
    //  Заполнение таблицы результатами
    // ----------------------------------------------------------------
    private void FillGrid()
    {
        dgvResults.Rows.Clear();

        foreach (var r in _results)
        {
            dgvResults.Rows.Add(
                r.Algorithm,
                r.Mode,
                r.KeySize,
                r.Success ? r.EncryptMs.ToString("F2") : "—",
                r.Success ? r.DecryptMs.ToString("F2") : "—",
                r.Success ? r.TotalMs.ToString("F2") : "—",
                r.Success ? r.EncryptMBps.ToString("F2") : "—",
                r.Success ? r.DecryptMBps.ToString("F2") : "—",
                r.Success ? "✓" : "✗",
                r.ErrorMessage ?? ""
            );
        }
    }

    // Окрашиваем строки с ошибками в красный
    private void ColorizeGrid()
    {
        foreach (DataGridViewRow row in dgvResults.Rows)
        {
            if (row.IsNewRow) continue;
            bool ok = row.Cells["Success"].Value?.ToString() == "✓";
            row.DefaultCellStyle.ForeColor = ok ? Color.Black : Color.Firebrick;
        }
    }

    // ----------------------------------------------------------------
    //  Отрисовка диаграммы через GDI+ (без сторонних библиотек)
    // ----------------------------------------------------------------
    private void PnlChart_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        var bounds = pnlChart.ClientRectangle;
        g.Clear(Color.White);

        if (_results.Count == 0)
        {
            using var hint = new Font("Segoe UI", 11);
            g.DrawString("Нет данных — запустите тест.", hint, Brushes.Gray, 40, 40);
            return;
        }

        var success = _results.Where(r => r.Success).ToList();
        if (success.Count == 0)
        {
            g.DrawString("Все тесты завершились с ошибкой.", new Font("Segoe UI", 11), Brushes.Red, 40, 40);
            return;
        }

        // Отступы вокруг области построения
        const int marginLeft = 70, marginRight = 20, marginTop = 40, marginBottom = 130;
        int chartW = bounds.Width - marginLeft - marginRight;
        int chartH = bounds.Height - marginTop - marginBottom;
        if (chartW < 10 || chartH < 10) return;

        // Максимальное значение по оси Y с запасом 15%
        double maxMs = success.Max(r => Math.Max(r.EncryptMs, r.DecryptMs)) * 1.15;
        if (maxMs <= 0) maxMs = 1;

        int n = success.Count;
        float barW = Math.Max(4, (float)chartW / (n * 3));  // ширина одного столбца
        float groupW = barW * 2 + 2;                           // ширина группы (2 столбца)

        // ── Оси координат ────────────────────────────────────────────
        using var axisPen = new Pen(Color.DimGray, 1.5f);
        g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + chartH);          // ось Y
        g.DrawLine(axisPen, marginLeft, marginTop + chartH, marginLeft + chartW, marginTop + chartH); // ось X

        // ── Горизонтальные линии сетки и метки оси Y ─────────────────
        using var gridPen = new Pen(Color.LightGray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
        using var labelFont = new Font("Segoe UI", 7.5f);

        for (int i = 0; i <= 5; i++)
        {
            float y = marginTop + chartH - (float)(chartH * i / 5.0);
            g.DrawLine(gridPen, marginLeft, y, marginLeft + chartW, y);
            string lbl = (maxMs * i / 5.0).ToString("F1");
            var sz = g.MeasureString(lbl, labelFont);
            g.DrawString(lbl, labelFont, Brushes.Gray, marginLeft - sz.Width - 2, y - sz.Height / 2);
        }

        // ── Столбцы для каждой комбинации алгоритм/режим ─────────────
        using var brushEnc = new SolidBrush(Color.FromArgb(65, 120, 195));  // синий — шифрование
        using var brushDec = new SolidBrush(Color.FromArgb(210, 90, 55));   // оранжевый — дешифрование

        for (int i = 0; i < success.Count; i++)
        {
            var r = success[i];
            float x = marginLeft + i * (groupW + barW * 0.6f) + barW * 0.4f;

            // Высота столбца пропорциональна времени
            float hEnc = (float)(r.EncryptMs / maxMs * chartH);
            float hDec = (float)(r.DecryptMs / maxMs * chartH);

            g.FillRectangle(brushEnc, x, marginTop + chartH - hEnc, barW, hEnc);
            g.FillRectangle(brushDec, x + barW + 2, marginTop + chartH - hDec, barW, hDec);

            // Подпись по оси X повёрнута на 40°, чтобы не перекрываться
            string lbl = $"{r.Algorithm} / {r.Mode}";
            var state = g.Save();
            g.TranslateTransform(x, marginTop + chartH + 6);
            g.RotateTransform(40);
            g.DrawString(lbl, labelFont, Brushes.Black, 0, 0);
            g.Restore(state);
        }

        // ── Легенда ───────────────────────────────────────────────────
        float lx = marginLeft + 8, ly = marginTop - 28;
        g.FillRectangle(brushEnc, lx, ly, 14, 14);
        g.DrawString("Шифрование (мс)", labelFont, Brushes.Black, lx + 18, ly);
        g.FillRectangle(brushDec, lx + 145, ly, 14, 14);
        g.DrawString("Дешифрование (мс)", labelFont, Brushes.Black, lx + 163, ly);

        // ── Подпись оси Y (повёрнутая) ────────────────────────────────
        var stateY = g.Save();
        g.TranslateTransform(12, marginTop + chartH / 2f);
        g.RotateTransform(-90);
        g.DrawString("Время (мс)", labelFont, Brushes.Gray, 0, 0);
        g.Restore(stateY);
    }

    // ----------------------------------------------------------------
    //  Вспомогательные методы
    // ----------------------------------------------------------------

    // Блокирует/разблокирует кнопки во время теста
    private void SetRunning(bool running)
    {
        btnRun.Enabled = !running;
        btnBrowse.Enabled = !running;
        btnCancel.Enabled = running;
        btnExport.Enabled = false;
        if (running) progressBar.Value = 0;
    }

    // Форматирует размер файла в читаемый вид (Б / КБ / МБ)
    private static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} Б",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} КБ",
        _ => $"{bytes / 1024.0 / 1024.0:F1} МБ"
    };

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
