namespace Text_To_Speech
{
    partial class MainForm
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxTTS = new System.Windows.Forms.GroupBox();
            this.cmbVoices = new System.Windows.Forms.ComboBox();
            this.groupBoxSTT = new System.Windows.Forms.GroupBox();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.txtOutputSTT = new System.Windows.Forms.RichTextBox();
            this.SpeechFast = new System.Windows.Forms.Label();
            this.Volume = new System.Windows.Forms.Label();
            this.btnSpeak = new System.Windows.Forms.Button();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.trackRate = new System.Windows.Forms.TrackBar();
            this.txtInputTTS = new System.Windows.Forms.RichTextBox();
            this.groupBoxTTS.SuspendLayout();
            this.groupBoxSTT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackRate)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxTTS
            // 
            this.groupBoxTTS.Controls.Add(this.cmbVoices);
            this.groupBoxTTS.Controls.Add(this.groupBoxSTT);
            this.groupBoxTTS.Controls.Add(this.SpeechFast);
            this.groupBoxTTS.Controls.Add(this.Volume);
            this.groupBoxTTS.Controls.Add(this.btnSpeak);
            this.groupBoxTTS.Controls.Add(this.trackVolume);
            this.groupBoxTTS.Controls.Add(this.trackRate);
            this.groupBoxTTS.Controls.Add(this.txtInputTTS);
            this.groupBoxTTS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBoxTTS.Location = new System.Drawing.Point(-3, 12);
            this.groupBoxTTS.Name = "groupBoxTTS";
            this.groupBoxTTS.Size = new System.Drawing.Size(804, 443);
            this.groupBoxTTS.TabIndex = 0;
            this.groupBoxTTS.TabStop = false;
            this.groupBoxTTS.Text = "Text-to-Speech";
            // 
            // cmbVoices
            // 
            this.cmbVoices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoices.FormattingEnabled = true;
            this.cmbVoices.Location = new System.Drawing.Point(33, 151);
            this.cmbVoices.Name = "cmbVoices";
            this.cmbVoices.Size = new System.Drawing.Size(182, 28);
            this.cmbVoices.TabIndex = 6;
            // 
            // groupBoxSTT
            // 
            this.groupBoxSTT.Controls.Add(this.btnStop);
            this.groupBoxSTT.Controls.Add(this.btnStart);
            this.groupBoxSTT.Controls.Add(this.txtOutputSTT);
            this.groupBoxSTT.Location = new System.Drawing.Point(0, 236);
            this.groupBoxSTT.Name = "groupBoxSTT";
            this.groupBoxSTT.Size = new System.Drawing.Size(804, 207);
            this.groupBoxSTT.TabIndex = 5;
            this.groupBoxSTT.TabStop = false;
            this.groupBoxSTT.Text = "Speech-to-Text";
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(193, 148);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(180, 28);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Dinlemeyi Durdur";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(15, 148);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(172, 28);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Dinlemeye Başla";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // txtOutputSTT
            // 
            this.txtOutputSTT.Location = new System.Drawing.Point(15, 25);
            this.txtOutputSTT.Name = "txtOutputSTT";
            this.txtOutputSTT.ReadOnly = true;
            this.txtOutputSTT.Size = new System.Drawing.Size(776, 105);
            this.txtOutputSTT.TabIndex = 0;
            this.txtOutputSTT.Text = "";
            // 
            // SpeechFast
            // 
            this.SpeechFast.AutoSize = true;
            this.SpeechFast.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SpeechFast.Location = new System.Drawing.Point(281, 132);
            this.SpeechFast.Name = "SpeechFast";
            this.SpeechFast.Size = new System.Drawing.Size(118, 20);
            this.SpeechFast.TabIndex = 4;
            this.SpeechFast.Text = "Konuşma Hızı";
            // 
            // Volume
            // 
            this.Volume.AutoSize = true;
            this.Volume.Location = new System.Drawing.Point(523, 132);
            this.Volume.Name = "Volume";
            this.Volume.Size = new System.Drawing.Size(110, 20);
            this.Volume.TabIndex = 4;
            this.Volume.Text = "Ses Seviyesi";
            // 
            // btnSpeak
            // 
            this.btnSpeak.Location = new System.Drawing.Point(693, 135);
            this.btnSpeak.Name = "btnSpeak";
            this.btnSpeak.Size = new System.Drawing.Size(98, 29);
            this.btnSpeak.TabIndex = 3;
            this.btnSpeak.Text = "Seslendir";
            this.btnSpeak.UseVisualStyleBackColor = true;
            this.btnSpeak.Click += new System.EventHandler(this.btnSpeak_Click);
            // 
            // trackVolume
            // 
            this.trackVolume.Location = new System.Drawing.Point(469, 155);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(212, 45);
            this.trackVolume.TabIndex = 2;
            this.trackVolume.Value = 100;
            // 
            // trackRate
            // 
            this.trackRate.Location = new System.Drawing.Point(234, 155);
            this.trackRate.Minimum = -10;
            this.trackRate.Name = "trackRate";
            this.trackRate.Size = new System.Drawing.Size(212, 45);
            this.trackRate.TabIndex = 1;
            // 
            // txtInputTTS
            // 
            this.txtInputTTS.Location = new System.Drawing.Point(15, 25);
            this.txtInputTTS.Name = "txtInputTTS";
            this.txtInputTTS.Size = new System.Drawing.Size(776, 104);
            this.txtInputTTS.TabIndex = 0;
            this.txtInputTTS.Text = "";
            this.txtInputTTS.TextChanged += new System.EventHandler(this.txtInputTTS_TextChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 450);
            this.Controls.Add(this.groupBoxTTS);
            this.Name = "MainForm";
            this.Text = "Speech App";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBoxTTS.ResumeLayout(false);
            this.groupBoxTTS.PerformLayout();
            this.groupBoxSTT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackRate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxTTS;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.TrackBar trackVolume;
        private System.Windows.Forms.TrackBar trackRate;
        private System.Windows.Forms.RichTextBox txtInputTTS;
        private System.Windows.Forms.ComboBox cmbVoices;
        private System.Windows.Forms.GroupBox groupBoxSTT;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.RichTextBox txtOutputSTT;
        private System.Windows.Forms.Label SpeechFast;
        private System.Windows.Forms.Label Volume;
        private System.Windows.Forms.Button btnStop;
    }
}

