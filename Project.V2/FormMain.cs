using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            CenterControl(groupBoxButtons_DLD);
        }

        private void FormMain_Resize(object sender, EventArgs e)
        {
            CenterControl(groupBoxButtons_DLD);
        }

        private void CenterControl(Control control)
        {
            control.Left = ((ClientSize.Width - control.Width) / 2);
            control.Top = ((ClientSize.Height - control.Height) / 2)-25;
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            FormEdit formedit = new FormEdit();
            formedit.ShowDialog();
        }
        private void buttonSort_Click(object sender, EventArgs e)
        {
            FormSort formsort = new FormSort();
            formsort.ShowDialog();
        }
        private void buttonAbout_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.ShowDialog();
        }
    }
}
