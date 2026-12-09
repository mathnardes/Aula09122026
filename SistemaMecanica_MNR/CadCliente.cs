using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_MNR
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Validação do campo Nome
            if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCliente.Focus();
                return;
            }

            //Validação da seleção de gênero (ao menos uma opção selecionada)
            if (!rbMasculino.Checked && !rbFeminino.Checked && !rboutros.Checked)
            {
                MessageBox.Show("Selecione uma opção de gênero", "Validação", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //Validação de seleção de Estado
            if (cbEstadoCliente.SelectedIndex == -1 || 
                string.IsNullOrWhiteSpace(cbEstadoCliente.Text))
            {
                MessageBox.Show("Selecione um Estado","Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
