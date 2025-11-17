using System.IO.Ports;

namespace SerialReader
{
    public partial class Form1 : Form
    {
        private SerialPort serial = new SerialPort();
        public Form1()
        {
            InitializeComponent();
        }

        private void RefreshPorts()
        {
            cmbPorts.Items.Clear();
            foreach (var porta in SerialPort.GetPortNames())
            {
                cmbPorts.Items.Add(porta);
            }
            if (cmbPorts.Items.Count > 0)
            {
                cmbPorts.SelectedIndex = 0;
            }
        }

        private void Serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string linha = serial.ReadLine();

                // Atualizar interface na thread correta
                this.Invoke(new Action(() =>
                {
                    txtLog.AppendText(linha + Environment.NewLine);
                    // Rolar para o final
                    txtLog.SelectionStart = txtLog.Text.Length;
                    txtLog.ScrollToCaret();
                }));
            }
            catch (Exception ex)
            {
                // Erro ao ler (opcional: exibir no log)
            }
        }
        private void foreverForm1_Click(object sender, EventArgs e)
        {
            RefreshPorts();
            serial.DataReceived += Serial_DataReceived;
        }

        private void foreverComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (cmbPorts.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma porta COM");
                return;
            }

            try
            {
                if (!serial.IsOpen)
                {
                    serial.PortName = cmbPorts.SelectedItem.ToString();
                    serial.BaudRate = 9600;
                    serial.Open();
                    lblStatus.Text = "Conectado";
                    lblStatus.ForeColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir porta: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (serial.IsOpen)
                {
                    serial.Close();
                }
                lblStatus.Text = "Desconectado";
                lblStatus.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao fechar porta: " + ex.Message);
            }
        }
    }
}
