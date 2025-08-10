namespace SistemaExpertoSIEM
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtObjetivo;
        private System.Windows.Forms.Button btnInferir;
        private System.Windows.Forms.TextBox txtRazonamiento;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtObjetivo = new System.Windows.Forms.TextBox();
            this.btnInferir = new System.Windows.Forms.Button();
            this.txtRazonamiento = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout()
            // Titulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Size = new System.Drawing.Size(460, 30);
            this.lblTitulo.Text = "🔍 Sistema Experto SIEM - Encadenamiento hacia atrás";
            // Objetivo
            this.txtObjetivo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtObjetivo.Location = new System.Drawing.Point(16, 50);
            this.txtObjetivo.Size = new System.Drawing.Size(350, 29);
            // Inferir
            this.btnInferir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnInferir.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnInferir.ForeColor = System.Drawing.Color.White;
            this.btnInferir.Location = new System.Drawing.Point(380, 48);
            this.btnInferir.Size = new System.Drawing.Size(92, 32);
            this.btnInferir.Text = "Inferir";
            this.btnInferir.UseVisualStyleBackColor = false;
            this.btnInferir.Click += new System.EventHandler(this.btnInferir_Click);
            // Razonamiento
            this.txtRazonamiento.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtRazonamiento.Location = new System.Drawing.Point(16, 90);
            this.txtRazonamiento.Multiline = true;
            this.txtRazonamiento.ReadOnly = true;
            this.txtRazonamiento.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRazonamiento.Size = new System.Drawing.Size(456, 250)
            // Form1
            this.ClientSize = new System.Drawing.Size(494, 360);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtObjetivo);
            this.Controls.Add(this.btnInferir);
            this.Controls.Add(this.txtRazonamiento);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Text = "Sistema Experto SIEM";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
