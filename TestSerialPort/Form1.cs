using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestSerialPort
{
	public partial class Form1 : Form
	{
		private Thread _cameraThread;
		private bool _isRunning = false;

		public Form1()
		{
			InitializeComponent();
		}

		private List<dynamic> stations = new List<dynamic>()
		{
			new
			{
				Id = 1,
				Name = "ایستگاه توزین یک",
				Com = "COM6",
				BaudRate = 19200,
				DataBits = 8,
				CameraRTSP = "rtsp://admin:makhfi72@192.168.1.134:554/cam/realmonitor?channel=1&subtype=0"
			}
		};

		private async void FrmWeighting_Load(object sender, EventArgs e)
		{
			cmbStations.DataSource = stations;

			cmbStations.DisplayMember = "Name";
			cmbStations.ValueMember = "Id";
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			CloseSerialPort();
		}

		private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			string data = serialPort1.ReadExisting();

			BeginInvoke(new MethodInvoker(() =>
			{
				lblWeight.Text = data;
			}));
		}

		private void btnConnect_Click(object sender, EventArgs e)
		{
			try
			{
				if (!serialPort1.IsOpen)
				{
					serialPort1.Open();


					MessageBox.Show("Connected.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void cmbStations_SelectedIndexChanged(object sender, EventArgs e)
		{
			dynamic station = cmbStations.SelectedItem;

			if (station == null)
				return;

			CloseSerialPort();

			OpenSerialPort(
				station.Com,
				station.BaudRate,
				station.DataBits);
		}

		private void OpenSerialPort(string portName, int baudRate, int dataBits)
		{
			try
			{
				serialPort1 = new SerialPort();

				serialPort1.PortName = portName;
				serialPort1.BaudRate = baudRate;
				serialPort1.DataBits = dataBits;
				serialPort1.Parity = Parity.None;
				serialPort1.StopBits = StopBits.One;

				serialPort1.DataReceived += SerialPort_DataReceived;

				serialPort1.Open();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void CloseSerialPort()
		{
			if (serialPort1 == null)
				return;

			try
			{
				serialPort1.DataReceived -= SerialPort_DataReceived;

				if (serialPort1.IsOpen)
					serialPort1.Close();

				serialPort1.Dispose();
			}
			catch
			{
			}

			serialPort1 = null;
		}
	}
}
