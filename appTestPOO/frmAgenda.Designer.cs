namespace appTestPOO
{
  partial class frmAgenda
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
            groupBoxDatos = new GroupBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtEmail = new TextBox();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            lblFechaNacimiento = new Label();
            lblEmail = new Label();
            lblTelefono = new Label();
            lblNombre = new Label();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnMostrarTodos = new Button();
            btnLimpiar = new Button();
            lstContactos = new ListBox();
            lblContactos = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            btnFavorito = new Button();
            groupBoxDatos.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxDatos
            // 
            groupBoxDatos.Controls.Add(dtpFechaNacimiento);
            groupBoxDatos.Controls.Add(txtEmail);
            groupBoxDatos.Controls.Add(txtTelefono);
            groupBoxDatos.Controls.Add(txtNombre);
            groupBoxDatos.Controls.Add(lblFechaNacimiento);
            groupBoxDatos.Controls.Add(lblEmail);
            groupBoxDatos.Controls.Add(lblTelefono);
            groupBoxDatos.Controls.Add(lblNombre);
            groupBoxDatos.Location = new Point(15, 15);
            groupBoxDatos.Margin = new Padding(4, 4, 4, 4);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Padding = new Padding(4, 4, 4, 4);
            groupBoxDatos.Size = new Size(438, 225);
            groupBoxDatos.TabIndex = 0;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos del Contacto";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(175, 175);
            dtpFechaNacimiento.Margin = new Padding(4, 4, 4, 4);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(236, 31);
            dtpFechaNacimiento.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(175, 125);
            txtEmail.Margin = new Padding(4, 4, 4, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(236, 31);
            txtEmail.TabIndex = 6;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(175, 81);
            txtTelefono.Margin = new Padding(4, 4, 4, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(236, 31);
            txtTelefono.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(175, 38);
            txtNombre.Margin = new Padding(4, 4, 4, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(236, 31);
            txtNombre.TabIndex = 4;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(19, 181);
            lblFechaNacimiento.Margin = new Padding(4, 0, 4, 0);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(156, 25);
            lblFechaNacimiento.TabIndex = 3;
            lblFechaNacimiento.Text = "Fecha Nacimiento:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(19, 129);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 25);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(19, 85);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(83, 25);
            lblTelefono.TabIndex = 1;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(19, 41);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(82, 25);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(15, 262);
            btnAgregar.Margin = new Padding(4, 4, 4, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(138, 44);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(162, 262);
            btnEliminar.Margin = new Padding(4, 4, 4, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(138, 44);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(312, 344);
            btnBuscar.Margin = new Padding(4, 4, 4, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(138, 44);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnMostrarTodos
            // 
            btnMostrarTodos.Location = new Point(15, 400);
            btnMostrarTodos.Margin = new Padding(4, 4, 4, 4);
            btnMostrarTodos.Name = "btnMostrarTodos";
            btnMostrarTodos.Size = new Size(188, 44);
            btnMostrarTodos.TabIndex = 4;
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.UseVisualStyleBackColor = true;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(312, 262);
            btnLimpiar.Margin = new Padding(4, 4, 4, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(138, 44);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lstContactos
            // 
            lstContactos.FormattingEnabled = true;
            lstContactos.HorizontalScrollbar = true;
            lstContactos.ItemHeight = 25;
            lstContactos.Location = new Point(475, 50);
            lstContactos.Margin = new Padding(4, 4, 4, 4);
            lstContactos.Name = "lstContactos";
            lstContactos.Size = new Size(686, 504);
            lstContactos.TabIndex = 6;
            // 
            // lblContactos
            // 
            lblContactos.AutoSize = true;
            lblContactos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblContactos.Location = new Point(475, 15);
            lblContactos.Margin = new Padding(4, 0, 4, 0);
            lblContactos.Name = "lblContactos";
            lblContactos.Size = new Size(190, 28);
            lblContactos.TabIndex = 7;
            lblContactos.Text = "Lista de Contactos:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(100, 349);
            txtBuscar.Margin = new Padding(4, 4, 4, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(199, 31);
            txtBuscar.TabIndex = 8;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(15, 352);
            lblBuscar.Margin = new Padding(4, 0, 4, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(67, 25);
            lblBuscar.TabIndex = 9;
            lblBuscar.Text = "Buscar:";
            // 
            // btnFavorito
            // 
            btnFavorito.Location = new Point(12, 451);
            btnFavorito.Name = "btnFavorito";
            btnFavorito.Size = new Size(191, 40);
            btnFavorito.TabIndex = 10;
            btnFavorito.Text = "Contacto Favorito";
            btnFavorito.UseVisualStyleBackColor = true;
            btnFavorito.Click += btnFavorito_Click;
            // 
            // frmAgenda
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 588);
            Controls.Add(btnFavorito);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblContactos);
            Controls.Add(lstContactos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnMostrarTodos);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(groupBoxDatos);
            Margin = new Padding(4, 4, 4, 4);
            Name = "frmAgenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agenda de Contactos";
            Load += frmAgenda_Load;
            groupBoxDatos.ResumeLayout(false);
            groupBoxDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxDatos;
    private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.TextBox txtTelefono;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Label lblFechaNacimiento;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblTelefono;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.Button btnAgregar;
    private System.Windows.Forms.Button btnEliminar;
    private System.Windows.Forms.Button btnBuscar;
    private System.Windows.Forms.Button btnMostrarTodos;
    private System.Windows.Forms.Button btnLimpiar;
    private System.Windows.Forms.ListBox lstContactos;
    private System.Windows.Forms.Label lblContactos;
    private System.Windows.Forms.TextBox txtBuscar;
    private System.Windows.Forms.Label lblBuscar;
        private Button btnFavorito;
    }
}