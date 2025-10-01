namespace Tienda_en_linea
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblPrecio = new Label();
            lblCantidad = new Label();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            txtcantidadDisponible = new TextBox();
            btnGuardar = new Button();
            btnMostrar = new Button();
            label = new Label();
            btnModificar = new Button();
            btnVender = new Button();
            label1 = new Label();
            txtVender = new TextBox();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(43, 50);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(43, 104);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(50, 20);
            lblPrecio.TabIndex = 1;
            lblPrecio.Text = "Precio";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(43, 161);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(75, 20);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Inventario";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(43, 73);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 3;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(43, 131);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 4;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            // 
            // txtcantidadDisponible
            // 
            txtcantidadDisponible.Location = new Point(43, 184);
            txtcantidadDisponible.Name = "txtcantidadDisponible";
            txtcantidadDisponible.Size = new Size(125, 27);
            txtcantidadDisponible.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(43, 359);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(270, 359);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(94, 29);
            btnMostrar.TabIndex = 7;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(476, 50);
            label.Name = "label";
            label.Size = new Size(0, 20);
            label.TabIndex = 8;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(156, 359);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 9;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnVender
            // 
            btnVender.Location = new Point(382, 359);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(94, 29);
            btnVender.TabIndex = 10;
            btnVender.Text = "Vender";
            btnVender.UseVisualStyleBackColor = true;
            btnVender.Click += btnVender_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 239);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 11;
            // 
            // txtVender
            // 
            txtVender.Location = new Point(43, 242);
            txtVender.Name = "txtVender";
            txtVender.Size = new Size(125, 27);
            txtVender.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 219);
            label2.Name = "label2";
            label2.Size = new Size(131, 20);
            label2.TabIndex = 13;
            label2.Text = "Cantidad a Vender";
            // 
            // button1
            // 
            button1.Location = new Point(673, 359);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 14;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtVender);
            Controls.Add(label1);
            Controls.Add(btnVender);
            Controls.Add(btnModificar);
            Controls.Add(label);
            Controls.Add(btnMostrar);
            Controls.Add(btnGuardar);
            Controls.Add(txtcantidadDisponible);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(lblCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblPrecio;
        private Label lblCantidad;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtcantidadDisponible;
        private Button btnGuardar;
        private Button btnMostrar;
        private Label label;
        private Button btnModificar;
        private Button btnVender;
        private Label label1;
        private TextBox txtVender;
        private Label label2;
        private Button button1;
    }
}
