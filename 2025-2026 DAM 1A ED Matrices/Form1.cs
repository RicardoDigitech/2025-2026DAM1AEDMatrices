using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1A_ED_Matrices
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Arrays unidimensionales
            int[] enteros = new int[5];
            int[] enterosE =
            {
                0, 1, 2
            };

            for (int i = 0; i < enteros.Length; i++)
            {
                enteros[i] = 0;
            }

            // Arrays bidimensionales regulares
            int[,] bi = new int[3, 3];
            int[,] biE =
            {
                {1 , 3 , 5 },
                {7 , 9 , 11},
                {13, 15, 17}
            };

            for (int i = 0; i < bi.GetLength(0); i++)
            {
                for (int j = 0; j < bi.GetLength(1); j++)
                {
                    bi[i, j] = 0;
                }
            }

            // Arrays bidimensionales irregulares
            int[][] irr = new int[3][];
            irr[0] = new int[3];
            irr[1] = new int[17];
            irr[2] = new int[234];

            // Creación de elementos por código
            Button[,] botones = new Button[3, 3];

            for (int i = 0; i < botones.GetLength(0); i++)
            {
                for (int j = 0; j < botones.GetLength(1); j++)
                {
                    botones[i, j] = new Button();

                    botones[i, j].Width = 100;
                    botones[i, j].Height = 100;

                    botones[i, j].Top = i * 100;
                    botones[i, j].Left = j * 100;

                    botones[i, j].Text = "Botón " + i + " " + j;
                    botones[i, j].Tag = "" + i + "" + j;

                    botones[i, j].Click += new EventHandler(botonPulsado);

                    this.Controls.Add(botones[i, j]);
                }
            }
        }

        private void botonPulsado(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            MessageBox.Show(boton.Text);
        }
    }
}
