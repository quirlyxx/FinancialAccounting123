namespace FinancialAccounting
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            groupBox5 = new GroupBox();
            button3 = new Button();
            button2 = new Button();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            txt_in_suma = new TextBox();
            label2 = new Label();
            txt_in_comment = new TextBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            dgrv_in = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            Amount = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            groupBox6 = new GroupBox();
            btn_out_refresh = new Button();
            btn_out_delete = new Button();
            dateTimePicker2 = new DateTimePicker();
            btn_out_add = new Button();
            txt_out_suma = new TextBox();
            label3 = new Label();
            txt_out_coment = new TextBox();
            label4 = new Label();
            groupBox4 = new GroupBox();
            dgrv_out = new DataGridView();
            IdOut = new DataGridViewTextBoxColumn();
            DescriptionOut = new DataGridViewTextBoxColumn();
            AmountOut = new DataGridViewTextBoxColumn();
            DateOut = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            copyToolStripMenuItem = new ToolStripMenuItem();
            pasteToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgrv_in).BeginInit();
            groupBox2.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgrv_out).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(groupBox5);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            groupBox1.Location = new Point(9, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1239, 345);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Доходи";
            // 
            // groupBox5
            // 
            groupBox5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox5.Controls.Add(button3);
            groupBox5.Controls.Add(button2);
            groupBox5.Controls.Add(dateTimePicker1);
            groupBox5.Controls.Add(button1);
            groupBox5.Controls.Add(txt_in_suma);
            groupBox5.Controls.Add(label2);
            groupBox5.Controls.Add(txt_in_comment);
            groupBox5.Controls.Add(label1);
            groupBox5.Location = new Point(9, 229);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(1221, 100);
            groupBox5.TabIndex = 1;
            groupBox5.TabStop = false;
            groupBox5.Text = "Керування доходами";
            // 
            // button3
            // 
            button3.BackColor = Color.Turquoise;
            button3.Image = Properties.Resources.icons8_refresh_30;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(1094, 23);
            button3.Name = "button3";
            button3.Size = new Size(126, 48);
            button3.TabIndex = 5;
            button3.Text = "Оновити";
            button3.TextAlign = ContentAlignment.MiddleRight;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.RosyBrown;
            button2.ForeColor = Color.Black;
            button2.Image = Properties.Resources.icons8_delete_24;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(957, 22);
            button2.Name = "button2";
            button2.Size = new Size(134, 49);
            button2.TabIndex = 4;
            button2.Text = "Видалити";
            button2.TextAlign = ContentAlignment.MiddleRight;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dateTimePicker1.Font = new Font("Segoe UI", 14F);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(593, 39);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(201, 32);
            dateTimePicker1.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGreen;
            button1.Image = Properties.Resources.icons8_add_properties_48;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(799, 24);
            button1.Name = "button1";
            button1.Size = new Size(152, 47);
            button1.TabIndex = 3;
            button1.Text = "Додати";
            button1.TextAlign = ContentAlignment.MiddleRight;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txt_in_suma
            // 
            txt_in_suma.Font = new Font("Segoe UI", 14F);
            txt_in_suma.Location = new Point(461, 39);
            txt_in_suma.Name = "txt_in_suma";
            txt_in_suma.Size = new Size(126, 32);
            txt_in_suma.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(396, 43);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 0;
            label2.Text = "Сума";
            // 
            // txt_in_comment
            // 
            txt_in_comment.Font = new Font("Segoe UI", 14F);
            txt_in_comment.Location = new Point(104, 35);
            txt_in_comment.Name = "txt_in_comment";
            txt_in_comment.Size = new Size(286, 32);
            txt_in_comment.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 42);
            label1.Name = "label1";
            label1.Size = new Size(104, 25);
            label1.TabIndex = 0;
            label1.Text = "Коментар";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(dgrv_in);
            groupBox3.Location = new Point(6, 31);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1227, 192);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Таблиця доходів";
            // 
            // dgrv_in
            // 
            dgrv_in.AllowUserToAddRows = false;
            dgrv_in.AllowUserToDeleteRows = false;
            dgrv_in.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgrv_in.Columns.AddRange(new DataGridViewColumn[] { Id, Description, Amount, Date });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgrv_in.DefaultCellStyle = dataGridViewCellStyle3;
            dgrv_in.Dock = DockStyle.Fill;
            dgrv_in.Location = new Point(3, 28);
            dgrv_in.Name = "dgrv_in";
            dgrv_in.Size = new Size(1221, 161);
            dgrv_in.TabIndex = 0;
            dgrv_in.CellEndEdit += dgrv_in_CellEndEdit;
            // 
            // Id
            // 
            Id.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // Description
            // 
            Description.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Description.HeaderText = "Опис доходу";
            Description.Name = "Description";
            // 
            // Amount
            // 
            Amount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            Amount.DefaultCellStyle = dataGridViewCellStyle1;
            Amount.HeaderText = "Сума";
            Amount.Name = "Amount";
            // 
            // Date
            // 
            Date.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Format = "F";
            dataGridViewCellStyle2.NullValue = null;
            Date.DefaultCellStyle = dataGridViewCellStyle2;
            Date.HeaderText = "Дата";
            Date.Name = "Date";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(groupBox6);
            groupBox2.Controls.Add(groupBox4);
            groupBox2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            groupBox2.Location = new Point(9, 387);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1239, 365);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Витрати";
            // 
            // groupBox6
            // 
            groupBox6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox6.Controls.Add(btn_out_refresh);
            groupBox6.Controls.Add(btn_out_delete);
            groupBox6.Controls.Add(dateTimePicker2);
            groupBox6.Controls.Add(btn_out_add);
            groupBox6.Controls.Add(txt_out_suma);
            groupBox6.Controls.Add(label3);
            groupBox6.Controls.Add(txt_out_coment);
            groupBox6.Controls.Add(label4);
            groupBox6.Location = new Point(15, 253);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(1221, 114);
            groupBox6.TabIndex = 1;
            groupBox6.TabStop = false;
            groupBox6.Text = "Керування видатками";
            // 
            // btn_out_refresh
            // 
            btn_out_refresh.BackColor = Color.Turquoise;
            btn_out_refresh.Image = Properties.Resources.icons8_refresh_30;
            btn_out_refresh.ImageAlign = ContentAlignment.MiddleLeft;
            btn_out_refresh.Location = new Point(1096, 37);
            btn_out_refresh.Name = "btn_out_refresh";
            btn_out_refresh.Size = new Size(124, 51);
            btn_out_refresh.TabIndex = 13;
            btn_out_refresh.Text = "Оновити";
            btn_out_refresh.TextAlign = ContentAlignment.MiddleRight;
            btn_out_refresh.UseVisualStyleBackColor = false;
            btn_out_refresh.Click += btn_out_refresh_Click;
            // 
            // btn_out_delete
            // 
            btn_out_delete.BackColor = Color.RosyBrown;
            btn_out_delete.Image = Properties.Resources.icons8_delete_24;
            btn_out_delete.ImageAlign = ContentAlignment.MiddleLeft;
            btn_out_delete.Location = new Point(951, 38);
            btn_out_delete.Name = "btn_out_delete";
            btn_out_delete.Size = new Size(139, 52);
            btn_out_delete.TabIndex = 12;
            btn_out_delete.Text = "Видалити";
            btn_out_delete.TextAlign = ContentAlignment.MiddleRight;
            btn_out_delete.UseVisualStyleBackColor = false;
            btn_out_delete.Click += btn_out_delete_Click;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dateTimePicker2.Font = new Font("Segoe UI", 14F);
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(587, 58);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(207, 32);
            dateTimePicker2.TabIndex = 10;
            // 
            // btn_out_add
            // 
            btn_out_add.BackColor = Color.LightGreen;
            btn_out_add.Image = Properties.Resources.icons8_add_properties_48;
            btn_out_add.ImageAlign = ContentAlignment.MiddleLeft;
            btn_out_add.Location = new Point(794, 37);
            btn_out_add.Name = "btn_out_add";
            btn_out_add.Size = new Size(152, 53);
            btn_out_add.TabIndex = 11;
            btn_out_add.Text = "Додати";
            btn_out_add.TextAlign = ContentAlignment.MiddleRight;
            btn_out_add.UseVisualStyleBackColor = false;
            btn_out_add.Click += btn_out_add_Click;
            // 
            // txt_out_suma
            // 
            txt_out_suma.Font = new Font("Segoe UI", 14F);
            txt_out_suma.Location = new Point(455, 60);
            txt_out_suma.Name = "txt_out_suma";
            txt_out_suma.Size = new Size(126, 32);
            txt_out_suma.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(390, 60);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 6;
            label3.Text = "Сума";
            // 
            // txt_out_coment
            // 
            txt_out_coment.Font = new Font("Segoe UI", 14F);
            txt_out_coment.Location = new Point(139, 56);
            txt_out_coment.Name = "txt_out_coment";
            txt_out_coment.Size = new Size(245, 32);
            txt_out_coment.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 63);
            label4.Name = "label4";
            label4.Size = new Size(139, 25);
            label4.TabIndex = 7;
            label4.Text = "Опис видатку";
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.Controls.Add(dgrv_out);
            groupBox4.Location = new Point(12, 31);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1227, 216);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Таблиця видатків";
            // 
            // dgrv_out
            // 
            dgrv_out.AllowUserToAddRows = false;
            dgrv_out.AllowUserToDeleteRows = false;
            dgrv_out.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgrv_out.Columns.AddRange(new DataGridViewColumn[] { IdOut, DescriptionOut, AmountOut, DateOut });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgrv_out.DefaultCellStyle = dataGridViewCellStyle6;
            dgrv_out.Dock = DockStyle.Fill;
            dgrv_out.Location = new Point(3, 28);
            dgrv_out.Name = "dgrv_out";
            dgrv_out.Size = new Size(1221, 185);
            dgrv_out.TabIndex = 0;
            // 
            // IdOut
            // 
            IdOut.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IdOut.HeaderText = "Id";
            IdOut.Name = "IdOut";
            IdOut.Visible = false;
            // 
            // DescriptionOut
            // 
            DescriptionOut.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DescriptionOut.HeaderText = "Опис видатку";
            DescriptionOut.Name = "DescriptionOut";
            // 
            // AmountOut
            // 
            AmountOut.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "C2";
            dataGridViewCellStyle4.NullValue = null;
            AmountOut.DefaultCellStyle = dataGridViewCellStyle4;
            AmountOut.HeaderText = "Сума";
            AmountOut.Name = "AmountOut";
            // 
            // DateOut
            // 
            DateOut.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle5.Format = "F";
            dataGridViewCellStyle5.NullValue = null;
            DateOut.DefaultCellStyle = dataGridViewCellStyle5;
            DateOut.HeaderText = "Дата видатку";
            DateOut.Name = "DateOut";
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 14F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1260, 33);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, toolStripSeparator, exitToolStripMenuItem });
            fileToolStripMenuItem.Font = new Font("Segoe UI", 14F);
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(69, 29);
            fileToolStripMenuItem.Text = "Файл";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Image = (Image)resources.GetObject("newToolStripMenuItem.Image");
            newToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Size = new Size(318, 30);
            newToolStripMenuItem.Text = "Нова база даних";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Image = (Image)resources.GetObject("openToolStripMenuItem.Image");
            openToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(318, 30);
            openToolStripMenuItem.Text = "Вікрити базу даних";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(315, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.X;
            exitToolStripMenuItem.Size = new Size(318, 30);
            exitToolStripMenuItem.Text = "Вихід";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripSeparator3, copyToolStripMenuItem, pasteToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(57, 29);
            editToolStripMenuItem.Text = "Звіт";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(151, 6);
            // 
            // copyToolStripMenuItem
            // 
            copyToolStripMenuItem.Image = (Image)resources.GetObject("copyToolStripMenuItem.Image");
            copyToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            copyToolStripMenuItem.Size = new Size(154, 30);
            copyToolStripMenuItem.Text = "Доходи";
            copyToolStripMenuItem.Click += copyToolStripMenuItem_Click;
            // 
            // pasteToolStripMenuItem
            // 
            pasteToolStripMenuItem.Image = (Image)resources.GetObject("pasteToolStripMenuItem.Image");
            pasteToolStripMenuItem.ImageTransparentColor = Color.Magenta;
            pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            pasteToolStripMenuItem.Size = new Size(154, 30);
            pasteToolStripMenuItem.Text = "Витрати";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 764);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Персональний облік фінансів";
            WindowState = FormWindowState.Maximized;
            FormClosing += Form1_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgrv_in).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgrv_out).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DataGridView dgrv_in;
        private GroupBox groupBox4;
        private DataGridView dgrv_out;
        private GroupBox groupBox5;
        private Label label1;
        private Button button2;
        private Button button1;
        private DateTimePicker dateTimePicker1;
        private TextBox txt_in_suma;
        private Label label2;
        private TextBox txt_in_comment;
        private Button button3;
        private GroupBox groupBox6;
        private DataGridViewTextBoxColumn IdOut;
        private DataGridViewTextBoxColumn DescriptionOut;
        private DataGridViewTextBoxColumn AmountOut;
        private DataGridViewTextBoxColumn DateOut;
        private Button btn_out_refresh;
        private Button btn_out_delete;
        private DateTimePicker dateTimePicker2;
        private Button btn_out_add;
        private TextBox txt_out_suma;
        private Label label3;
        private TextBox txt_out_coment;
        private Label label4;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Amount;
        private DataGridViewTextBoxColumn Date;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ToolStripMenuItem pasteToolStripMenuItem;

    }

}
