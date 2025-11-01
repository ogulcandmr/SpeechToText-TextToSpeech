using System.Drawing;
using System.Windows.Forms;

namespace SpeechToTextApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxTranscript;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private TableLayoutPanel layout;
        private FlowLayoutPanel flowButtons;
        private FlowLayoutPanel flowTop;
        private ComboBox cboRecognizers;
        private Button btnOpenSpeechSettings;
        private Button btnRefreshRecognizers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layout = new TableLayoutPanel();
            this.textBoxTranscript = new TextBox();
            this.btnStart = new Button();
            this.btnStop = new Button();
            this.lblStatus = new Label();
            this.flowButtons = new FlowLayoutPanel();
            this.flowTop = new FlowLayoutPanel();
            this.cboRecognizers = new ComboBox();
            this.btnOpenSpeechSettings = new Button();
            this.btnRefreshRecognizers = new Button();
            this.SuspendLayout();
            this.layout.ColumnCount = 3;
            this.layout.RowCount = 4;
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.layout.Dock = DockStyle.Fill;
            this.flowTop.AutoSize = true;
            this.flowTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.flowTop.FlowDirection = FlowDirection.LeftToRight;
            this.flowTop.WrapContents = false;
            this.flowTop.Dock = DockStyle.None;
            this.flowTop.Anchor = AnchorStyles.None;
            this.flowTop.Padding = new Padding(0);
            this.flowTop.Margin = new Padding(0);
            this.cboRecognizers.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRecognizers.Width = 320;
            this.cboRecognizers.FormattingEnabled = true;
            this.cboRecognizers.Margin = new Padding(0, 10, 10, 0);
            this.flowTop.Controls.Add(this.cboRecognizers);
            this.btnOpenSpeechSettings.Text = "Konuşma Ayarlarını Aç";
            this.btnOpenSpeechSettings.AutoSize = true;
            this.btnOpenSpeechSettings.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnOpenSpeechSettings.Padding = new Padding(10, 6, 10, 6);
            this.btnOpenSpeechSettings.Margin = new Padding(10, 10, 0, 0);
            this.btnOpenSpeechSettings.Click += new System.EventHandler(this.btnOpenSpeechSettings_Click);
            this.flowTop.Controls.Add(this.btnOpenSpeechSettings);
            this.btnRefreshRecognizers.Text = "Tanıyıcıları Yenile";
            this.btnRefreshRecognizers.AutoSize = true;
            this.btnRefreshRecognizers.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnRefreshRecognizers.Padding = new Padding(10, 6, 10, 6);
            this.btnRefreshRecognizers.Margin = new Padding(10, 10, 0, 0);
            this.btnRefreshRecognizers.Click += new System.EventHandler(this.btnRefreshRecognizers_Click);
            this.flowTop.Controls.Add(this.btnRefreshRecognizers);
            this.layout.Controls.Add(this.flowTop, 1, 0);
            this.textBoxTranscript.Multiline = true;
            this.textBoxTranscript.ReadOnly = true;
            this.textBoxTranscript.ScrollBars = ScrollBars.Vertical;
            this.textBoxTranscript.Dock = DockStyle.Fill;
            this.textBoxTranscript.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.textBoxTranscript.BackColor = Color.White;
            this.textBoxTranscript.BorderStyle = BorderStyle.FixedSingle;
            this.layout.Controls.Add(this.textBoxTranscript, 1, 1);
            this.flowButtons.AutoSize = true;
            this.flowButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.flowButtons.FlowDirection = FlowDirection.LeftToRight;
            this.flowButtons.WrapContents = false;
            this.flowButtons.Dock = DockStyle.None;
            this.flowButtons.Anchor = AnchorStyles.None;
            this.flowButtons.Padding = new Padding(0);
            this.flowButtons.Margin = new Padding(0);
            this.btnStart.Text = "Dinlemeyi Başlat";
            this.btnStart.AutoSize = true;
            this.btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnStart.Padding = new Padding(10, 6, 10, 6);
            this.btnStart.Margin = new Padding(0, 10, 10, 0);
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.flowButtons.Controls.Add(this.btnStart);
            this.btnStop.Text = "Dinlemeyi Durdur";
            this.btnStop.AutoSize = true;
            this.btnStop.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnStop.Padding = new Padding(10, 6, 10, 6);
            this.btnStop.Margin = new Padding(10, 10, 0, 0);
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            this.flowButtons.Controls.Add(this.btnStop);
            this.layout.Controls.Add(this.flowButtons, 1, 2);
            this.lblStatus.Text = "Durum: Durduruldu";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.layout.Controls.Add(this.lblStatus, 1, 3);
            this.Controls.Add(this.layout);
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = ColorTranslator.FromHtml("#f2f2f2");
            this.ClientSize = new Size(800, 500);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Speech to Text Uygulaması";
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
        }
    }
}
