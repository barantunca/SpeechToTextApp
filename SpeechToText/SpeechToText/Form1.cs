using System;
using System.Windows.Forms;
using Vosk; // Vosk kütüphanesi
using NAudio.Wave; // Mikrofondan ses almak için
using System.IO; // Model klasörünü kontrol etmek için
using Newtonsoft.Json; // Vosk'un JSON sonucunu okumak için


namespace SpeechToText
{
    public partial class Form1 : Form
    {
        private Model voskModel;
        private VoskRecognizer voskRecognizer;
        private WaveInEvent waveSource;
        private bool isListening = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeSpeechEngine();
        }
        private void InitializeSpeechEngine()
        {
            try
            {
                string modelPath = "model";
                if (!Directory.Exists(modelPath))
                {
                    MessageBox.Show($"Lütfen '{modelPath}' dil modeli klasörünü programın yanına (bin/Debug) kopyalayın.", "Hata: Model bulunamadı");
                    btnKayitBaslatDurdur.Enabled = false;
                    lblDurum.Text = "Model yok. Hata.";
                    return;
                }

                Vosk.Vosk.SetLogLevel(0); // Vosk loglamasını açar (isteğe bağlı)
                voskModel = new Model(modelPath);
                voskRecognizer = new VoskRecognizer(voskModel, 16000.0f); // 16000 Hz sample rate
                voskRecognizer.SetMaxAlternatives(0); // Sadece en iyi sonucu ver
                voskRecognizer.SetWords(false); // Kelime zamanlaması gerekmiyorsa kapat (hızlandırır)

                waveSource = new WaveInEvent();
                waveSource.WaveFormat = new WaveFormat(16000, 1); // Vosk ile aynı (16000 Hz, 1 kanal)
                waveSource.DataAvailable += WaveSource_DataAvailable;

                lblDurum.Text = "Hazır (Vosk yüklendi).";
                btnKayitBaslatDurdur.Enabled = true;
                btnKayitBaslatDurdur.Text = "Dinlemeyi Başlat";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Vosk veya mikrofon başlatılırken hata oluştu: {ex.Message}");
                btnKayitBaslatDurdur.Enabled = false;
                lblDurum.Text = "Hata oluştu.";
            }
        }
        private void btnKayitBaslatDurdur_Click(object sender, EventArgs e)
        {
            if (waveSource == null) return;

            if (!isListening)
            {
                // Dinlemeyi Başlat
                try
                {
                    waveSource.StartRecording();
                    isListening = true;
                    btnKayitBaslatDurdur.Text = "Dinlemeyi Durdur";
                    lblDurum.Text = "Dinleniyor... Lütfen konuşun.";
                    txtSonuc.Text = ""; // Önceki sonucu temizle
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dinleme başlatılamadı: {ex.Message}");
                }
            }
            else
            {
                // Dinlemeyi Durdur
                waveSource.StopRecording();
                isListening = false;
                btnKayitBaslatDurdur.Text = "Dinlemeyi Başlat";
                lblDurum.Text = "Durdu. Tekrar başlatabilirsiniz.";
            }
        }// NAudio'dan ses verisi geldikçe (mikrofon dinlendikçe) bu metot çalışır
        private void WaveSource_DataAvailable(object sender, WaveInEventArgs e)
        {
            if (voskRecognizer == null || !isListening) return;

            try
            {
                if (voskRecognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
                {
                    // Cümle bitti, kesin sonuç (Final Result)
                    string resultJson = voskRecognizer.Result();

                    dynamic result = JsonConvert.DeserializeObject(resultJson);
                    string text = result.text;

                    // Ana thread'e geçip TextBox'ı güncelle (Çapraz thread hatası almamak için)
                    if (!string.IsNullOrEmpty(text))
                    {
                        this.Invoke((MethodInvoker)delegate {
                            txtSonuc.Text += text + Environment.NewLine;
                            lblDurum.Text = "Dinleniyor..."; // Durum label'ını sıfırla
                        });
                    }
                }
                else
                {
                    // Konuşma devam ediyor, ara sonuç (Partial Result)
                    string partialResultJson = voskRecognizer.PartialResult();

                    dynamic result = JsonConvert.DeserializeObject(partialResultJson);
                    string partialText = result.partial;

                    if (!string.IsNullOrEmpty(partialText))
                    {
                        this.Invoke((MethodInvoker)delegate {
                            lblDurum.Text = partialText + "...";
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Vosk işleme hatası: {ex.Message}");
            }
        } // Form kapatılırken motoru durdur ve kaynakları serbest bırak
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (waveSource != null)
            {
                waveSource.StopRecording();
                waveSource.Dispose();
                waveSource = null;
            }
            if (voskRecognizer != null)
            {
                voskRecognizer.Dispose();
                voskRecognizer = null;
            }
            if (voskModel != null)
            {
                voskModel.Dispose();
                voskModel = null;
            }
        }


        private void lblDurum_Click(object sender, EventArgs e)
        {

        }

        private void txtSonuc_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
