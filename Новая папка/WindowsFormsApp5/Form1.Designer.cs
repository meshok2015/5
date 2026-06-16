namespace WindowsFormsApp5
{
    partial class Form1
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

        private void InitializeComponent()
        {
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.panelRooms = new System.Windows.Forms.Panel();
            this.btnFreeRoom = new System.Windows.Forms.Button();
            this.btnRefreshRooms = new System.Windows.Forms.Button();
            this.lblOccupancy = new System.Windows.Forms.Label();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.tabBooking = new System.Windows.Forms.TabPage();
            this.panelBooking = new System.Windows.Forms.Panel();
            this.lblClientName = new System.Windows.Forms.Label();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.lblClientPhone = new System.Windows.Forms.Label();
            this.txtClientPhone = new System.Windows.Forms.TextBox();
            this.lblBookingRoomNumber = new System.Windows.Forms.Label();
            this.txtBookingRoomNumber = new System.Windows.Forms.TextBox();
            this.lblRoomStart = new System.Windows.Forms.Label();
            this.dtRoomStart = new System.Windows.Forms.DateTimePicker();
            this.lblRoomEnd = new System.Windows.Forms.Label();
            this.dtRoomEnd = new System.Windows.Forms.DateTimePicker();
            this.lblResource = new System.Windows.Forms.Label();
            this.cmbResource = new System.Windows.Forms.ComboBox();
            this.lblResourceStart = new System.Windows.Forms.Label();
            this.dtResourceStart = new System.Windows.Forms.DateTimePicker();
            this.lblResourceEnd = new System.Windows.Forms.Label();
            this.dtResourceEnd = new System.Windows.Forms.DateTimePicker();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnRefreshBooking = new System.Windows.Forms.Button();
            this.gridBooking = new System.Windows.Forms.DataGridView();
            this.tabResources = new System.Windows.Forms.TabPage();
            this.panelResources = new System.Windows.Forms.Panel();
            this.btnFreeResource = new System.Windows.Forms.Button();
            this.btnRefreshResources = new System.Windows.Forms.Button();
            this.gridResources = new System.Windows.Forms.DataGridView();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabRooms.SuspendLayout();
            this.panelRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.tabBooking.SuspendLayout();
            this.panelBooking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBooking)).BeginInit();
            this.tabResources.SuspendLayout();
            this.panelResources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResources)).BeginInit();
            this.tabs.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabRooms
            // 
            this.tabRooms.Controls.Add(this.panelRooms);
            this.tabRooms.Controls.Add(this.gridRooms);
            this.tabRooms.Location = new System.Drawing.Point(4, 25);
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Padding = new System.Windows.Forms.Padding(3);
            this.tabRooms.Size = new System.Drawing.Size(1192, 691);
            this.tabRooms.TabIndex = 0;
            this.tabRooms.Text = "Номерной фонд";
            this.tabRooms.UseVisualStyleBackColor = true;
            // 
            // panelRooms
            // 
            this.panelRooms.Controls.Add(this.btnFreeRoom);
            this.panelRooms.Controls.Add(this.btnRefreshRooms);
            this.panelRooms.Controls.Add(this.lblOccupancy);
            this.panelRooms.Location = new System.Drawing.Point(0, 0);
            this.panelRooms.Name = "panelRooms";
            this.panelRooms.Size = new System.Drawing.Size(280, 680);
            this.panelRooms.TabIndex = 0;
            // 
            // btnFreeRoom
            // 
            this.btnFreeRoom.Location = new System.Drawing.Point(15, 20);
            this.btnFreeRoom.Name = "btnFreeRoom";
            this.btnFreeRoom.Size = new System.Drawing.Size(245, 30);
            this.btnFreeRoom.TabIndex = 0;
            this.btnFreeRoom.Text = "Освободить выбранный";
            this.btnFreeRoom.Click += new System.EventHandler(this.FreeSelectedRoom);
            // 
            // btnRefreshRooms
            // 
            this.btnRefreshRooms.Location = new System.Drawing.Point(15, 60);
            this.btnRefreshRooms.Name = "btnRefreshRooms";
            this.btnRefreshRooms.Size = new System.Drawing.Size(245, 30);
            this.btnRefreshRooms.TabIndex = 1;
            this.btnRefreshRooms.Text = "Обновить";
            this.btnRefreshRooms.Click += new System.EventHandler(this.RefreshAll);
            // 
            // lblOccupancy
            // 
            this.lblOccupancy.Location = new System.Drawing.Point(15, 115);
            this.lblOccupancy.Name = "lblOccupancy";
            this.lblOccupancy.Size = new System.Drawing.Size(250, 120);
            this.lblOccupancy.TabIndex = 2;
            this.lblOccupancy.Text = "Учет загрузки номерного фонда";
            // 
            // gridRooms
            // 
            this.gridRooms.AllowUserToAddRows = false;
            this.gridRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRooms.Location = new System.Drawing.Point(290, 10);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.ReadOnly = true;
            this.gridRooms.RowHeadersWidth = 51;
            this.gridRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRooms.Size = new System.Drawing.Size(870, 640);
            this.gridRooms.TabIndex = 1;
            // 
            // tabBooking
            // 
            this.tabBooking.Controls.Add(this.panelBooking);
            this.tabBooking.Controls.Add(this.gridBooking);
            this.tabBooking.Location = new System.Drawing.Point(4, 25);
            this.tabBooking.Name = "tabBooking";
            this.tabBooking.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooking.Size = new System.Drawing.Size(1192, 691);
            this.tabBooking.TabIndex = 1;
            this.tabBooking.Text = "Бронирование";
            this.tabBooking.UseVisualStyleBackColor = true;
            // 
            // panelBooking
            // 
            this.panelBooking.Controls.Add(this.lblClientName);
            this.panelBooking.Controls.Add(this.txtClientName);
            this.panelBooking.Controls.Add(this.lblClientPhone);
            this.panelBooking.Controls.Add(this.txtClientPhone);
            this.panelBooking.Controls.Add(this.lblBookingRoomNumber);
            this.panelBooking.Controls.Add(this.txtBookingRoomNumber);
            this.panelBooking.Controls.Add(this.lblRoomStart);
            this.panelBooking.Controls.Add(this.dtRoomStart);
            this.panelBooking.Controls.Add(this.lblRoomEnd);
            this.panelBooking.Controls.Add(this.dtRoomEnd);
            this.panelBooking.Controls.Add(this.lblResource);
            this.panelBooking.Controls.Add(this.cmbResource);
            this.panelBooking.Controls.Add(this.lblResourceStart);
            this.panelBooking.Controls.Add(this.dtResourceStart);
            this.panelBooking.Controls.Add(this.lblResourceEnd);
            this.panelBooking.Controls.Add(this.dtResourceEnd);
            this.panelBooking.Controls.Add(this.btnBook);
            this.panelBooking.Controls.Add(this.btnRefreshBooking);
            this.panelBooking.Location = new System.Drawing.Point(0, 0);
            this.panelBooking.Name = "panelBooking";
            this.panelBooking.Size = new System.Drawing.Size(320, 680);
            this.panelBooking.TabIndex = 0;
            // 
            // lblClientName
            // 
            this.lblClientName.Location = new System.Drawing.Point(15, 15);
            this.lblClientName.Name = "lblClientName";
            this.lblClientName.Size = new System.Drawing.Size(230, 20);
            this.lblClientName.TabIndex = 0;
            this.lblClientName.Text = "ФИО клиента";
            // 
            // txtClientName
            // 
            this.txtClientName.Location = new System.Drawing.Point(15, 40);
            this.txtClientName.Name = "txtClientName";
            this.txtClientName.Size = new System.Drawing.Size(245, 22);
            this.txtClientName.TabIndex = 1;
            // 
            // lblClientPhone
            // 
            this.lblClientPhone.Location = new System.Drawing.Point(15, 75);
            this.lblClientPhone.Name = "lblClientPhone";
            this.lblClientPhone.Size = new System.Drawing.Size(230, 20);
            this.lblClientPhone.TabIndex = 2;
            this.lblClientPhone.Text = "Телефон клиента";
            // 
            // txtClientPhone
            // 
            this.txtClientPhone.Location = new System.Drawing.Point(15, 100);
            this.txtClientPhone.Name = "txtClientPhone";
            this.txtClientPhone.Size = new System.Drawing.Size(245, 22);
            this.txtClientPhone.TabIndex = 3;
            // 
            // lblBookingRoomNumber
            // 
            this.lblBookingRoomNumber.Location = new System.Drawing.Point(15, 135);
            this.lblBookingRoomNumber.Name = "lblBookingRoomNumber";
            this.lblBookingRoomNumber.Size = new System.Drawing.Size(230, 20);
            this.lblBookingRoomNumber.TabIndex = 4;
            this.lblBookingRoomNumber.Text = "Номер комнаты";
            // 
            // txtBookingRoomNumber
            // 
            this.txtBookingRoomNumber.Location = new System.Drawing.Point(15, 160);
            this.txtBookingRoomNumber.Name = "txtBookingRoomNumber";
            this.txtBookingRoomNumber.Size = new System.Drawing.Size(245, 22);
            this.txtBookingRoomNumber.TabIndex = 5;
            // 
            // lblRoomStart
            // 
            this.lblRoomStart.Location = new System.Drawing.Point(15, 195);
            this.lblRoomStart.Name = "lblRoomStart";
            this.lblRoomStart.Size = new System.Drawing.Size(230, 20);
            this.lblRoomStart.TabIndex = 6;
            this.lblRoomStart.Text = "Начало брони номера";
            // 
            // dtRoomStart
            // 
            this.dtRoomStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRoomStart.Location = new System.Drawing.Point(15, 220);
            this.dtRoomStart.Name = "dtRoomStart";
            this.dtRoomStart.Size = new System.Drawing.Size(245, 22);
            this.dtRoomStart.TabIndex = 7;
            // 
            // lblRoomEnd
            // 
            this.lblRoomEnd.Location = new System.Drawing.Point(15, 255);
            this.lblRoomEnd.Name = "lblRoomEnd";
            this.lblRoomEnd.Size = new System.Drawing.Size(230, 20);
            this.lblRoomEnd.TabIndex = 8;
            this.lblRoomEnd.Text = "Окончание брони номера";
            // 
            // dtRoomEnd
            // 
            this.dtRoomEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRoomEnd.Location = new System.Drawing.Point(15, 280);
            this.dtRoomEnd.Name = "dtRoomEnd";
            this.dtRoomEnd.Size = new System.Drawing.Size(245, 22);
            this.dtRoomEnd.TabIndex = 9;
            // 
            // lblResource
            // 
            this.lblResource.Location = new System.Drawing.Point(15, 315);
            this.lblResource.Name = "lblResource";
            this.lblResource.Size = new System.Drawing.Size(230, 20);
            this.lblResource.TabIndex = 10;
            this.lblResource.Text = "Ресурс";
            // 
            // cmbResource
            // 
            this.cmbResource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResource.Location = new System.Drawing.Point(15, 340);
            this.cmbResource.Name = "cmbResource";
            this.cmbResource.Size = new System.Drawing.Size(245, 24);
            this.cmbResource.TabIndex = 11;
            // 
            // lblResourceStart
            // 
            this.lblResourceStart.Location = new System.Drawing.Point(15, 375);
            this.lblResourceStart.Name = "lblResourceStart";
            this.lblResourceStart.Size = new System.Drawing.Size(230, 20);
            this.lblResourceStart.TabIndex = 12;
            this.lblResourceStart.Text = "Начало ресурса";
            // 
            // dtResourceStart
            // 
            this.dtResourceStart.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtResourceStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtResourceStart.Location = new System.Drawing.Point(15, 400);
            this.dtResourceStart.Name = "dtResourceStart";
            this.dtResourceStart.Size = new System.Drawing.Size(245, 22);
            this.dtResourceStart.TabIndex = 13;
            // 
            // lblResourceEnd
            // 
            this.lblResourceEnd.Location = new System.Drawing.Point(15, 435);
            this.lblResourceEnd.Name = "lblResourceEnd";
            this.lblResourceEnd.Size = new System.Drawing.Size(230, 20);
            this.lblResourceEnd.TabIndex = 14;
            this.lblResourceEnd.Text = "Окончание ресурса";
            // 
            // dtResourceEnd
            // 
            this.dtResourceEnd.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtResourceEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtResourceEnd.Location = new System.Drawing.Point(15, 460);
            this.dtResourceEnd.Name = "dtResourceEnd";
            this.dtResourceEnd.Size = new System.Drawing.Size(245, 22);
            this.dtResourceEnd.TabIndex = 15;
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(15, 510);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(245, 30);
            this.btnBook.TabIndex = 16;
            this.btnBook.Text = "Забронировать";
            this.btnBook.Click += new System.EventHandler(this.BookRoomAndResource);
            // 
            // btnRefreshBooking
            // 
            this.btnRefreshBooking.Location = new System.Drawing.Point(15, 550);
            this.btnRefreshBooking.Name = "btnRefreshBooking";
            this.btnRefreshBooking.Size = new System.Drawing.Size(245, 30);
            this.btnRefreshBooking.TabIndex = 17;
            this.btnRefreshBooking.Text = "Обновить";
            this.btnRefreshBooking.Click += new System.EventHandler(this.RefreshAll);
            // 
            // gridBooking
            // 
            this.gridBooking.AllowUserToAddRows = false;
            this.gridBooking.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridBooking.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBooking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBooking.Location = new System.Drawing.Point(335, 10);
            this.gridBooking.Name = "gridBooking";
            this.gridBooking.ReadOnly = true;
            this.gridBooking.RowHeadersWidth = 51;
            this.gridBooking.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridBooking.Size = new System.Drawing.Size(825, 640);
            this.gridBooking.TabIndex = 1;
            // 
            // tabResources
            // 
            this.tabResources.Controls.Add(this.panelResources);
            this.tabResources.Controls.Add(this.gridResources);
            this.tabResources.Location = new System.Drawing.Point(4, 25);
            this.tabResources.Name = "tabResources";
            this.tabResources.Padding = new System.Windows.Forms.Padding(3);
            this.tabResources.Size = new System.Drawing.Size(1192, 691);
            this.tabResources.TabIndex = 2;
            this.tabResources.Text = "Ресурсы";
            this.tabResources.UseVisualStyleBackColor = true;
            // 
            // panelResources
            // 
            this.panelResources.Controls.Add(this.btnFreeResource);
            this.panelResources.Controls.Add(this.btnRefreshResources);
            this.panelResources.Location = new System.Drawing.Point(0, 0);
            this.panelResources.Name = "panelResources";
            this.panelResources.Size = new System.Drawing.Size(280, 680);
            this.panelResources.TabIndex = 0;
            // 
            // btnFreeResource
            // 
            this.btnFreeResource.Location = new System.Drawing.Point(15, 20);
            this.btnFreeResource.Name = "btnFreeResource";
            this.btnFreeResource.Size = new System.Drawing.Size(245, 30);
            this.btnFreeResource.TabIndex = 0;
            this.btnFreeResource.Text = "Освободить выбранный";
            this.btnFreeResource.Click += new System.EventHandler(this.FreeSelectedResource);
            // 
            // btnRefreshResources
            // 
            this.btnRefreshResources.Location = new System.Drawing.Point(15, 60);
            this.btnRefreshResources.Name = "btnRefreshResources";
            this.btnRefreshResources.Size = new System.Drawing.Size(245, 30);
            this.btnRefreshResources.TabIndex = 1;
            this.btnRefreshResources.Text = "Обновить";
            this.btnRefreshResources.Click += new System.EventHandler(this.RefreshAll);
            // 
            // gridResources
            // 
            this.gridResources.AllowUserToAddRows = false;
            this.gridResources.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridResources.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResources.Location = new System.Drawing.Point(290, 10);
            this.gridResources.Name = "gridResources";
            this.gridResources.ReadOnly = true;
            this.gridResources.RowHeadersWidth = 51;
            this.gridResources.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResources.Size = new System.Drawing.Size(870, 640);
            this.gridResources.TabIndex = 1;
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabRooms);
            this.tabs.Controls.Add(this.tabBooking);
            this.tabs.Controls.Add(this.tabResources);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1200, 720);
            this.tabs.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.tabs);
            this.Name = "Form1";
            this.Text = "ИС Гостиница";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabRooms.ResumeLayout(false);
            this.panelRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.tabBooking.ResumeLayout(false);
            this.panelBooking.ResumeLayout(false);
            this.panelBooking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBooking)).EndInit();
            this.tabResources.ResumeLayout(false);
            this.panelResources.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResources)).EndInit();
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.DataGridView gridBooking;
        private System.Windows.Forms.DataGridView gridResources;
        private System.Windows.Forms.Label lblOccupancy;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.TextBox txtClientPhone;
        private System.Windows.Forms.TextBox txtBookingRoomNumber;
        private System.Windows.Forms.DateTimePicker dtRoomStart;
        private System.Windows.Forms.DateTimePicker dtRoomEnd;
        private System.Windows.Forms.ComboBox cmbResource;
        private System.Windows.Forms.DateTimePicker dtResourceStart;
        private System.Windows.Forms.DateTimePicker dtResourceEnd;
        private System.Windows.Forms.TabPage tabRooms;
        private System.Windows.Forms.Panel panelRooms;
        private System.Windows.Forms.Button btnFreeRoom;
        private System.Windows.Forms.Button btnRefreshRooms;
        private System.Windows.Forms.TabPage tabBooking;
        private System.Windows.Forms.Panel panelBooking;
        private System.Windows.Forms.Label lblClientName;
        private System.Windows.Forms.Label lblClientPhone;
        private System.Windows.Forms.Label lblBookingRoomNumber;
        private System.Windows.Forms.Label lblRoomStart;
        private System.Windows.Forms.Label lblRoomEnd;
        private System.Windows.Forms.Label lblResource;
        private System.Windows.Forms.Label lblResourceStart;
        private System.Windows.Forms.Label lblResourceEnd;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnRefreshBooking;
        private System.Windows.Forms.TabPage tabResources;
        private System.Windows.Forms.Panel panelResources;
        private System.Windows.Forms.Button btnFreeResource;
        private System.Windows.Forms.Button btnRefreshResources;
    }
}
