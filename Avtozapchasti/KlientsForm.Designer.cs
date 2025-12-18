namespace Avtozapchasti
{
    partial class KlientsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.KlientUserNameLabel = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.zakazCountToBuy = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.zakazCount = new System.Windows.Forms.Label();
            this.zakazCost = new System.Windows.Forms.Label();
            this.CreateZakazBtn = new System.Windows.Forms.Button();
            this.zakazName = new System.Windows.Forms.Label();
            this.zakazId = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnF2;
            this.dataGridView1.Location = new System.Drawing.Point(29, 38);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(604, 777);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // KlientUserNameLabel
            // 
            this.KlientUserNameLabel.AutoSize = true;
            this.KlientUserNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KlientUserNameLabel.Location = new System.Drawing.Point(661, 38);
            this.KlientUserNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.KlientUserNameLabel.Name = "KlientUserNameLabel";
            this.KlientUserNameLabel.Size = new System.Drawing.Size(315, 69);
            this.KlientUserNameLabel.TabIndex = 1;
            this.KlientUserNameLabel.Text = "UserName";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.zakazCountToBuy);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.zakazCount);
            this.groupBox1.Controls.Add(this.zakazCost);
            this.groupBox1.Controls.Add(this.CreateZakazBtn);
            this.groupBox1.Controls.Add(this.zakazName);
            this.groupBox1.Controls.Add(this.zakazId);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(675, 162);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(749, 641);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Оформление заказа";
            // 
            // zakazCountToBuy
            // 
            this.zakazCountToBuy.Location = new System.Drawing.Point(111, 418);
            this.zakazCountToBuy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.zakazCountToBuy.Mask = "0000";
            this.zakazCountToBuy.Name = "zakazCountToBuy";
            this.zakazCountToBuy.Size = new System.Drawing.Size(425, 41);
            this.zakazCountToBuy.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(104, 342);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 36);
            this.label1.TabIndex = 8;
            this.label1.Text = "Количество на покупку:";
            // 
            // zakazCount
            // 
            this.zakazCount.AutoSize = true;
            this.zakazCount.Location = new System.Drawing.Point(104, 273);
            this.zakazCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.zakazCount.Name = "zakazCount";
            this.zakazCount.Size = new System.Drawing.Size(346, 36);
            this.zakazCount.TabIndex = 7;
            this.zakazCount.Text = "Количество на складе:";
            // 
            // zakazCost
            // 
            this.zakazCost.AutoSize = true;
            this.zakazCost.Location = new System.Drawing.Point(104, 207);
            this.zakazCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.zakazCost.Name = "zakazCost";
            this.zakazCost.Size = new System.Drawing.Size(96, 36);
            this.zakazCost.TabIndex = 6;
            this.zakazCost.Text = "Цена:";
            // 
            // CreateZakazBtn
            // 
            this.CreateZakazBtn.BackColor = System.Drawing.Color.White;
            this.CreateZakazBtn.Location = new System.Drawing.Point(111, 486);
            this.CreateZakazBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CreateZakazBtn.Name = "CreateZakazBtn";
            this.CreateZakazBtn.Size = new System.Drawing.Size(427, 69);
            this.CreateZakazBtn.TabIndex = 5;
            this.CreateZakazBtn.Text = "Оформить";
            this.CreateZakazBtn.UseVisualStyleBackColor = false;
            this.CreateZakazBtn.Click += new System.EventHandler(this.CreateZakaz);
            // 
            // zakazName
            // 
            this.zakazName.AutoSize = true;
            this.zakazName.Location = new System.Drawing.Point(104, 140);
            this.zakazName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.zakazName.Name = "zakazName";
            this.zakazName.Size = new System.Drawing.Size(161, 36);
            this.zakazName.TabIndex = 4;
            this.zakazName.Text = "Запчасть:";
            // 
            // zakazId
            // 
            this.zakazId.AutoSize = true;
            this.zakazId.Location = new System.Drawing.Point(104, 58);
            this.zakazId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.zakazId.Name = "zakazId";
            this.zakazId.Size = new System.Drawing.Size(52, 36);
            this.zakazId.TabIndex = 3;
            this.zakazId.Text = "ID:";
            // 
            // KlientsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Blue;
            this.ClientSize = new System.Drawing.Size(1440, 830);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.KlientUserNameLabel);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "KlientsForm";
            this.Text = "KlientsForm";
            this.Load += new System.EventHandler(this.KlientsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label KlientUserNameLabel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button CreateZakazBtn;
        private System.Windows.Forms.Label zakazName;
        private System.Windows.Forms.Label zakazId;
        private System.Windows.Forms.Label zakazCost;
        private System.Windows.Forms.Label zakazCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox zakazCountToBuy;
    }
}