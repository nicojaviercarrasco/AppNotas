namespace AppNotas
{
    partial class frmNotas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpRegistro = new System.Windows.Forms.GroupBox();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNota1 = new System.Windows.Forms.Label();
            this.txtNota1 = new System.Windows.Forms.TextBox();
            this.lblNota2 = new System.Windows.Forms.Label();
            this.txtNota2 = new System.Windows.Forms.TextBox();
            this.lblNota3 = new System.Windows.Forms.Label();
            this.txtNota3 = new System.Windows.Forms.TextBox();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // grpRegistro
            this.grpRegistro.Controls.Add(this.lblMatricula);
            this.grpRegistro.Controls.Add(this.txtMatricula);
            this.grpRegistro.Controls.Add(this.lblNombre);
            this.grpRegistro.Controls.Add(this.txtNombre);
            this.grpRegistro.Controls.Add(this.lblNota1);
            this.grpRegistro.Controls.Add(this.txtNota1);
            this.grpRegistro.Controls.Add(this.lblNota2);
            this.grpRegistro.Controls.Add(this.txtNota2);
            this.grpRegistro.Controls.Add(this.lblNota3);
            this.grpRegistro.Controls.Add(this.txtNota3);
            this.grpRegistro.Controls.Add(this.lblPromedio);
            this.grpRegistro.Controls.Add(this.lblResumen);
            this.grpRegistro.Controls.Add(this.btnRegistrar);
            this.grpRegistro.Controls.Add(this.btnNuevo);
            this.grpRegistro.Controls.Add(this.btnResumen);
            this.grpRegistro.Controls.Add(this.btnSalir);
            this.grpRegistro.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpRegistro.Location = new System.Drawing.Point(15, 10);
            this.grpRegistro.Name = "grpRegistro";
            this.grpRegistro.Size = new System.Drawing.Size(760, 290);
            this.grpRegistro.Text = "Registro de calificaciones (frmNotas)";

            
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblMatricula.Location = new System.Drawing.Point(20, 43);
            this.lblMatricula.Text = "Matrícula:";

            this.txtMatricula.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatricula.Location = new System.Drawing.Point(110, 40);
            this.txtMatricula.Size = new System.Drawing.Size(150, 27);
            this.txtMatricula.TabIndex = 0;

            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNombre.Location = new System.Drawing.Point(300, 43);
            this.lblNombre.Text = "Nombre:";

            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNombre.Location = new System.Drawing.Point(375, 40);
            this.txtNombre.Size = new System.Drawing.Size(340, 27);
            this.txtNombre.TabIndex = 1;

            
            this.lblNota1.AutoSize = true;
            this.lblNota1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNota1.Location = new System.Drawing.Point(20, 88);
            this.lblNota1.Text = "Nota 1:";

            this.txtNota1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNota1.Location = new System.Drawing.Point(110, 85);
            this.txtNota1.Size = new System.Drawing.Size(90, 27);
            this.txtNota1.TabIndex = 2;

            this.lblNota2.AutoSize = true;
            this.lblNota2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNota2.Location = new System.Drawing.Point(250, 88);
            this.lblNota2.Text = "Nota 2:";

            this.txtNota2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNota2.Location = new System.Drawing.Point(320, 85);
            this.txtNota2.Size = new System.Drawing.Size(90, 27);
            this.txtNota2.TabIndex = 3;

            this.lblNota3.AutoSize = true;
            this.lblNota3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNota3.Location = new System.Drawing.Point(460, 88);
            this.lblNota3.Text = "Nota 3:";

            this.txtNota3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNota3.Location = new System.Drawing.Point(530, 85);
            this.txtNota3.Size = new System.Drawing.Size(90, 27);
            this.txtNota3.TabIndex = 4;

            
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPromedio.Location = new System.Drawing.Point(20, 135);
            this.lblPromedio.Text = "Promedio:    Estado:";

            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblResumen.Location = new System.Drawing.Point(20, 175);
            this.lblResumen.Text = "Aprobados: 0   Reprobados: 0   Promedio del curso: 0.00   Mayor: 0.00";

            
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRegistrar.Location = new System.Drawing.Point(20, 225);
            this.btnRegistrar.Size = new System.Drawing.Size(130, 40);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnNuevo.Location = new System.Drawing.Point(165, 225);
            this.btnNuevo.Size = new System.Drawing.Size(130, 40);
            this.btnNuevo.TabIndex = 6;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            this.btnResumen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnResumen.Location = new System.Drawing.Point(310, 225);
            this.btnResumen.Size = new System.Drawing.Size(130, 40);
            this.btnResumen.TabIndex = 7;
            this.btnResumen.Text = "Resumen";
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);

            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSalir.Location = new System.Drawing.Point(605, 225);
            this.btnSalir.Size = new System.Drawing.Size(130, 40);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

           
            this.errorProvider1.ContainerControl = this;

            
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 315);
            this.Controls.Add(this.grpRegistro);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmNotas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de calificaciones";

            this.grpRegistro.ResumeLayout(false);
            this.grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNota1;
        private System.Windows.Forms.TextBox txtNota1;
        private System.Windows.Forms.Label lblNota2;
        private System.Windows.Forms.TextBox txtNota2;
        private System.Windows.Forms.Label lblNota3;
        private System.Windows.Forms.TextBox txtNota3;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
