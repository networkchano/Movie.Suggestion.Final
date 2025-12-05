using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Movie.Suggestion.Final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        { }
            private async Task<Image> LoadImageAsync(string urlOrPath)
        {
            if (File.Exists(urlOrPath)) return Image.FromFile(urlOrPath);
            using (var client = new HttpClient())
            {
                var data = await client.GetByteArrayAsync(urlOrPath);
                using (var ms = new MemoryStream(data)) return Image.FromStream(ms);
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }

