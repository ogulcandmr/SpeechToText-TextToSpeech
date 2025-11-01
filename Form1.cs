using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SpeechToTextApp
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine _engine;
        private bool _isListening = false;
        [DllImport("winmm.dll", SetLastError = false)]
        private static extern uint waveInGetNumDevs();

        public Form1()
        {
            InitializeComponent();
            UpdateUiState(false);
            PopulateRecognizers();
        }

        private SpeechRecognitionEngine CreateEngine()
        {
            // Try to pick an engine that matches the current UI culture; otherwise fallback to default installed recognizer
            SpeechRecognitionEngine engine = null;
            try
            {
                // Prefer user-selected recognizer if any
                if (cboRecognizers != null && cboRecognizers.SelectedItem is RecognizerInfo selected)
                {
                    engine = new SpeechRecognitionEngine(selected);
                }
                else
                {
                    var current = CultureInfo.CurrentUICulture;
                    var match = SpeechRecognitionEngine.InstalledRecognizers()
                        .FirstOrDefault(r => r.Culture.Equals(current));
                    if (match != null)
                    {
                        engine = new SpeechRecognitionEngine(match);
                    }
                    else
                    {
                        var any = SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault();
                        if (any != null)
                        {
                            engine = new SpeechRecognitionEngine(any);
                        }
                    }
                }
            }
            catch
            {
                // ignore, will handle null below
            }

            if (engine == null)
            {
                throw new InvalidOperationException("Uygun bir konuşma tanıyıcı bulunamadı. Windows konuşma dili kurulu mu?");
            }

            // Use dictation grammar for free-form speech
            engine.LoadGrammar(new DictationGrammar());

            // Wire events
            engine.SpeechRecognized += Engine_SpeechRecognized;
            engine.RecognizeCompleted += Engine_RecognizeCompleted;
            engine.AudioStateChanged += Engine_AudioStateChanged;
            engine.SpeechRecognitionRejected += Engine_SpeechRecognitionRejected;

            return engine;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isListening)
                return;

            try
            {
                // Check microphone devices first to produce clearer error
                if (waveInGetNumDevs() == 0)
                {
                    MessageBox.Show(this,
                        "Mikrofon bulunamadı veya erişim izni kapalı görünüyor.\nLütfen mikrofonu bağlayın ve Windows mikrofon izinlerini kontrol edin.",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (_engine == null)
                {
                    // If there are no installed recognizers, fail early with specific guidance
                    var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
                    if (recognizers == null || recognizers.Count == 0)
                    {
                        MessageBox.Show(this,
                            "Uygun bir konuşma tanıyıcı bulunamadı.\nAyarlar > Konuşma (Speech) üzerinden bir konuşma dili kurun ve yeniden deneyin.",
                            "Hata",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    _engine = CreateEngine();
                }

                // Set default audio device (microphone). This can throw if no mic exists
                _engine.SetInputToDefaultAudioDevice();

                // Start async, continuous recognition
                _engine.RecognizeAsync(RecognizeMode.Multiple);

                _isListening = true;
                SafeSetStatus("Durum: Dinleniyor...");
                UpdateUiState(true);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this,
                    "Mikrofon bulunamadı veya kullanılamıyor ya da tanıyıcı başlatılamadı.\n" + ex.ToString(),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                StopRecognitionInternal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Dinleme başlatılırken bir hata oluştu.\n" + ex.ToString(),
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                StopRecognitionInternal();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopRecognitionInternal();
        }

        private void btnOpenSpeechSettings_Click(object sender, EventArgs e)
        {
            try
            {
                var psi = new ProcessStartInfo("ms-settings:speech")
                {
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch
            {
                // ignore
            }
        }

        private void PopulateRecognizers()
        {
            try
            {
                var list = SpeechRecognitionEngine.InstalledRecognizers().ToList();
                if (cboRecognizers != null)
                {
                    cboRecognizers.DisplayMember = nameof(RecognizerInfo.Description);
                    cboRecognizers.ValueMember = nameof(RecognizerInfo.Id);
                    cboRecognizers.DataSource = list;
                    if (list.Count > 0)
                    {
                        // Try select current UI culture matching recognizer
                        var current = CultureInfo.CurrentUICulture;
                        var match = list.FirstOrDefault(r => r.Culture.Equals(current));
                        if (match != null)
                        {
                            cboRecognizers.SelectedItem = match;
                        }
                    }
                }
            }
            catch
            {
                // ignore
            }
        }

        private void btnRefreshRecognizers_Click(object sender, EventArgs e)
        {
            PopulateRecognizers();
        }

        private void StopRecognitionInternal()
        {
            try
            {
                if (_engine != null)
                {
                    if (_isListening)
                    {
                        _engine.RecognizeAsyncStop();
                    }
                    _engine.SpeechRecognized -= Engine_SpeechRecognized;
                    _engine.RecognizeCompleted -= Engine_RecognizeCompleted;
                    _engine.AudioStateChanged -= Engine_AudioStateChanged;
                    _engine.SpeechRecognitionRejected -= Engine_SpeechRecognitionRejected;
                    _engine.Dispose();
                }
            }
            catch
            {
                // ignore
            }
            finally
            {
                _engine = null;
                _isListening = false;
                SafeSetStatus("Durum: Durduruldu");
                UpdateUiState(false);
            }
        }

        private void Engine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result == null) return;
            var text = e.Result.Text;
            AppendTextSafe(text + " ");
        }

        private void Engine_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            // Optionally indicate rejected segments; avoid noise
        }

        private void Engine_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            // Recognition stopped (by stop or due to error). Reflect state.
            SafeSetStatus("Durum: Durduruldu");
            UpdateUiState(false);
            _isListening = false;
        }

        private void Engine_AudioStateChanged(object sender, AudioStateChangedEventArgs e)
        {
            // Could reflect audio state if desired
        }

        private void AppendTextSafe(string text)
        {
            if (textBoxTranscript == null)
            {
                return;
            }

            if (textBoxTranscript.InvokeRequired)
            {
                textBoxTranscript.BeginInvoke(new Action<string>(AppendTextSafe), text);
                return;
            }

            textBoxTranscript.AppendText(text);
            textBoxTranscript.SelectionStart = textBoxTranscript.TextLength;
            textBoxTranscript.ScrollToCaret();
        }

        private void SafeSetStatus(string text)
        {
            if (lblStatus == null)
            {
                return;
            }

            if (lblStatus.InvokeRequired)
            {
                lblStatus.BeginInvoke(new Action<string>(SafeSetStatus), text);
                return;
            }
            lblStatus.Text = text;
        }

        private void UpdateUiState(bool listening)
        {
            if (btnStart == null || btnStop == null) return;
            btnStart.Enabled = !listening;
            btnStop.Enabled = listening;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopRecognitionInternal();
        }
    }
}
