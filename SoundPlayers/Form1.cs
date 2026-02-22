using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace SoundPlayers
{
    public partial class Form1 : Form
    {
        private SoundPlayer soundPlayer;
        private string currentFilePath;
        public Form1()
        {
            InitializeComponent();
            soundPlayer = new SoundPlayer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            soundPlayer.Stop();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "WaV files (*.wav)|*.wav|All files (*.*)}|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = openFileDialog.FileName;
                    lblcurrentfile.Text = $"current file: {System.IO.Path.GetFileName(currentFilePath)}";
                    soundPlayer.SoundLocation = currentFilePath;



                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                soundPlayer.SoundLocation = currentFilePath;
                soundPlayer.Load();
                soundPlayer.Play();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //note: soundplayer does not support pause functionality. this is a limitation.
            MessageBox.Show("pause functionality is not suppoered by soundplayer.");


        }
    }
}