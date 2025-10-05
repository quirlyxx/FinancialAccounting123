namespace FinancialAccounting
{
    partial class ReportInFrm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            dataGridView1 = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            Amount = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            checkBox1 = new CheckBox();
            label3 = new Label();
            lbl_amount = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dtp_end = new DateTimePicker();
            dtp_Start = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            chart_in = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart_in).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Font = new Font("Segoe UI", 14F);
            groupBox1.Location = new Point(10, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(645, 502);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Таблиця доходів";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, Description, Amount, Date });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 28);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(639, 471);
            dataGridView1.TabIndex = 0;
            // 
            // Id
            // 
            Id.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // Description
            // 
            Description.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Description.HeaderText = "Опис доходу";
            Description.Name = "Description";
            Description.ReadOnly = true;
            // 
            // Amount
            // 
            Amount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Amount.HeaderText = "Сума";
            Amount.Name = "Amount";
            Amount.ReadOnly = true;
            // 
            // Date
            // 
            Date.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Date.HeaderText = "Дата";
            Date.Name = "Date";
            Date.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(lbl_amount);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(dtp_end);
            groupBox2.Controls.Add(dtp_Start);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Font = new Font("Segoe UI", 14F);
            groupBox2.Location = new Point(10, 520);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1326, 170);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Керування";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(487, 72);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(313, 29);
            checkBox1.TabIndex = 10;
            checkBox1.Text = "Групування доходів за місяцями";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(487, 44);
            label3.Name = "label3";
            label3.Size = new Size(56, 25);
            label3.TabIndex = 9;
            label3.Text = "Сума";
            // 
            // lbl_amount
            // 
            lbl_amount.AutoSize = true;
            lbl_amount.Location = new Point(549, 45);
            lbl_amount.Name = "lbl_amount";
            lbl_amount.Size = new Size(22, 25);
            lbl_amount.TabIndex = 8;
            lbl_amount.Text = "0";
            // 
            // button3
            // 
            button3.Location = new Point(487, 108);
            button3.Name = "button3";
            button3.Size = new Size(158, 32);
            button3.TabIndex = 6;
            button3.Text = "Всі записи";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(1166, 115);
            button2.Name = "button2";
            button2.Size = new Size(144, 32);
            button2.TabIndex = 5;
            button2.Text = "Закрити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(314, 45);
            button1.Name = "button1";
            button1.Size = new Size(158, 96);
            button1.TabIndex = 4;
            button1.Text = "Застосувати";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dtp_end
            // 
            dtp_end.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtp_end.Format = DateTimePickerFormat.Custom;
            dtp_end.Location = new Point(104, 108);
            dtp_end.Name = "dtp_end";
            dtp_end.Size = new Size(204, 32);
            dtp_end.TabIndex = 3;
            // 
            // dtp_Start
            // 
            dtp_Start.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtp_Start.Format = DateTimePickerFormat.Custom;
            dtp_Start.Location = new Point(104, 44);
            dtp_Start.Name = "dtp_Start";
            dtp_Start.Size = new Size(204, 32);
            dtp_Start.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 115);
            label2.Name = "label2";
            label2.Size = new Size(70, 25);
            label2.TabIndex = 1;
            label2.Text = "Кінець";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 51);
            label1.Name = "label1";
            label1.Size = new Size(86, 25);
            label1.TabIndex = 0;
            label1.Text = "Початок";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chart_in);
            groupBox3.Font = new Font("Segoe UI", 14F);
            groupBox3.Location = new Point(661, 26);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(675, 488);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Діаграма";
            // 
            // chart_in
            // 
            chartArea1.Name = "ChartArea1";
            chart_in.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart_in.Legends.Add(legend1);
            chart_in.Location = new Point(6, 31);
            chart_in.Name = "chart_in";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart_in.Series.Add(series1);
            chart_in.Size = new Size(663, 451);
            chart_in.TabIndex = 0;
            chart_in.Text = "Діаграма доходів";
            // 
            // ReportInFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 702);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "ReportInFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Звіт про доходи";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart_in).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button button2;
        private System.Windows.Forms.Button button1;
        private DateTimePicker dtp_end;
        private DateTimePicker dtp_Start;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private System.Windows.Forms.Button button3;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Amount;
        private DataGridViewTextBoxColumn Date;
        private Label label3;
        private Label lbl_amount;
        private GroupBox groupBox3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_in;
        private CheckBox checkBox1;
    }
}