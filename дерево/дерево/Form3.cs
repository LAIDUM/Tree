using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace дерево
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        int[,] dugi = new int[,]
        {
            {1, 5, 3},
            {1, 14, 5},
            {1, 18, 6},
            {1, 23, 13},
            {2, 7, 15},
            {2, 11, 5},
            {2, 16, 7},
            {3, 5, 4},
            {3, 16, 2},
            {3, 17, 11},
            {3, 19, 9},
            {4, 6, 4},
            {4, 9, 3},
            {4, 23, 1},
            {5, 22, 14},
            {6, 12, 5},
            {6, 21, 6},
            {7, 16, 1},
            {7, 19, 7},
            {8, 11, 9},
            {8, 13, 12},
            {8, 17, 2},
            {9, 12, 15},
            {9, 15, 14},
            {10, 15, 5},
            {10, 22, 15},
            {10, 23, 9},
            {11, 16, 15},
            {11, 17, 3},
            {12, 20, 3},
            {13, 18, 8},
            {13, 20, 7},
            {14, 22, 11},
            {14, 23, 6},
            {15, 23, 7},
            {16, 19, 4},
            {17, 18, 4},
            {18, 21, 4},
            {20, 21, 14}
        };
        int[,] uzli = new int[23,2];
        string[] flags;
        int k = 1, d_count = 0, v_count = 0, f_count = 0, count = 0;

        private void Form3_Load(object sender, EventArgs e)
        {
            flags = new string[dugi.Length/3];
            for (int i = 0; i < dugi.Length/3 - 1; i++)
            {
                for (int j = 0; j < dugi.Length/3 - i - 1; j++)
                {
                    if (dugi[j, 2] > dugi[j + 1, 2])
                    {
                        for (int c = 0; c < 3; c++)
                        {
                            int temp = dugi[j, c];
                            dugi[j, c] = dugi[j + 1, c];
                            dugi[j + 1, c] = temp;
                        }
                    }
                }
            }
            button2.Enabled = false;
            button3.Enabled = false;
            dataGridView1.RowCount = 23;
            dataGridView1.ColumnCount = 2;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.AutoResizeColumnHeadersHeight();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 12);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12);
            dataGridView1.RowHeadersDefaultCellStyle.Font = new Font("Arial", 12);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridView1.Columns[0].HeaderCell.Value = "№ дерева";

            dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
            dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;

            dataGridView2.RowCount = dugi.Length / 3;
            dataGridView2.ColumnCount = 4;
            dataGridView2.ScrollBars = ScrollBars.None;
            dataGridView2.AutoResizeColumnHeadersHeight();
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView2.DefaultCellStyle.Font = new Font("Arial", 12);
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12);
            dataGridView2.RowHeadersDefaultCellStyle.Font = new Font("Arial", 12);

            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                dataGridView2.Rows[i].HeaderCell.Value = (i + 1).ToString();
                for (int j = 0; j < 3; j++)
                {
                    dataGridView2.Rows[i].Cells[j].Value = dugi[i, j].ToString();
                }
            }

            for (int i = 0; i < dataGridView2.ColumnCount; i++)
            {
                dataGridView2.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView2.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridView2.Columns[0].HeaderCell.Value = "№ левой";
            dataGridView2.Columns[1].HeaderCell.Value = "№ правой";
            dataGridView2.Columns[2].HeaderCell.Value = "Длина";
            dataGridView2.Columns[3].HeaderCell.Value = "Использовано";

            dataGridView2.Width = dataGridView2.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView2.RowHeadersWidth;
            dataGridView2.Height = dataGridView2.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView2.ColumnHeadersHeight;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button2.Enabled = true;
            button3.Enabled = true;
            d_count++;
            flags[0] = d_count.ToString();
            uzli[dugi[0,0] - 1, 0] = d_count;
            uzli[dugi[0, 1] - 1, 0] = d_count;
            count += dugi[0, 2];
            v_count += 2;

            for (int i = 0; i < dataGridView1.RowCount; i++) 
            {
                dataGridView1.Rows[i].Cells[0].Value = uzli[i, 0].ToString();
            }

            for (int i = 0; i < dataGridView2.RowCount; i++) 
            {
                dataGridView2.Rows[i].Cells[3].Value = flags[i];
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (k < 23)
            {
                k++;
                for (int i = 0; i < dugi.Length / 3; i++) 
                {
                    if (v_count != 23)
                    {
                        if (flags[i] == null)
                        {
                            int v1 = dugi[i, 0];
                            int v2 = dugi[i, 1];

                            if (uzli[v1 - 1, 0] != 0 && uzli[v2 - 1, 0] == 0)
                            {
                                flags[i] = uzli[v1 - 1, 0].ToString();
                                uzli[v2 - 1, 0] = uzli[v1 - 1, 0];
                                count += dugi[i, 2];
                                v_count++;
                                break;
                            }
                            else if (uzli[v1 - 1, 0] == 0 && uzli[v2 - 1, 0] != 0)
                            {
                                flags[i] = uzli[v2 - 1, 0].ToString();
                                uzli[v1 - 1, 0] = uzli[v2 - 1, 0];
                                v_count++;
                                count += dugi[i, 2];
                                break;
                            }
                            else if (uzli[v1 - 1, 0] == 0 && uzli[v2 - 1, 0] == 0)
                            {
                                d_count++;
                                flags[i] = d_count.ToString();
                                uzli[v1 - 1, 0] = d_count;
                                uzli[v2 - 1, 0] = d_count;
                                count += dugi[i, 2];
                                v_count += 2;
                                break;
                            }
                            else
                            {
                                flags[i] = (-1).ToString();
                            }

                        }
                    }
                    else if (v_count == 23 && f_count==23 ) 
                    {
                        button3.Enabled = false;
                    }
                    else 
                    {
                            for (int j = 0; j < dugi.Length / 3; j++) 
                            {
                                if (flags[j] == "-1" || flags[j] == null) 
                                {
                                    int v1 = dugi[j, 0];
                                    int v2 = dugi[j, 1];
                                    if (f_count == 0)
                                    {
                                        if (uzli[v1 - 1, 1] == 0 || uzli[v2 - 1, 1] == 0)
                                        {
                                            int d1 = uzli[v1 - 1, 0];
                                            int d2 = uzli[v2 - 1, 0];

                                            for (int t = 0; t < uzli.Length / 2; t++)
                                            {
                                                if (uzli[t, 0] == d1 || uzli[t, 0] == d2)
                                                {
                                                    uzli[t, 1] = 1;
                                                    f_count++;
                                                }
                                            }
                                            count += dugi[j, 2];
                                            flags[j] = uzli[v1 - 1, 0].ToString() + "," + uzli[v2 - 1, 0].ToString();
                                            break;
                                        }
                                    }
                                    else 
                                    {
                                        if (uzli[v1 - 1, 1] == 0 && uzli[v2 - 1, 1] != 0) 
                                        {
                                            int d1 = uzli[v1 - 1, 0];
                                            for (int t = 0; t < uzli.Length / 2; t++)
                                            {
                                                if (uzli[t, 0] == d1)
                                                {
                                                    uzli[t, 1] = 1;
                                                    f_count++;
                                                }
                                            }
                                            count += dugi[j, 2];
                                            flags[j] = uzli[v1 - 1, 0].ToString() + "," + uzli[v2 - 1, 0].ToString();
                                            break;
                                        }
                                        else if(uzli[v1 - 1, 1] != 0 && uzli[v2 - 1, 1] == 0)
                                        {
                                            int d2 = uzli[v2 - 1, 0];
                                            for (int t = 0; t < uzli.Length / 2; t++)
                                            {
                                                if (uzli[t, 0] == d2)
                                                {
                                                    uzli[t, 1] = 1;
                                                    f_count++;
                                                }
                                            }
                                            count += dugi[j, 2];
                                            flags[j] = uzli[v1 - 1, 0].ToString() + "," + uzli[v2 - 1, 0].ToString();
                                            break;
                                        }
                                    }
                                }
                            }
                            break;
                    }
                }


                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    dataGridView1.Rows[i].Cells[0].Value = uzli[i, 0].ToString();
                    dataGridView1.Rows[i].Cells[1].Value = uzli[i, 1].ToString();
                }

                for (int i = 0; i < dataGridView2.RowCount; i++)
                {
                    dataGridView2.Rows[i].Cells[3].Value = flags[i];
                }
                textBox1.Text = count.ToString();

            }
            else 
            {
                button3.Enabled = false;
            }
        }
    }
}
