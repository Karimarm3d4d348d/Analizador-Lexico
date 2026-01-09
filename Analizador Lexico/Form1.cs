using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Analizador_Lexico
{
    public partial class Form1 : Form
    {
        private string codigo;

        // Tabla de estados
        private static readonly int[,] tablaEstados = new int[,] {
    //   l   L   d   _   .   +   -   *   /   =   <   >   !   e   E   &   |   '   "   #   %   (   )   [   ]   ;   ,   :  \t  \n   b
    {1,  2,  3,506,506,105,106,107,108,  9, 10, 11, 12,506,506, 13, 14, 15, 17, 19,128,119,120,121,122,123,124,129,  0,  0,  0}, //0
    {1,  2,  2,  2,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100,100}, //1
    {2,  2,  2,  2,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101}, //2
    {102,102, 3,102,  4,102,102,102,102,102,102,102,102,  5,  5,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102}, //3 
    {500,500, 5,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500,500}, //4
    {103,103, 5,103,103,103,103,103,103,103,103,103,103,  6,  6,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103}, //5 
    {501,501, 8,501,501,  7,  7,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501,501}, //6 
    {502,502, 8,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502,502}, //7 
    {104,104, 8,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104,104}, //8 
    {109,109,109,109,109,109,109,109,109,110,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109}, //9
    {111,111,111,111,111,111,111,111,111,112,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111}, //10
    {113,113,113,113,113,113,113,113,113,114,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113}, //11
    {116,116,116,116,116,116,116,116,116,115,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116}, //12
    {503,503,503,503,503,503,503,503,503,503,503,503,503,503,503,117,503,503,503,503,503,503,503,503,503,503,503,503,503,503,503}, //13
    {504,504,504,504,504,504,504,504,504,504,504,504,504,504,504,504,118,504,504,504,504,504,504,504,504,504,504,504,504,504,504}, //14
    { 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16,505, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16}, //15
    {507,507,507,507,507,507,507,507,507,507,507,507,507,507,507,507,507,125,507,507,507,507,507,507,507,507,507,507,507,507,507}, //16
    { 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 18, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17, 17}, //17
    {126,126,126,126,126,126,126,126,126,126,126,126,126,126,126,126,126,126, 17,126,126,126,126,126,126,126,126,126,126,126,126}, //18
    { 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19,127, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19, 19}  //19
};


        // Palabras reservadas (sin importar mayúsculas/minúsculas)
        private List<string> palabrasReservadas = new List<string>
        {
            "library", "class", "end", "int", "float", "char", "string", "boolean",
            "void", "if", "elseif", "else", "repeat", "until", "while",
            "for", "read", "write", "def", "as", "function", "public", "private",
            "protected", "abstract", "return"
        };
        public Form1()
        {
            InitializeComponent();
            InicializarTablaTokens();
        }
        private void InicializarTablaTokens()
        {
            // Configurar columnas del DataGridView
            tablaToken.Columns.Clear();
            tablaToken.Columns.Add("Lexema", "Dato Ingresado");
            tablaToken.Columns.Add("Token", "Identificador");
            tablaToken.Columns.Add("Numero", "Número de Identificador");

            tablaToken.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablaToken.ReadOnly = true;
            tablaToken.AllowUserToAddRows = false;
        }
        private void Analiza(string codigo)
        {
            StringBuilder token = new StringBuilder();
            int estado = 0;

            foreach (char c in codigo)
            {
                int col = ObtenerColumna(c);

                if (c == ' ' || c == '\t' || c == '\n')
                {
                    if (token.Length > 0)
                    {
                        ProcesarTokenFinal(estado, token.ToString());
                    }

                    token.Clear();
                    estado = 0;
                    continue;
                }

                if (col == 31)
                {
                    if (token.Length > 0)
                    {
                        ProcesarTokenFinal(estado, token.ToString());
                        token.Clear();
                    }

                    Error(506, c.ToString());
                    estado = 0;
                    continue;
                }

                int valor = tablaEstados[estado, col];

                if (valor < 100)
                {
                    token.Append(c);
                    estado = valor;
                    continue;
                }

                if (valor >= 100 && valor < 500)
                {
                    token.Append(c);
                    ProcesarTokenFinal(valor, token.ToString());
                    token.Clear();
                    estado = 0;
                    continue;
                }

                if (valor >= 500)
                {
                    token.Append(c);
                    Error(valor, token.ToString());
                    token.Clear();
                    estado = 0;
                    continue;
                }
            }

            if (token.Length > 0)
            {
                ProcesarTokenFinal(estado, token.ToString());
            }
        }
        private void ProcesarTokenFinal(int estado, string lexema)
        {
            if (estado == 1 || estado == 2)
            {
                if (EsPalabraReservada(lexema))
                    AgregarToken(100, lexema);
                else
                    AgregarToken(101, lexema);
                return;
            }

            if (estado == 3)
            {
                AgregarToken(102, lexema);
                return;
            }

            if (estado == 5)
            {
                AgregarToken(103, lexema);
                return;
            }

            if (estado == 8)
            {
                AgregarToken(104, lexema);
                return;
            }

            if (estado >= 100 && estado < 500)
            {
                AgregarToken(estado, lexema);
                return;
            }

            if (estado >= 500)
            {
                Error(estado, lexema);
                return;
            }

            Error(500, lexema);
        }


        
        private int ObtenerColumna(char c)
        {
            // E/e para exponente
            if (c == 'e') return 13;
            if (c == 'E') return 14;

            if (char.IsLower(c)) return 0;
            if (char.IsUpper(c)) return 1;
            if (char.IsDigit(c)) return 2;

            switch (c)
            {
                case '_': return 3;
                case '.': return 4;
                case '+': return 5;
                case '-': return 6;
                case '*': return 7;
                case '/': return 8;
                case '=': return 9;
                case '<': return 10;
                case '>': return 11;
                case '!': return 12;
                case '&': return 15;
                case '|': return 16;
                case '\'': return 17;
                case '"': return 18;
                case '#': return 19;
                case '%': return 20;
                case '(': return 21;
                case ')': return 22;
                case '[': return 23;
                case ']': return 24;
                case ';': return 25;
                case ',': return 26;
                case ':': return 27;
                case '\t': return 28;
                case '\n': return 29;
                case ' ': return 30;
            }

            return 31; // desconocido
        }


        private bool EsPalabraReservada(string lexema)
        {
            // Comparación sin importar mayúsculas/minúsculas
            return palabrasReservadas.Contains(lexema.ToLower());
        }

        private void AgregarToken(int numeroToken, string lexema)
        {
            string identificador = ObtenerNombreToken(numeroToken, lexema);

            // Agregar fila a la tabla
            tablaToken.Rows.Add(lexema, identificador, numeroToken);
        }

            private string ObtenerNombreToken(int numero, string lexema)
        {
            if (EsPalabraReservada(lexema))
                return "Palabra reservada";

            switch (numero)
            {
                case 100: return "Palabra reservada";
                case 101: return "Identificador";

                case 102: return "Entero";
                case 103: return "Real";
                case 104: return "Notación científica";

                case 105: return "Suma (+)";
                case 106: return "Resta (-)";
                case 107: return "Multiplicación (*)";
                case 108: return "División (/)";

                case 109: return "Asignación (=)";
                case 110: return "Igual (==)";

                case 111: return "Menor (<)";
                case 112: return "Menor igual (<=)";
                case 113: return "Mayor (>)";
                case 114: return "Mayor igual (>=)";
                case 115: return "Diferente (!=)";
                case 116: return "Not (!)";
                case 117: return "AND (&&)";
                case 118: return "OR (||)";

                case 119: return "Paréntesis que abre";
                case 120: return "Paréntesis que cierra";

                case 121: return "Corchete que abre";
                case 122: return "Corchete que cierra";

                case 123: return "Punto y coma";
                case 124: return "Coma";

                case 125: return "Constante carácter";
                case 126: return "Constante string";

                case 127: return "Comentario de línea";

                case 128: return "Módulo (%)";
                case 129: return "Dos puntos (:)";

                default:
                    return "Token desconocido";
            }
        }




        private void Error(int codigo, string lexema)
        {
            string mensaje;

            switch (codigo)
            {
                case 500:
                    mensaje = "Error 500: Número real incorrecto (falta decimal o formato inválido)";
                    break;

                case 501:
                    mensaje = "Error 501: Exponente incorrecto (falta dígito después de E/e)";
                    break;

                case 502:
                    mensaje = "Error 502: Notación científica inválida";
                    break;

                case 503:
                    mensaje = "Error 503: Operador AND incorrecto (& sin segundo &)";
                    break;

                case 504:
                    mensaje = "Error 504: Operador OR incorrecto (| sin segundo |)";
                    break;

                case 505:
                    mensaje = "Error 505: Constante carácter incorrecta";
                    break;

                case 506:
                    mensaje = "Error 506: Símbolo no reconocido";
                    break;

                case 507:
                    mensaje = "Error 507: Constante string mal formada";
                    break;

                default:
                    mensaje = "Error desconocido";
                    break;
            }

            tablaToken.Rows.Add(lexema, mensaje, codigo);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos IYA|*.iya|Todos los archivos|*.*";
            openFileDialog.Title = "Abrir archivo .iya";
            openFileDialog.DefaultExt = "iya";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string contenido = File.ReadAllText(openFileDialog.FileName);
                    txCodigo.Text = contenido;
                    MessageBox.Show("Archivo cargado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al abrir el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tablaTokens_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos IYA|*.iya|Todos los archivos|*.*";
            saveFileDialog.Title = "Guardar archivo .iya";
            saveFileDialog.DefaultExt = "iya";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, txCodigo.Text);
                    MessageBox.Show("Archivo guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txCodigo.Text = "";
            tablaToken.Rows.Clear();
            MessageBox.Show("Campos limpios", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAnalizar_Click_1(object sender, EventArgs e)
        {
            try
            {
                codigo = txCodigo.Text;

                // Limpiar la tabla
                tablaToken.Rows.Clear();

                // Analizar el código
                Analiza(codigo);

                MessageBox.Show("Análisis completado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al analizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
           "¿Está seguro que desea salir?",
           "Confirmar salida",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Question
       );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
