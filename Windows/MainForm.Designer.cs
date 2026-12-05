using System.Windows.Forms;

namespace REDaemon
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            this.components    = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text          = "REDaemon";
            this.ClientSize    = new Size(1280, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.SetStyle(ControlStyles.Opaque | ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }
    }
}
