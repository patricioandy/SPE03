namespace SPE03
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
            tvAsignaturas = new TreeView();
            txtAsignatura = new TextBox();
            btnAgregar = new Button();
            btnExpandir = new Button();
            lblSeleccion = new Label();
            lblNombre = new Label();
            btnContraer = new Button();
            btnAgregarRaiz = new Button();
            SuspendLayout();
            // 
            // tvAsignaturas
            // 
            tvAsignaturas.Location = new Point(12, 12);
            tvAsignaturas.Name = "tvAsignaturas";
            tvAsignaturas.Size = new Size(293, 244);
            tvAsignaturas.TabIndex = 0;
            tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
            // 
            // txtAsignatura
            // 
            txtAsignatura.Location = new Point(320, 12);
            txtAsignatura.Name = "txtAsignatura";
            txtAsignatura.Size = new Size(331, 23);
            txtAsignatura.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(320, 142);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(331, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnExpandir
            // 
            btnExpandir.Location = new Point(320, 98);
            btnExpandir.Name = "btnExpandir";
            btnExpandir.Size = new Size(331, 23);
            btnExpandir.TabIndex = 3;
            btnExpandir.Text = "Expandir";
            btnExpandir.UseVisualStyleBackColor = true;
            btnExpandir.Click += btnExpandir_Click;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(12, 290);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(123, 15);
            lblSeleccion.TabIndex = 4;
            lblSeleccion.Text = "Elemento selccionado";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 333);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(123, 15);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre del elemento";
            lblNombre.Click += lblNombre_Click;
            // 
            // btnContraer
            // 
            btnContraer.Location = new Point(320, 181);
            btnContraer.Name = "btnContraer";
            btnContraer.Size = new Size(331, 23);
            btnContraer.TabIndex = 6;
            btnContraer.Text = "Contraer";
            btnContraer.UseVisualStyleBackColor = true;
            btnContraer.Click += btnContraer_Click;
            // 
            // btnAgregarRaiz
            // 
            btnAgregarRaiz.Location = new Point(320, 51);
            btnAgregarRaiz.Name = "btnAgregarRaiz";
            btnAgregarRaiz.Size = new Size(331, 23);
            btnAgregarRaiz.TabIndex = 7;
            btnAgregarRaiz.Text = "Agregar raíz";
            btnAgregarRaiz.UseVisualStyleBackColor = true;
            btnAgregarRaiz.Click += btnAgregarRaiz_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 355);
            Controls.Add(btnAgregarRaiz);
            Controls.Add(btnContraer);
            Controls.Add(lblNombre);
            Controls.Add(lblSeleccion);
            Controls.Add(btnExpandir);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsignatura);
            Controls.Add(tvAsignaturas);
            Name = "Form1";
            Text = ".0";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tvAsignaturas;
        private TextBox txtAsignatura;
        private Button btnAgregar;
        private Button btnExpandir;
        private Label lblSeleccion;
        private Label lblNombre;
        private Button btnContraer;
        private Button btnAgregarRaiz;
    }
}
