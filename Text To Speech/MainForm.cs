using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Speech.Recognition;

namespace Text_To_Speech
{
    public partial class MainForm : Form
    {

        SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        SpeechRecognitionEngine recognitionEngine = new SpeechRecognitionEngine();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Text-to-Speech için yüklü sesleri ComboBox'a ekle
            foreach (var voice in synthesizer.GetInstalledVoices())
            {
                cmbVoices.Items.Add(voice.VoiceInfo.Name);
            }
            // İlk sesi varsayılan olarak seç
            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }

            // Başlangıçta Durdur butonunu pasif yap
            btnStop.Enabled = false;
        }

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            // Synthesizer'ın meşgul olup olmadığını kontrol et
            if (synthesizer.State == SynthesizerState.Speaking)
            {
                synthesizer.Pause(); // Eğer konuşuyorsa duraklat
            }
            else if (!string.IsNullOrEmpty(txtInputTTS.Text))
            {
                // Seçilen sesi ayarla
                synthesizer.SelectVoice(cmbVoices.SelectedItem.ToString());

                // Hızı ve ses seviyesini ayarla
                synthesizer.Volume = trackVolume.Value;
                synthesizer.Rate = trackRate.Value;

                // Metni asenkron olarak seslendir (arayüzün kilitlenmemesi için)
                synthesizer.SpeakAsync(txtInputTTS.Text);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // Mikrofonu varsayılan giriş olarak ayarla
                recognitionEngine.SetInputToDefaultAudioDevice();

                // Tanınacak kelimeler için bir gramer yükle (serbest konuşma için DictationGrammar)
                recognitionEngine.LoadGrammar(new DictationGrammar());

                // Konuşma tanındığında çalışacak olayı (event) ekle
                recognitionEngine.SpeechRecognized += RecognitionEngine_SpeechRecognized;

                // Asenkron tanımayı başlat (sürekli dinleme için 'Multiple')
                recognitionEngine.RecognizeAsync(RecognizeMode.Multiple);

                // Butonların durumunu ayarla
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                txtOutputSTT.Text = "Dinliyorum...";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void RecognitionEngine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            // Tanınan metni RichTextBox'a ekle
            // Farklı bir thread'den UI elemanına erişim için Invoke kullanmak en güvenlisidir.
            this.Invoke((MethodInvoker)delegate
            {
                if (txtOutputSTT.Text == "Dinliyorum...")
                {
                    txtOutputSTT.Text = ""; // İlk metin için temizle
                }
                txtOutputSTT.AppendText(e.Result.Text + " ");
            });
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            // Tanıma motorunu durdur
            recognitionEngine.RecognizeAsyncStop();

            // Olay yöneticisini kaldır (bellek sızıntısını önlemek için iyi bir pratiktir)
            recognitionEngine.SpeechRecognized -= RecognitionEngine_SpeechRecognized;

            // Butonların durumunu ayarla
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Uygulama kapanırken nesneleri serbest bırak
            synthesizer.Dispose();
            recognitionEngine.Dispose();
        }

        private void txtInputTTS_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
