namespace Csharp_hotel_manager
{
    partial class FrmMain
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
            btnReserva = new Button();
            dgvReservas = new DataGridView();
            btnFechar = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // btnReserva
            // 
            btnReserva.Location = new Point(12, 12);
            btnReserva.Name = "btnReserva";
            btnReserva.Size = new Size(137, 42);
            btnReserva.TabIndex = 1;
            btnReserva.Text = "Nova Reserva";
            btnReserva.UseVisualStyleBackColor = true;
            btnReserva.Click += btnReserva_Click;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(12, 75);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.Size = new Size(733, 447);
            dgvReservas.TabIndex = 2;
            // 
            // btnFechar
            // 
            btnFechar.Location = new Point(608, 528);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(137, 42);
            btnFechar.TabIndex = 3;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // button2
            // 
            button2.Location = new Point(155, 12);
            button2.Name = "button2";
            button2.Size = new Size(137, 42);
            button2.TabIndex = 4;
            button2.Text = "Finalizar Reserva";
            button2.UseVisualStyleBackColor = true;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 577);
            Controls.Add(button2);
            Controls.Add(btnFechar);
            Controls.Add(dgvReservas);
            Controls.Add(btnReserva);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMain";
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReserva;
        private DataGridView dgvReservas;
        private Button btnFechar;
        private Button button2;
    }
}