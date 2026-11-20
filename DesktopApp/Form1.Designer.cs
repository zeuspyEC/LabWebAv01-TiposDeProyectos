namespace DesktopApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        btnCargar = new Button();
        dgvCanciones = new DataGridView();
        lblEstado = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvCanciones).BeginInit();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitulo.Location = new Point(12, 12);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Text = "PoliMusic · Canciones (TBL_SONG)";
        //
        // btnCargar
        //
        btnCargar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCargar.Location = new Point(652, 12);
        btnCargar.Name = "btnCargar";
        btnCargar.Size = new Size(120, 32);
        btnCargar.Text = "Recargar";
        btnCargar.Click += btnCargar_Click;
        //
        // dgvCanciones
        //
        dgvCanciones.AllowUserToAddRows = false;
        dgvCanciones.AllowUserToDeleteRows = false;
        dgvCanciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCanciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCanciones.BackgroundColor = SystemColors.Window;
        dgvCanciones.Location = new Point(12, 56);
        dgvCanciones.Name = "dgvCanciones";
        dgvCanciones.ReadOnly = true;
        dgvCanciones.RowHeadersVisible = false;
        dgvCanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCanciones.Size = new Size(760, 300);
        //
        // lblEstado
        //
        lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblEstado.AutoSize = true;
        lblEstado.Location = new Point(12, 366);
        lblEstado.Name = "lblEstado";
        lblEstado.Text = "Sin conectar";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 391);
        Controls.Add(lblTitulo);
        Controls.Add(btnCargar);
        Controls.Add(dgvCanciones);
        Controls.Add(lblEstado);
        MinimumSize = new Size(500, 300);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DesktopApp - Listado de canciones";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCanciones).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitulo;
    private Button btnCargar;
    private DataGridView dgvCanciones;
    private Label lblEstado;
}
