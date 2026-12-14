namespace TIENDAC_MySQL.Formularios
{
    partial class FormVentas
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvclientes = new System.Windows.Forms.DataGridView();
            this.txtbuscarcliente = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvproductos = new System.Windows.Forms.DataGridView();
            this.txtbuscarproducto = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btnagregarproducto = new System.Windows.Forms.Button();
            this.txtcantidadventa = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btndeshabilitar = new System.Windows.Forms.Button();
            this.btnhabilitar = new System.Windows.Forms.Button();
            this.txtprecioventafinal = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtstockproducto = new System.Windows.Forms.TextBox();
            this.txtprecioproducto = new System.Windows.Forms.TextBox();
            this.txtnombreproducto = new System.Windows.Forms.TextBox();
            this.txtidproducto = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtapmaternocliente = new System.Windows.Forms.TextBox();
            this.txtappaternocliente = new System.Windows.Forms.TextBox();
            this.txtnombrescliente = new System.Windows.Forms.TextBox();
            this.txtidcliente = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.btnpagar = new System.Windows.Forms.Button();
            this.lbltotalpagar = new System.Windows.Forms.Label();
            this.lbliva = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.eliminarseleccionproducto = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.dgvresumenventa = new System.Windows.Forms.DataGridView();
            this.lblultimafactura = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvclientes)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproductos)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvresumenventa)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dgvclientes);
            this.groupBox1.Controls.Add(this.txtbuscarcliente);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(18, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(549, 226);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Clientes Disponibles:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(296, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Click para Seleccionar";
            // 
            // dgvclientes
            // 
            this.dgvclientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvclientes.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvclientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvclientes.Location = new System.Drawing.Point(23, 88);
            this.dgvclientes.Name = "dgvclientes";
            this.dgvclientes.ReadOnly = true;
            this.dgvclientes.RowHeadersWidth = 51;
            this.dgvclientes.RowTemplate.Height = 24;
            this.dgvclientes.Size = new System.Drawing.Size(505, 126);
            this.dgvclientes.TabIndex = 2;
            this.dgvclientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvclientes_CellContentClick);
            // 
            // txtbuscarcliente
            // 
            this.txtbuscarcliente.Location = new System.Drawing.Point(101, 31);
            this.txtbuscarcliente.Name = "txtbuscarcliente";
            this.txtbuscarcliente.Size = new System.Drawing.Size(249, 24);
            this.txtbuscarcliente.TabIndex = 1;
            this.txtbuscarcliente.TextChanged += new System.EventHandler(this.txtbuscarcliente_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Buscar:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Plum;
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dgvproductos);
            this.groupBox2.Controls.Add(this.txtbuscarproducto);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(577, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(633, 226);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Productos Disponibles:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(366, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Click para Seleccionar";
            // 
            // dgvproductos
            // 
            this.dgvproductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvproductos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvproductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproductos.Location = new System.Drawing.Point(39, 90);
            this.dgvproductos.Name = "dgvproductos";
            this.dgvproductos.RowHeadersWidth = 51;
            this.dgvproductos.RowTemplate.Height = 24;
            this.dgvproductos.Size = new System.Drawing.Size(547, 126);
            this.dgvproductos.TabIndex = 2;
            this.dgvproductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvproductos_CellClick);
            this.dgvproductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // txtbuscarproducto
            // 
            this.txtbuscarproducto.Location = new System.Drawing.Point(101, 31);
            this.txtbuscarproducto.Name = "txtbuscarproducto";
            this.txtbuscarproducto.Size = new System.Drawing.Size(293, 24);
            this.txtbuscarproducto.TabIndex = 1;
            this.txtbuscarproducto.TextChanged += new System.EventHandler(this.txtbuscarproducto_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Buscar:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.groupBox6);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Location = new System.Drawing.Point(12, 232);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1196, 182);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Resumen de Selección";
            // 
            // groupBox6
            // 
            this.groupBox6.BackColor = System.Drawing.Color.Plum;
            this.groupBox6.Controls.Add(this.btnagregarproducto);
            this.groupBox6.Controls.Add(this.txtcantidadventa);
            this.groupBox6.Controls.Add(this.label14);
            this.groupBox6.Controls.Add(this.btndeshabilitar);
            this.groupBox6.Controls.Add(this.btnhabilitar);
            this.groupBox6.Controls.Add(this.txtprecioventafinal);
            this.groupBox6.Controls.Add(this.label13);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(571, 12);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(641, 149);
            this.groupBox6.TabIndex = 2;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Precio y Cantidad";
            // 
            // btnagregarproducto
            // 
            this.btnagregarproducto.BackColor = System.Drawing.Color.MediumOrchid;
            this.btnagregarproducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnagregarproducto.Location = new System.Drawing.Point(19, 96);
            this.btnagregarproducto.Name = "btnagregarproducto";
            this.btnagregarproducto.Size = new System.Drawing.Size(561, 47);
            this.btnagregarproducto.TabIndex = 6;
            this.btnagregarproducto.Text = "Agregar Producto";
            this.btnagregarproducto.UseVisualStyleBackColor = false;
            this.btnagregarproducto.Click += new System.EventHandler(this.btnagregarproducto_Click);
            // 
            // txtcantidadventa
            // 
            this.txtcantidadventa.Location = new System.Drawing.Point(544, 50);
            this.txtcantidadventa.Name = "txtcantidadventa";
            this.txtcantidadventa.Size = new System.Drawing.Size(75, 24);
            this.txtcantidadventa.TabIndex = 5;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(362, 52);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(149, 18);
            this.label14.TabIndex = 4;
            this.label14.Text = "Cantidad de Venta:";
            // 
            // btndeshabilitar
            // 
            this.btndeshabilitar.BackColor = System.Drawing.Color.Violet;
            this.btndeshabilitar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndeshabilitar.Location = new System.Drawing.Point(239, 53);
            this.btndeshabilitar.Name = "btndeshabilitar";
            this.btndeshabilitar.Size = new System.Drawing.Size(122, 37);
            this.btndeshabilitar.TabIndex = 3;
            this.btndeshabilitar.Text = "Deshabilitar";
            this.btndeshabilitar.UseVisualStyleBackColor = false;
            this.btndeshabilitar.Click += new System.EventHandler(this.btndeshabilitar_Click);
            // 
            // btnhabilitar
            // 
            this.btnhabilitar.BackColor = System.Drawing.Color.Violet;
            this.btnhabilitar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhabilitar.Location = new System.Drawing.Point(238, 13);
            this.btnhabilitar.Name = "btnhabilitar";
            this.btnhabilitar.Size = new System.Drawing.Size(123, 37);
            this.btnhabilitar.TabIndex = 2;
            this.btnhabilitar.Text = "Habilitar";
            this.btnhabilitar.UseVisualStyleBackColor = false;
            this.btnhabilitar.Click += new System.EventHandler(this.btnhabilitar_Click);
            // 
            // txtprecioventafinal
            // 
            this.txtprecioventafinal.Location = new System.Drawing.Point(150, 45);
            this.txtprecioventafinal.Name = "txtprecioventafinal";
            this.txtprecioventafinal.Size = new System.Drawing.Size(82, 24);
            this.txtprecioventafinal.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(5, 47);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(132, 18);
            this.label13.TabIndex = 0;
            this.label13.Text = "Precio de Venta:";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.Plum;
            this.groupBox5.Controls.Add(this.txtstockproducto);
            this.groupBox5.Controls.Add(this.txtprecioproducto);
            this.groupBox5.Controls.Add(this.txtnombreproducto);
            this.groupBox5.Controls.Add(this.txtidproducto);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.label11);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(299, 12);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(256, 149);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Datos del Producto";
            // 
            // txtstockproducto
            // 
            this.txtstockproducto.Location = new System.Drawing.Point(135, 108);
            this.txtstockproducto.Name = "txtstockproducto";
            this.txtstockproducto.Size = new System.Drawing.Size(115, 22);
            this.txtstockproducto.TabIndex = 8;
            // 
            // txtprecioproducto
            // 
            this.txtprecioproducto.Location = new System.Drawing.Point(135, 80);
            this.txtprecioproducto.Name = "txtprecioproducto";
            this.txtprecioproducto.Size = new System.Drawing.Size(115, 22);
            this.txtprecioproducto.TabIndex = 7;
            // 
            // txtnombreproducto
            // 
            this.txtnombreproducto.Location = new System.Drawing.Point(135, 52);
            this.txtnombreproducto.Name = "txtnombreproducto";
            this.txtnombreproducto.Size = new System.Drawing.Size(115, 22);
            this.txtnombreproducto.TabIndex = 6;
            // 
            // txtidproducto
            // 
            this.txtidproducto.Location = new System.Drawing.Point(135, 23);
            this.txtidproducto.Name = "txtidproducto";
            this.txtidproducto.Size = new System.Drawing.Size(115, 22);
            this.txtidproducto.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 16);
            this.label9.TabIndex = 4;
            this.label9.Text = "Stock:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 18);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(90, 16);
            this.label10.TabIndex = 1;
            this.label10.Text = "id Producto:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 73);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(56, 16);
            this.label11.TabIndex = 3;
            this.label11.Text = "Precio:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(7, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 16);
            this.label12.TabIndex = 2;
            this.label12.Text = "Nombre:";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.groupBox4.Controls.Add(this.txtapmaternocliente);
            this.groupBox4.Controls.Add(this.txtappaternocliente);
            this.groupBox4.Controls.Add(this.txtnombrescliente);
            this.groupBox4.Controls.Add(this.txtidcliente);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(23, 21);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(265, 140);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Datos del Cliente";
            // 
            // txtapmaternocliente
            // 
            this.txtapmaternocliente.Location = new System.Drawing.Point(135, 108);
            this.txtapmaternocliente.Name = "txtapmaternocliente";
            this.txtapmaternocliente.Size = new System.Drawing.Size(100, 22);
            this.txtapmaternocliente.TabIndex = 8;
            // 
            // txtappaternocliente
            // 
            this.txtappaternocliente.Location = new System.Drawing.Point(135, 80);
            this.txtappaternocliente.Name = "txtappaternocliente";
            this.txtappaternocliente.Size = new System.Drawing.Size(100, 22);
            this.txtappaternocliente.TabIndex = 7;
            // 
            // txtnombrescliente
            // 
            this.txtnombrescliente.Location = new System.Drawing.Point(135, 52);
            this.txtnombrescliente.Name = "txtnombrescliente";
            this.txtnombrescliente.Size = new System.Drawing.Size(100, 22);
            this.txtnombrescliente.TabIndex = 6;
            // 
            // txtidcliente
            // 
            this.txtidcliente.Location = new System.Drawing.Point(135, 23);
            this.txtidcliente.Name = "txtidcliente";
            this.txtidcliente.Size = new System.Drawing.Size(100, 22);
            this.txtidcliente.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 103);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Ap. Materno:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "id Cliente:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 16);
            this.label7.TabIndex = 3;
            this.label7.Text = "Ap. Paterno:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 16);
            this.label6.TabIndex = 2;
            this.label6.Text = "Nombre:";
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.Color.SteelBlue;
            this.groupBox7.Controls.Add(this.btnpagar);
            this.groupBox7.Controls.Add(this.lbltotalpagar);
            this.groupBox7.Controls.Add(this.lbliva);
            this.groupBox7.Controls.Add(this.label18);
            this.groupBox7.Controls.Add(this.label19);
            this.groupBox7.Controls.Add(this.eliminarseleccionproducto);
            this.groupBox7.Controls.Add(this.label17);
            this.groupBox7.Controls.Add(this.dgvresumenventa);
            this.groupBox7.Controls.Add(this.lblultimafactura);
            this.groupBox7.Controls.Add(this.label15);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox7.Location = new System.Drawing.Point(12, 411);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(1212, 242);
            this.groupBox7.TabIndex = 6;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Resumen de Venta:";
            // 
            // btnpagar
            // 
            this.btnpagar.BackColor = System.Drawing.Color.CadetBlue;
            this.btnpagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpagar.Location = new System.Drawing.Point(472, 184);
            this.btnpagar.Name = "btnpagar";
            this.btnpagar.Size = new System.Drawing.Size(252, 53);
            this.btnpagar.TabIndex = 13;
            this.btnpagar.Text = "Pagar";
            this.btnpagar.UseVisualStyleBackColor = false;
            this.btnpagar.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbltotalpagar
            // 
            this.lbltotalpagar.AutoSize = true;
            this.lbltotalpagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalpagar.Location = new System.Drawing.Point(1090, 215);
            this.lbltotalpagar.Name = "lbltotalpagar";
            this.lbltotalpagar.Size = new System.Drawing.Size(39, 20);
            this.lbltotalpagar.TabIndex = 12;
            this.lbltotalpagar.Text = "-----";
            // 
            // lbliva
            // 
            this.lbliva.AutoSize = true;
            this.lbliva.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbliva.Location = new System.Drawing.Point(1090, 195);
            this.lbliva.Name = "lbliva";
            this.lbliva.Size = new System.Drawing.Size(39, 20);
            this.lbliva.TabIndex = 11;
            this.lbliva.Text = "-----";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(984, 195);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(74, 16);
            this.label18.TabIndex = 9;
            this.label18.Text = "IVA(%16):";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(920, 215);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(138, 22);
            this.label19.TabIndex = 10;
            this.label19.Text = "Total a Pagar:";
            // 
            // eliminarseleccionproducto
            // 
            this.eliminarseleccionproducto.BackColor = System.Drawing.Color.CadetBlue;
            this.eliminarseleccionproducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eliminarseleccionproducto.Location = new System.Drawing.Point(1018, 15);
            this.eliminarseleccionproducto.Name = "eliminarseleccionproducto";
            this.eliminarseleccionproducto.Size = new System.Drawing.Size(111, 34);
            this.eliminarseleccionproducto.TabIndex = 4;
            this.eliminarseleccionproducto.Text = "Eliminar";
            this.eliminarseleccionproducto.UseVisualStyleBackColor = false;
            this.eliminarseleccionproducto.Click += new System.EventHandler(this.eliminarseleccionproducto_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(762, 23);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(226, 20);
            this.label17.TabIndex = 3;
            this.label17.Text = "Seleccionar para Eliminar";
            // 
            // dgvresumenventa
            // 
            this.dgvresumenventa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvresumenventa.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvresumenventa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvresumenventa.Location = new System.Drawing.Point(23, 55);
            this.dgvresumenventa.Name = "dgvresumenventa";
            this.dgvresumenventa.ReadOnly = true;
            this.dgvresumenventa.RowHeadersWidth = 51;
            this.dgvresumenventa.RowTemplate.Height = 24;
            this.dgvresumenventa.Size = new System.Drawing.Size(1145, 123);
            this.dgvresumenventa.TabIndex = 2;
            this.dgvresumenventa.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvresumenventa_CellContentClick);
            // 
            // lblultimafactura
            // 
            this.lblultimafactura.AutoSize = true;
            this.lblultimafactura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblultimafactura.Location = new System.Drawing.Point(274, 22);
            this.lblultimafactura.Name = "lblultimafactura";
            this.lblultimafactura.Size = new System.Drawing.Size(39, 20);
            this.lblultimafactura.TabIndex = 1;
            this.lblultimafactura.Text = "-----";
            this.lblultimafactura.Click += new System.EventHandler(this.lblultimafactura_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(25, 22);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(199, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "Ultima Factura Creada";
            // 
            // FormVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1222, 665);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "FormVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormVentas";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvclientes)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproductos)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvresumenventa)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvclientes;
        private System.Windows.Forms.TextBox txtbuscarcliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvproductos;
        private System.Windows.Forms.TextBox txtbuscarproducto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtstockproducto;
        private System.Windows.Forms.TextBox txtprecioproducto;
        private System.Windows.Forms.TextBox txtnombreproducto;
        private System.Windows.Forms.TextBox txtidproducto;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtapmaternocliente;
        private System.Windows.Forms.TextBox txtappaternocliente;
        private System.Windows.Forms.TextBox txtnombrescliente;
        private System.Windows.Forms.TextBox txtidcliente;
        private System.Windows.Forms.Button btndeshabilitar;
        private System.Windows.Forms.Button btnhabilitar;
        private System.Windows.Forms.TextBox txtprecioventafinal;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnagregarproducto;
        private System.Windows.Forms.TextBox txtcantidadventa;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label lblultimafactura;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button eliminarseleccionproducto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DataGridView dgvresumenventa;
        private System.Windows.Forms.Label lbltotalpagar;
        private System.Windows.Forms.Label lbliva;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnpagar;
    }
}