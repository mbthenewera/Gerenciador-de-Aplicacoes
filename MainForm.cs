using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ApplicationManager
{
    public class MainForm : Form
    {
        private readonly ListView processList = new ListView();
        private readonly Button refreshButton = new Button();
        private readonly Button openNotepadButton = new Button();
        private readonly Button closeSelectedButton = new Button();
        private readonly Label headerLabel = new Label();

        public MainForm()
        {
            Text = "Gerenciador de Aplicações";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            headerLabel.Text = "Visão simples e humana dos processos em execução";
            headerLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            headerLabel.AutoSize = true;
            headerLabel.Location = new Point(20, 20);

            refreshButton.Text = "Atualizar";
            refreshButton.Location = new Point(20, 60);
            refreshButton.Size = new Size(110, 35);
            refreshButton.Click += (_, __) => LoadProcesses();

            openNotepadButton.Text = "Abrir Bloco de Notas";
            openNotepadButton.Location = new Point(140, 60);
            openNotepadButton.Size = new Size(170, 35);
            openNotepadButton.Click += (_, __) =>
            {
                Process.Start("notepad.exe");
                LoadProcesses();
            };

            closeSelectedButton.Text = "Encerrar Selecionado";
            closeSelectedButton.Location = new Point(320, 60);
            closeSelectedButton.Size = new Size(170, 35);
            closeSelectedButton.Click += (_, __) => CloseSelectedProcess();

            processList.Location = new Point(20, 110);
            processList.Size = new Size(840, 420);
            processList.View = View.Details;
            processList.FullRowSelect = true;
            processList.GridLines = true;
            processList.Columns.Add("Nome", 280);
            processList.Columns.Add("PID", 100);
            processList.Columns.Add("Memória (MB)", 140);
            processList.Columns.Add("Título da Janela", 300);

            Controls.Add(headerLabel);
            Controls.Add(refreshButton);
            Controls.Add(openNotepadButton);
            Controls.Add(closeSelectedButton);
            Controls.Add(processList);

            Load += (_, __) => LoadProcesses();
        }

        private void LoadProcesses()
        {
            processList.Items.Clear();
            var processes = Process.GetProcesses().OrderBy(p => p.ProcessName);

            foreach (var process in processes)
            {
                string memory = "0";
                string title = string.IsNullOrWhiteSpace(process.MainWindowTitle) ? "Sem janela principal" : process.MainWindowTitle;

                try
                {
                    memory = (process.WorkingSet64 / 1024d / 1024d).ToString("F1");
                }
                catch
                {
                    memory = "Indisponível";
                }

                var item = new ListViewItem(process.ProcessName);
                item.SubItems.Add(process.Id.ToString());
                item.SubItems.Add(memory);
                item.SubItems.Add(title);
                processList.Items.Add(item);
            }
        }

        private void CloseSelectedProcess()
        {
            if (processList.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um processo primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int pid = int.Parse(processList.SelectedItems[0].SubItems[1].Text);
            string name = processList.SelectedItems[0].Text;

            var confirm = MessageBox.Show($"Deseja encerrar {name} (PID {pid})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var process = Process.GetProcessById(pid);
                process.Kill();
                process.WaitForExit(3000);
                MessageBox.Show("Processo encerrado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível encerrar o processo.\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
