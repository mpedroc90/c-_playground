using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GeneticAlgorithms;

namespace n_Reinas
{
    public partial class FChessBoard : Form
    {
        
        Panel[,] chessboard;

        Form parent;
        public FChessBoard(Form parent)
        {
            this.parent = parent;
            InitializeComponent();
            progressBar1.Visible = false;
            progressBar1.Value = 0;
            
        }
      
        private void ShowChessboard(int n,Individuo individuo)
        {
           // MessageBox.Show(individuo.Heuristic.ToString());

           chessboard = new Panel[n, n];
           double x = progressBar1.Value;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    chessboard[i, j] = new Panel(); // Creo el panel
                    this.chessboard[i, j].Size = new System.Drawing.Size(panel2.Width / (n + 2), panel2.Width / (n + 2));//Establece el tama;o de la casilla basado en la longitud del panel y el tama;o del elemento
                    //this.chessboard[i, j].Name = "Panel" + i + "" + j;
                    //Dibuja la casilla en la posiscion que va 
                    this.chessboard[i, j].Location = new System.Drawing.Point(j * chessboard[i, j].Width + 6, i * chessboard[i, j].Width + 6);
                    //Establece el color de la casilla
                    if (i % 2 == 0)
                        this.chessboard[i, j].BackColor = j % 2 == 0 ? Color.White : Color.Black;
                    else
                        this.chessboard[i, j].BackColor = j % 2 == 0 ? Color.Black : Color.White;
                    panel2.Controls.Add(this.chessboard[i, j]);// Agrega la casilla al panel


                    progressBar1.Value++;
                }
              
            }
            // Muestra la solucion
            for (int i = 0; i < n; i++)
            {
                progressBar1.Value++;
                chessboard[individuo[i], i].BackgroundImage = Image.FromFile("queen.bmp");
                chessboard[individuo[i], i].BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                progressBar1.Visible = true;
                progressBar1.Value = 0;
                panel2.Controls.Clear();
                progressBar1.Value = 5;
                int CantIndEnUnaGeneracion = (int)numericUpDownCantIndEnUnaGeneracion.Value;
                int CantIteraciones = (int)numericUpDownCantIteraciones.Value;
                int LongitudTablero = (int)numericUpDownLongitudTablero.Value;
                double ProbabilidadCruzamiento = (double)numericUpDownProbabilidadCruzamiento.Value;
                double ProbabilidadMutacion = (double)numericUpDownProbabilidadMutacion.Value;
                NQueenProblem nqueen = new NQueenProblem(LongitudTablero, 1, 1, CantIndEnUnaGeneracion, CantIteraciones);
                Individuo a = nqueen.Solved();
                progressBar1.Maximum = 50 + LongitudTablero * LongitudTablero + LongitudTablero;
                progressBar1.Value = 50;
                ShowChessboard(LongitudTablero, a);

            }
            catch (Exception lena)
            { MessageBox.Show(lena.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { progressBar1.Visible = false;}

          
            }
        

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            parent.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
