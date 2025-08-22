namespace Csharp_hotel_manager
{
    partial class FrmReserva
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
            cmbCliente = new ComboBox();
            cmbSuite = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtQuantidadeDias = new TextBox();
            label3 = new Label();
            label4 = new Label();
            lblValorTotal = new Label();
            lblMoeda = new Label();
            label5 = new Label();
            btnConfirma = new Button();
            btnCancela = new Button();
            label6 = new Label();
            lblValorDiaria = new Label();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(21, 98);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(287, 23);
            cmbCliente.TabIndex = 0;
            // 
            // cmbSuite
            // 
            cmbSuite.FormattingEnabled = true;
            cmbSuite.Location = new Point(326, 98);
            cmbSuite.Name = "cmbSuite";
            cmbSuite.Size = new Size(107, 23);
            cmbSuite.TabIndex = 1;
            cmbSuite.SelectedIndexChanged += cmbSuite_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(326, 80);
            label1.Name = "label1";
            label1.Size = new Size(107, 15);
            label1.TabIndex = 2;
            label1.Text = "Selecione o Quarto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 80);
            label2.Name = "label2";
            label2.Size = new Size(107, 15);
            label2.TabIndex = 3;
            label2.Text = "Selecione o Cliente";
            // 
            // txtQuantidadeDias
            // 
            txtQuantidadeDias.Location = new Point(570, 98);
            txtQuantidadeDias.Name = "txtQuantidadeDias";
            txtQuantidadeDias.Size = new Size(109, 23);
            txtQuantidadeDias.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(570, 80);
            label3.Name = "label3";
            label3.Size = new Size(109, 15);
            label3.TabIndex = 5;
            label3.Text = "Quantidade de dias";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(700, 80);
            label4.Name = "label4";
            label4.Size = new Size(109, 15);
            label4.TabIndex = 6;
            label4.Text = "Quantidade de dias";
            // 
            // lblValorTotal
            // 
            lblValorTotal.AutoSize = true;
            lblValorTotal.Location = new Point(726, 101);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(28, 15);
            lblValorTotal.TabIndex = 7;
            lblValorTotal.Text = "0,00";
            // 
            // lblMoeda
            // 
            lblMoeda.AutoSize = true;
            lblMoeda.Location = new Point(700, 101);
            lblMoeda.Name = "lblMoeda";
            lblMoeda.Size = new Size(20, 15);
            lblMoeda.TabIndex = 8;
            lblMoeda.Text = "R$";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20F);
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(286, 37);
            label5.TabIndex = 9;
            label5.Text = "ENTRADA DE RESERVA";
            // 
            // btnConfirma
            // 
            btnConfirma.Location = new Point(700, 152);
            btnConfirma.Name = "btnConfirma";
            btnConfirma.Size = new Size(109, 31);
            btnConfirma.TabIndex = 10;
            btnConfirma.Text = "Confirma Reserva";
            btnConfirma.UseVisualStyleBackColor = true;
            // 
            // btnCancela
            // 
            btnCancela.Location = new Point(570, 152);
            btnCancela.Name = "btnCancela";
            btnCancela.Size = new Size(109, 31);
            btnCancela.TabIndex = 11;
            btnCancela.Text = "Cancela Reserva";
            btnCancela.UseVisualStyleBackColor = true;
            btnCancela.Click += btnCancela_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(455, 80);
            label6.Name = "label6";
            label6.Size = new Size(65, 15);
            label6.TabIndex = 12;
            label6.Text = "Valor diária";
            // 
            // lblValorDiaria
            // 
            lblValorDiaria.AutoSize = true;
            lblValorDiaria.Location = new Point(455, 101);
            lblValorDiaria.Name = "lblValorDiaria";
            lblValorDiaria.Size = new Size(44, 15);
            lblValorDiaria.TabIndex = 13;
            lblValorDiaria.Text = "R$ 0,00";
            // 
            // FrmReserva
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(828, 202);
            Controls.Add(lblValorDiaria);
            Controls.Add(label6);
            Controls.Add(btnCancela);
            Controls.Add(btnConfirma);
            Controls.Add(label5);
            Controls.Add(lblMoeda);
            Controls.Add(lblValorTotal);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtQuantidadeDias);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbSuite);
            Controls.Add(cmbCliente);
            Name = "FrmReserva";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmReserva";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private ComboBox cmbSuite;
        private Label label1;
        private Label label2;
        private TextBox txtQuantidadeDias;
        private Label label3;
        private Label label4;
        private Label lblValorTotal;
        private Label lblMoeda;
        private Label label5;
        private Button btnConfirma;
        private Button btnCancela;
        private Label label6;
        private Label lblValorDiaria;
    }
}