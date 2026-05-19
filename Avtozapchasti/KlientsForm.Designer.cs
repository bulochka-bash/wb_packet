namespace Avtozapchasti
{
    partial class KlientsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KlientsForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.KlientUserNameLabel = new System.Windows.Forms.Label();
            this.orderCountToBuy = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.zakazCount = new System.Windows.Forms.Label();
            this.zakazCost = new System.Windows.Forms.Label();
            this.CreateZakazBtn = new System.Windows.Forms.Button();
            this.zakazName = new System.Windows.Forms.Label();
            this.zakazId = new System.Windows.Forms.Label();
            this.TitleBarPanel = new System.Windows.Forms.Panel();
            this.ExitButton = new System.Windows.Forms.Button();
            this.TablePanel = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.separatorLine = new System.Windows.Forms.Panel();
            this.myOrdersDataGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.TitleBarPanel.SuspendLayout();
            this.TablePanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myOrdersDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 36;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnF2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(568, 609);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // KlientUserNameLabel
            // 
            this.KlientUserNameLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.KlientUserNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.KlientUserNameLabel.Location = new System.Drawing.Point(12, 11);
            this.KlientUserNameLabel.Name = "KlientUserNameLabel";
            this.KlientUserNameLabel.Size = new System.Drawing.Size(312, 30);
            this.KlientUserNameLabel.TabIndex = 1;
            this.KlientUserNameLabel.Text = "Клиент: UserName";
            this.KlientUserNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // orderCountToBuy
            // 
            this.orderCountToBuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.orderCountToBuy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.orderCountToBuy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.orderCountToBuy.Location = new System.Drawing.Point(58, 294);
            this.orderCountToBuy.Mask = "0000000000";
            this.orderCountToBuy.Name = "orderCountToBuy";
            this.orderCountToBuy.Size = new System.Drawing.Size(346, 29);
            this.orderCountToBuy.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(55, 248);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "Количество на покупку:";
            // 
            // zakazCount
            // 
            this.zakazCount.AutoSize = true;
            this.zakazCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.zakazCount.Location = new System.Drawing.Point(55, 206);
            this.zakazCount.Name = "zakazCount";
            this.zakazCount.Size = new System.Drawing.Size(176, 20);
            this.zakazCount.TabIndex = 7;
            this.zakazCount.Text = "Количество на складе: 0";
            // 
            // zakazCost
            // 
            this.zakazCost.AutoSize = true;
            this.zakazCost.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.zakazCost.Location = new System.Drawing.Point(55, 170);
            this.zakazCost.Name = "zakazCost";
            this.zakazCost.Size = new System.Drawing.Size(72, 20);
            this.zakazCost.TabIndex = 6;
            this.zakazCost.Text = "Цена: 0 ₽";
            // 
            // CreateZakazBtn
            // 
            this.CreateZakazBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.CreateZakazBtn.FlatAppearance.BorderSize = 0;
            this.CreateZakazBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CreateZakazBtn.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CreateZakazBtn.ForeColor = System.Drawing.Color.White;
            this.CreateZakazBtn.Location = new System.Drawing.Point(58, 346);
            this.CreateZakazBtn.Name = "CreateZakazBtn";
            this.CreateZakazBtn.Size = new System.Drawing.Size(345, 45);
            this.CreateZakazBtn.TabIndex = 5;
            this.CreateZakazBtn.Text = "Оформить заказ";
            this.CreateZakazBtn.UseVisualStyleBackColor = false;
            this.CreateZakazBtn.Click += new System.EventHandler(this.CreateZakazBtn_Click);
            // 
            // zakazName
            // 
            this.zakazName.AutoSize = true;
            this.zakazName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.zakazName.Location = new System.Drawing.Point(55, 134);
            this.zakazName.Name = "zakazName";
            this.zakazName.Size = new System.Drawing.Size(93, 20);
            this.zakazName.TabIndex = 4;
            this.zakazName.Text = "Запчасть: —";
            // 
            // zakazId
            // 
            this.zakazId.AutoSize = true;
            this.zakazId.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.zakazId.Location = new System.Drawing.Point(55, 99);
            this.zakazId.Name = "zakazId";
            this.zakazId.Size = new System.Drawing.Size(115, 20);
            this.zakazId.TabIndex = 3;
            this.zakazId.Text = "ID_Запчасти: —";
            // 
            // TitleBarPanel
            // 
            this.TitleBarPanel.BackColor = System.Drawing.Color.White;
            this.TitleBarPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TitleBarPanel.Controls.Add(this.ExitButton);
            this.TitleBarPanel.Controls.Add(this.KlientUserNameLabel);
            this.TitleBarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleBarPanel.Location = new System.Drawing.Point(0, 0);
            this.TitleBarPanel.Margin = new System.Windows.Forms.Padding(2);
            this.TitleBarPanel.Name = "TitleBarPanel";
            this.TitleBarPanel.Size = new System.Drawing.Size(1080, 53);
            this.TitleBarPanel.TabIndex = 3;
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.ExitButton.FlatAppearance.BorderSize = 0;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButton.ForeColor = System.Drawing.Color.White;
            this.ExitButton.Location = new System.Drawing.Point(962, 11);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(100, 31);
            this.ExitButton.TabIndex = 2;
            this.ExitButton.Text = "Выход";
            this.ExitButton.UseVisualStyleBackColor = false;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // TablePanel
            // 
            this.TablePanel.BackColor = System.Drawing.Color.White;
            this.TablePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TablePanel.Controls.Add(this.dataGridView1);
            this.TablePanel.Location = new System.Drawing.Point(22, 67);
            this.TablePanel.Margin = new System.Windows.Forms.Padding(2);
            this.TablePanel.Name = "TablePanel";
            this.TablePanel.Size = new System.Drawing.Size(570, 611);
            this.TablePanel.TabIndex = 4;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControl1.ItemSize = new System.Drawing.Size(270, 50);
            this.tabControl1.Location = new System.Drawing.Point(597, 70);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(35, 3);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(482, 607);
            this.tabControl1.TabIndex = 6;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.zakazId);
            this.tabPage1.Controls.Add(this.zakazName);
            this.tabPage1.Controls.Add(this.orderCountToBuy);
            this.tabPage1.Controls.Add(this.CreateZakazBtn);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.zakazCost);
            this.tabPage1.Controls.Add(this.zakazCount);
            this.tabPage1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabPage1.Location = new System.Drawing.Point(4, 54);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(474, 549);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Оформление заказа";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.myOrdersDataGrid);
            this.tabPage2.Location = new System.Drawing.Point(4, 54);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(474, 549);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Мои заказы";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // separatorLine
            // 
            this.separatorLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.separatorLine.Location = new System.Drawing.Point(620, 68);
            this.separatorLine.Margin = new System.Windows.Forms.Padding(2);
            this.separatorLine.Name = "separatorLine";
            this.separatorLine.Size = new System.Drawing.Size(220, 2);
            this.separatorLine.TabIndex = 12;
            // 
            // myOrdersDataGrid
            // 
            this.myOrdersDataGrid.AllowUserToAddRows = false;
            this.myOrdersDataGrid.AllowUserToDeleteRows = false;
            this.myOrdersDataGrid.AllowUserToResizeColumns = false;
            this.myOrdersDataGrid.AllowUserToResizeRows = false;
            this.myOrdersDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.myOrdersDataGrid.BackgroundColor = System.Drawing.Color.White;
            this.myOrdersDataGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.myOrdersDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.myOrdersDataGrid.ColumnHeadersHeight = 36;
            this.myOrdersDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.myOrdersDataGrid.DefaultCellStyle = dataGridViewCellStyle4;
            this.myOrdersDataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.myOrdersDataGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnF2;
            this.myOrdersDataGrid.EnableHeadersVisualStyles = false;
            this.myOrdersDataGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.myOrdersDataGrid.Location = new System.Drawing.Point(3, 3);
            this.myOrdersDataGrid.Name = "myOrdersDataGrid";
            this.myOrdersDataGrid.ReadOnly = true;
            this.myOrdersDataGrid.RowHeadersWidth = 51;
            this.myOrdersDataGrid.RowTemplate.Height = 28;
            this.myOrdersDataGrid.Size = new System.Drawing.Size(468, 543);
            this.myOrdersDataGrid.TabIndex = 1;
            // 
            // KlientsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(233)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1080, 690);
            this.Controls.Add(this.separatorLine);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.TablePanel);
            this.Controls.Add(this.TitleBarPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "KlientsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Магазин автозапчастей — Каталог запчастей";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.TitleBarPanel.ResumeLayout(false);
            this.TablePanel.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.myOrdersDataGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label KlientUserNameLabel;
        private System.Windows.Forms.Button CreateZakazBtn;
        private System.Windows.Forms.Label zakazName;
        private System.Windows.Forms.Label zakazId;
        private System.Windows.Forms.Label zakazCost;
        private System.Windows.Forms.Label zakazCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox orderCountToBuy;
        private System.Windows.Forms.Panel TitleBarPanel;
        private System.Windows.Forms.Button ExitButton;
        private System.Windows.Forms.Panel TablePanel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel separatorLine;
        private System.Windows.Forms.DataGridView myOrdersDataGrid;
    }
}