using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace FileHelperGUI
{
    public partial class Form1 : Form
    {
        private FileManager fm = new FileManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Папка не найдена");
                return;
            }
            treeDir.Nodes.Clear();
            TreeNode root = new TreeNode(path);
            treeDir.Nodes.Add(root);
            LoadTree(path, root);
            root.Expand();
        }

        private void LoadTree(string path, TreeNode parent)
        {
            try
            {
                foreach (string dir in Directory.GetDirectories(path))
                {
                    var node = new TreeNode(Path.GetFileName(dir));
                    parent.Nodes.Add(node);
                    LoadTree(dir, node);
                }

                foreach (string file in Directory.GetFiles(path))
                {
                    parent.Nodes.Add(new TreeNode(Path.GetFileName(file)));
                }
            }
            catch { }
        }

        private async void btnSearchName_Click(object sender, EventArgs e)
        {
            listResults.Items.Clear();
            var res = await fm.SearchByNameAsync(txtPath.Text, txtSearch.Text, true);
            foreach (var x in res) listResults.Items.Add(x);
        }

        private async void btnSearchText_Click(object sender, EventArgs e)
        {
            listResults.Items.Clear();
            var res = await fm.SearchByContentAsync(txtPath.Text, txtSearch.Text, true);
            foreach (var x in res) listResults.Items.Add(x);
        }

        private string SelectFolder()
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
                return dlg.SelectedPath;
            return "";
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            if (listResults.SelectedItem == null) return;
            string src = listResults.SelectedItem.ToString();
            string dst = SelectFolder();
            if (dst == "") return;
            await fm.CopyAsync(src, dst);
        }

        private async void btnMove_Click(object sender, EventArgs e)
        {
            if (listResults.SelectedItem == null) return;
            string src = listResults.SelectedItem.ToString();
            string dst = SelectFolder();
            if (dst == "") return;
            await fm.MoveAsync(src, dst);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (listResults.SelectedItem == null) return;
            await fm.DeleteAsync(listResults.SelectedItem.ToString(), false);
        }

        private async void btnZip_Click(object sender, EventArgs e)
        {
            if (listResults.SelectedItem == null) return;
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "ZIP|*.zip";
            if (dlg.ShowDialog() == DialogResult.OK)
                await fm.CompressAsync(listResults.SelectedItem.ToString(), dlg.FileName);
        }

        private async void btnUnzip_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "ZIP|*.zip";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string dst = SelectFolder();
                if (dst != "")
                    await fm.DecompressAsync(dlg.FileName, dst);
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "JSON|*.json";
            if (dlg.ShowDialog() == DialogResult.OK)
                await fm.ExportMetadataAsync(txtPath.Text, dlg.FileName);
        }
    }
}
