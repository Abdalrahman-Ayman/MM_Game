using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MM_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
            this.Load += Form1_Load;
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawScene();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        void DrawScene()
        {
            Graphics g = this.CreateGraphics();
            g.Clear(Color.Black);
        }
    }
}
