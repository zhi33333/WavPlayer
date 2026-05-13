using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media; // 控制Wav音效檔播放需引用此命名空間
using System.IO;

namespace 音效撥放器
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            ofdWAVFile.Filter = "WAV Files(*.wav)|*.wav"; // 過濾條件設定為WAV檔案
            if (ofdWAVFile.ShowDialog() == DialogResult.OK) // 打開檔案對話方塊
            {
                txtPath.Text = ofdWAVFile.FileName;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            SoundPlayer player1 = new SoundPlayer(); // 建立播放器物件
            player1.SoundLocation = txtPath.Text; // 指定音效所在路徑檔名
            player1.Load(); // 將音效資料載入記憶體
            player1.Play(); // 播放音效
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            SoundPlayer player2 = new SoundPlayer(txtPath.Text); // 使用完整檔名建立物件
            player2.PlayLooping(); // 重複播放
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            FileStream fsWAV = new FileStream(txtPath.Text, FileMode.Open); // 使用檔案串流建立物件
            SoundPlayer player3 = new SoundPlayer(fsWAV);
            player3.Stop(); // 停止播放
            fsWAV.Close(); // 關閉串流
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
