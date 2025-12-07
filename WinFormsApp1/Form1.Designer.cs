namespace FileHelperGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.TreeView treeDir;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearchName;
        private System.Windows.Forms.Button btnSearchText;
        private System.Windows.Forms.ListBox listResults;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnZip;
        private System.Windows.Forms.Button btnUnzip;
        private System.Windows.Forms.Button btnExport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.treeDir = new System.Windows.Forms.TreeView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearchName = new System.Windows.Forms.Button();
            this.btnSearchText = new System.Windows.Forms.Button();
            this.listResults = new System.Windows.Forms.ListBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnZip = new System.Windows.Forms.Button();
            this.btnUnzip = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.txtPath.Location = new System.Drawing.Point(12, 12);
            this.txtPath.Size = new System.Drawing.Size(450, 23);
            this.btnLoad.Location = new System.Drawing.Point(470, 12);
            this.btnLoad.Size = new System.Drawing.Size(120, 23);
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            this.treeDir.Location = new System.Drawing.Point(12, 50);
            this.treeDir.Size = new System.Drawing.Size(300, 400);
            this.txtSearch.Location = new System.Drawing.Point(330, 50);
            this.txtSearch.Size = new System.Drawing.Size(260, 23);
            this.btnSearchName.Location = new System.Drawing.Point(600, 50);
            this.btnSearchName.Size = new System.Drawing.Size(120, 23);
            this.btnSearchName.Text = "Найти по имени";
            this.btnSearchName.Click += new System.EventHandler(this.btnSearchName_Click);
            this.btnSearchText.Location = new System.Drawing.Point(600, 80);
            this.btnSearchText.Size = new System.Drawing.Size(120, 23);
            this.btnSearchText.Text = "Поиск текста";
            this.btnSearchText.Click += new System.EventHandler(this.btnSearchText_Click);
            this.listResults.Location = new System.Drawing.Point(330, 110);
            this.listResults.Size = new System.Drawing.Size(390, 250);
            this.btnCopy.Location = new System.Drawing.Point(330, 370);
            this.btnCopy.Size = new System.Drawing.Size(100, 30);
            this.btnCopy.Text = "Копировать";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            this.btnMove.Location = new System.Drawing.Point(436, 370);
            this.btnMove.Size = new System.Drawing.Size(100, 30);
            this.btnMove.Text = "Переместить";
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            this.btnDelete.Location = new System.Drawing.Point(542, 370);
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnZip.Location = new System.Drawing.Point(330, 410);
            this.btnZip.Size = new System.Drawing.Size(100, 30);
            this.btnZip.Text = "ZIP";
            this.btnZip.Click += new System.EventHandler(this.btnZip_Click);
            this.btnUnzip.Location = new System.Drawing.Point(436, 410);
            this.btnUnzip.Size = new System.Drawing.Size(100, 30);
            this.btnUnzip.Text = "UnZIP";
            this.btnUnzip.Click += new System.EventHandler(this.btnUnzip_Click);
            this.btnExport.Location = new System.Drawing.Point(542, 410);
            this.btnExport.Size = new System.Drawing.Size(100, 30);
            this.btnExport.Text = "Экспорт JSON";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.Text = "FileManager";
            this.ClientSize = new System.Drawing.Size(740, 470);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.treeDir);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.btnSearchText);
            this.Controls.Add(this.listResults);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnMove);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnZip);
            this.Controls.Add(this.btnUnzip);
            this.Controls.Add(this.btnExport);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
