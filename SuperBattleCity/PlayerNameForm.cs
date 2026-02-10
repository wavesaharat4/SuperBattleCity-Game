using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class PlayerNameForm : Form
    {
        public string PlayerName { get; private set; }
        public PlayerNameForm()
        {
            InitializeComponent();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            // ดึงค่าชื่อผู้เล่นจาก TextBox
            PlayerName = textBoxPlayerName.Text.Trim();

            // สร้าง GameForm และส่งชื่อผู้เล่น
            GameForm gameForm = new GameForm(); // สมมุติว่าคุณมี Constructor ที่รับชื่อผู้เล่น
            gameForm.Show(); // แสดง GameForm

            // ปิดฟอร์ม PlayerName
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
