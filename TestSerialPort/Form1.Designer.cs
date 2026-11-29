namespace TestSerialPort
{
	partial class Form1
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.panel1 = new System.Windows.Forms.Panel();
			this.cmbStations = new System.Windows.Forms.ComboBox();
			this.lblStationTitle = new System.Windows.Forms.Label();
			this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
			this.picCameraStream = new System.Windows.Forms.PictureBox();
			this.lblWeight = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.picCameraStream)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.cmbStations);
			this.panel1.Controls.Add(this.lblStationTitle);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(490, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(481, 509);
			this.panel1.TabIndex = 1;
			// 
			// cmbStations
			// 
			this.cmbStations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbStations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cmbStations.Font = new System.Drawing.Font("IRANYekanFN", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cmbStations.FormattingEnabled = true;
			this.cmbStations.Location = new System.Drawing.Point(247, 36);
			this.cmbStations.Name = "cmbStations";
			this.cmbStations.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.cmbStations.Size = new System.Drawing.Size(203, 36);
			this.cmbStations.TabIndex = 8;
			this.cmbStations.SelectedIndexChanged += new System.EventHandler(this.cmbStations_SelectedIndexChanged);
			// 
			// lblStationTitle
			// 
			this.lblStationTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lblStationTitle.AutoSize = true;
			this.lblStationTitle.Font = new System.Drawing.Font("IRANYekanFN", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.lblStationTitle.Location = new System.Drawing.Point(410, 14);
			this.lblStationTitle.Name = "lblStationTitle";
			this.lblStationTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.lblStationTitle.Size = new System.Drawing.Size(44, 19);
			this.lblStationTitle.TabIndex = 7;
			this.lblStationTitle.Text = "ایستگاه";
			this.lblStationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(974, 515);
			this.tableLayoutPanel1.TabIndex = 1;
			// 
			// tableLayoutPanel2
			// 
			this.tableLayoutPanel2.ColumnCount = 1;
			this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel2.Controls.Add(this.picCameraStream, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.lblWeight, 0, 1);
			this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 3;
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
			this.tableLayoutPanel2.Size = new System.Drawing.Size(481, 509);
			this.tableLayoutPanel2.TabIndex = 0;
			// 
			// picCameraStream
			// 
			this.picCameraStream.Dock = System.Windows.Forms.DockStyle.Fill;
			this.picCameraStream.Location = new System.Drawing.Point(3, 3);
			this.picCameraStream.Name = "picCameraStream";
			this.picCameraStream.Size = new System.Drawing.Size(475, 350);
			this.picCameraStream.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.picCameraStream.TabIndex = 0;
			this.picCameraStream.TabStop = false;
			// 
			// lblWeight
			// 
			this.lblWeight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblWeight.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblWeight.ForeColor = System.Drawing.Color.ForestGreen;
			this.lblWeight.Location = new System.Drawing.Point(3, 356);
			this.lblWeight.Name = "lblWeight";
			this.lblWeight.Size = new System.Drawing.Size(475, 101);
			this.lblWeight.TabIndex = 1;
			this.lblWeight.Text = "4300 Kg";
			this.lblWeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(974, 515);
			this.Controls.Add(this.tableLayoutPanel1);
			this.Name = "Form1";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.FrmWeighting_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.picCameraStream)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.ComboBox cmbStations;
		private System.Windows.Forms.Label lblStationTitle;
		private System.IO.Ports.SerialPort serialPort1;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
		private System.Windows.Forms.PictureBox picCameraStream;
		private System.Windows.Forms.Label lblWeight;
	}
}

