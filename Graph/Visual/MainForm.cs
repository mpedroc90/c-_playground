using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.PowerPacks;
using Grafo.Algoritmo;
using System.IO;

namespace Visual
{
    public partial class MainForm : Form
    {
        private InsertarArista a;
        Mapa mapa;



        public MainForm()
        {
            InitializeComponent();
            NuevoProyecto();
     }
    
        private void disjktraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (shapeContainer1.FormaSeleccionada is NodoVisual)
                {
                    Disjktra<string> d = mapa.Diskjtra((shapeContainer1.FormaSeleccionada as NodoVisual).Nodo1);
                    richTextBox1.AppendText("Disjktra\n");
                    richTextBox1.AppendText("Vertice Inicial: " + (shapeContainer1.FormaSeleccionada as NodoVisual).Nodo1.Valor);
                    richTextBox1.AppendText("\nNodos    Distacia Minima\n");
                    foreach (var nodos in shapeContainer1.Shapes)
                    {
                        if (nodos is NodoVisual)
                        {
                            if (d.Distancia.ContainsKey((nodos as NodoVisual).Nodo1))
                                richTextBox1.AppendText(string.Format("{0}      {1}\n", (nodos as NodoVisual).Nodo1.Valor, d[(nodos as NodoVisual).Nodo1].ToString("0.00")));
                            else
                                richTextBox1.AppendText(string.Format("{0}      {1}\n", (nodos as NodoVisual).Nodo1.Valor, "No existe Camino"));
                        }
                    }


                    richTextBox1.AppendText("Caminos Minimos desde el vertice inicial\n");

                    foreach (var nodos in shapeContainer1.Shapes)
                    {

                        if (nodos is NodoVisual)
                        {
                            if (d.Distancia.ContainsKey((nodos as NodoVisual).Nodo1))
                            {
                                string aux = "";
                                var path = d.Path((nodos as NodoVisual).Nodo1);
                                foreach (var a in path)
                                    aux += a + ", ";
                                richTextBox1.AppendText(aux.Trim(new[] { ' ', ',' }) + "\n");
                            }
                        }

                    }




                }
                else
                    throw new Exception("Debe seleccionar un nodo");
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void primToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                if ((shapeContainer1.FormaSeleccionada is NodoVisual))
                {
                    Prim<string> p = mapa.Prim((shapeContainer1.FormaSeleccionada as NodoVisual).Nodo1);
                    richTextBox1.AppendText("Prim\n");
                    richTextBox1.AppendText("Costo del Arbol de Expanción Mínima(AEM): " + p.Cost.ToString("0.00") + "\n");
                    richTextBox1.AppendText("Cantidad de Componentes Conexas:     " + p.CantidadComponentesConexas + "\n");
                    richTextBox1.AppendText("Arista que conforma el AEM\n");
                    int i = 1;
                    foreach (var a in p.Aristas)
                        richTextBox1.AppendText((i++) + ") " + a.NodoEntrada.Valor + " " + a.NodoSalida + " " + a.Costo.ToString("0.00") + "\n");
                }
                else
                    throw new Exception("Debe seleccionar un nodo");
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void kruskalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Kruskal<string> k = mapa.Krukal();
                richTextBox1.AppendText("Kruskal\n");
                richTextBox1.AppendText("Costo del Arbol de Expanción Mínima(AEM): " + k.Costo.ToString("0.00") + "\n");
                richTextBox1.AppendText("Cantidad de Componentes Conexas:     " + k.CantidadComponentesConexas + "\n");
                richTextBox1.AppendText("Arista que conforma el AEM\n");
                int i = 1;
                foreach (var a in k.Aristas)
                    richTextBox1.AppendText((i++) + ") " + a.NodoEntrada.Valor + " " + a.NodoSalida + " " + a.Costo.ToString("0.00") + "\n");


            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NuevoProyecto(object sender, EventArgs e)
        {
            NuevoProyecto();
        }

        private void NuevoProyecto()
        {

            if (mapa != null && mapa.AlgunCambio)
            {
                var aux = MessageBox.Show("Desea Guardar el grafo", "Guardar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (aux == DialogResult.Yes)
                    Guardar(new object(), new EventArgs());
                else if (aux == DialogResult.Cancel)
                    return;
            }

            saveFileDialog1.FileName = "";
            richTextBox1.Clear();
            mapa = new Mapa(shapeContainer1, splitContainer1.Panel1);
            mapa.Reset();
        }

        private void Guardar(object sender, EventArgs e)
        {
            try
            {
                if (mapa.AlgunCambio)
                {
                    DialogResult aux = DialogResult.Cancel;
                    if (saveFileDialog1.FileName.Trim() == "")
                        aux = saveFileDialog1.ShowDialog();
                    else
                        aux = DialogResult.OK;

                    if (aux == DialogResult.OK)
                    {
                        mapa.Guardar(saveFileDialog1.FileName);
                        mapa.AlgunCambio = false;
                    }

                }
            }
            catch (Exception error)
            {
                saveFileDialog1.FileName = "";
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Abrir(object sender, EventArgs e)
        {
            try
            {
                NuevoProyecto();
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    mapa.Abrir(openFileDialog1.FileName);
                    saveFileDialog1.FileName = openFileDialog1.FileName;
                    mapa.AlgunCambio = false;
                }
            }
            catch (Exception error)
            {

                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
        
        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            if (saveFileDialog2.ShowDialog() == DialogResult.OK)
            {
                StreamWriter w = new StreamWriter(saveFileDialog2.FileName);
                w.WriteLine(richTextBox1.Text);
                w.Flush();
                w.Close();
             }
        }

        private void arcecaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutBox1().ShowDialog();

        }




       

   }
}
