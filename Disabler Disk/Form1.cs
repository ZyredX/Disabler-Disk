using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Disabler_Disk
{
    public partial class Form1 : Form
    {
        private string discoId = @"SCSI\DISK&VEN_&PROD_ST1000LM035-1RK1\4&15C244E0&0&000000";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TopMost = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EjecutarComandoPowerShell($"Enable-PnpDevice -InstanceId '{discoId}' -Confirm:$false");
            MessageBox.Show("Disco Activado");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EjecutarComandoPowerShell($"Disable-PnpDevice -InstanceId '{discoId}' -Confirm:$false");
            MessageBox.Show("Disco Desactivado");
        }
        private void EjecutarComandoPowerShell(string comando)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "powershell.exe";
            psi.Arguments = $"-Command \"{comando}\"";
            psi.Verb = "runas"; // Esto pide permisos de administrador
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(psi);
        }
    }
}
