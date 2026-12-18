using System.Text.Json;
using YMH219Chatbot.Models;
using YMH219Chatbot.Services;

namespace YMH219Chatbot.Forms;

public sealed class MainForm : Form
{
    private readonly ChatServisi _chatService = new();
    private readonly RichTextBox _chatBox = new();
    private readonly TextBox _inputBox = new();
    private readonly Button _sendButton = new();
    private readonly Button _clearButton = new();
    private readonly Button _saveButton = new();
    private readonly Button _loadButton = new();
    private readonly ComboBox _modelCombo = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    public MainForm()
    {
        Text = "YMH219 - LLM Sohbet Botu";
        Size = new Size(820, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8) };
        _modelCombo.Items.AddRange(new object[] { "llama3.2", "qwen2.5:7b", "mistral" });
        _modelCombo.SelectedIndex = 0;
        _modelCombo.Width = 160;
        _modelCombo.Dock = DockStyle.Left;
        _modelCombo.SelectedIndexChanged += (_, _) =>
        {
            if (_modelCombo.SelectedItem is string m)
                _chatService.ModelName = m;
        };

        _clearButton.Text = "Geçmişi Temizle";
        _clearButton.Width = 120;
        _clearButton.Dock = DockStyle.Right;
        _clearButton.Click += (_, _) =>
        {
            _chatService.ClearHistory();
            _chatBox.Clear();
            _statusLabel.Text = "Geçmiş temizlendi.";
        };

        _loadButton.Text = "Yükle";
        _loadButton.Width = 75;
        _loadButton.Dock = DockStyle.Right;
        _loadButton.Click += async (_, _) => await LoadChatAsync();

        _saveButton.Text = "Kaydet";
        _saveButton.Width = 75;
        _saveButton.Dock = DockStyle.Right;
        _saveButton.Click += async (_, _) => await SaveChatAsync();

        topPanel.Controls.Add(_modelCombo);
        topPanel.Controls.Add(_clearButton);
        topPanel.Controls.Add(_loadButton);
        topPanel.Controls.Add(_saveButton);

        _chatBox.Dock = DockStyle.Fill;
        _chatBox.ReadOnly = true;
        _chatBox.Font = new Font("Segoe UI", 10.5f);
        _chatBox.BackColor = Color.White;

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 82, Padding = new Padding(8) };
        _sendButton.Text = "Gönder";
        _sendButton.Width = 110;
        _sendButton.Dock = DockStyle.Right;
        _sendButton.Click += async (_, _) => await SendAsync();

        _inputBox.Dock = DockStyle.Fill;
        _inputBox.Multiline = true;
        _inputBox.Font = new Font("Segoe UI", 10.5f);
        _inputBox.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendAsync();
            }
        };

        bottomPanel.Controls.Add(_inputBox);
        bottomPanel.Controls.Add(_sendButton);

        var statusStrip = new StatusStrip();
        _statusLabel.Text = "Hazır (Ollama: http://localhost:11434)";
        statusStrip.Items.Add(_statusLabel);

        Controls.Add(_chatBox);
        Controls.Add(bottomPanel);
        Controls.Add(topPanel);
        Controls.Add(statusStrip);
    }

    private async Task SendAsync()
    {
        var text = _inputBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        _inputBox.Clear();
        AppendLine("Sen", text, Color.FromArgb(20, 70, 140));
        SetBusy(true, "Yanıt bekleniyor...");

        var reply = await _chatService.SendMessageAsync(text);
        AppendLine("Bot", reply, Color.FromArgb(25, 110, 60));

        SetBusy(false, "Hazır");
    }

    private async Task SaveChatAsync()
    {
        using var dialog = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "chat_history.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var json = JsonSerializer.Serialize(_chatService.History, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(dialog.FileName, json);
        _statusLabel.Text = $"Kaydedildi: {Path.GetFileName(dialog.FileName)}";
    }

    private async Task LoadChatAsync()
    {
        using var dialog = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var json = await File.ReadAllTextAsync(dialog.FileName);
        var items = JsonSerializer.Deserialize<List<ChatMessage>>(json) ?? new();
        _chatService.LoadHistory(items);

        _chatBox.Clear();
        foreach (var m in items)
        {
            var sender = m.Role == "user" ? "Sen" : "Bot";
            var color = m.Role == "user" ? Color.FromArgb(20, 70, 140) : Color.FromArgb(25, 110, 60);
            AppendLine(sender, m.Content, color);
        }
        _statusLabel.Text = $"Yüklendi: {items.Count} mesaj";
    }

    private void AppendLine(string sender, string text, Color color)
    {
        _chatBox.SelectionStart = _chatBox.TextLength;
        _chatBox.SelectionColor = color;
        _chatBox.AppendText($"{sender}: ");
        _chatBox.SelectionColor = Color.Black;
        _chatBox.AppendText($"{text}\n\n");
        _chatBox.ScrollToCaret();
    }

    private void SetBusy(bool busy, string status)
    {
        _sendButton.Enabled = !busy;
        _inputBox.Enabled = !busy;
        _statusLabel.Text = status;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _chatService.Dispose();
        base.Dispose(disposing);
    }
}
