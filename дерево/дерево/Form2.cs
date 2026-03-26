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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            flags = new int[dugi.Length / 3, 2];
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

        int[,] flags;
        int[] uzli = new int[23];

        int v, k = 0, count = 0;

        private void Form2_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            button3.Enabled = false;
            dataGridView1.RowCount = 23;
            dataGridView1.ColumnCount = 1;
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

            dataGridView1.Columns[0].HeaderCell.Value = "Использовано";

            dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
            dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;

            dataGridView2.RowCount = dugi.Length/3;
            dataGridView2.ColumnCount = 5;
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
            dataGridView2.Columns[4].HeaderCell.Value = "Выбор";

            dataGridView2.Width = dataGridView2.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView2.RowHeadersWidth;
            dataGridView2.Height = dataGridView2.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView2.ColumnHeadersHeight;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = false;
            Array.Clear(flags, 0, flags.Length);
            Array.Clear(uzli, 0, uzli.Length);
            textBox1.Clear();
            k = 0;
            count = 0;
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView2.Rows.Clear();
            dataGridView2.Columns.Clear();

            dataGridView1.RowCount = 23;
            dataGridView1.ColumnCount = 1;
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

            dataGridView1.Columns[0].HeaderCell.Value = "Использовано";

            dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
            dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;

            dataGridView2.RowCount = dugi.Length / 3;
            dataGridView2.ColumnCount = 5;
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
            dataGridView2.Columns[4].HeaderCell.Value = "Выбор";

            dataGridView2.Width = dataGridView2.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView2.RowHeadersWidth;
            dataGridView2.Height = dataGridView2.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView2.ColumnHeadersHeight;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            v = 1;

            uzli[v - 1] = 1;
            k++;

            for (int i = 0; i < dugi.Length / 3; i++) 
            {
                int v1 = dugi[i, 0];
                int v2 = dugi[i, 1];

                if (v1 == v || v2 == v) 
                {
                    flags[i, 1] = 1;  
                }
            }
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = uzli[i].ToString();
            }
            for (int i = 0; i < dataGridView2.RowCount; i++)
            {
                for (int j = 3; j < 5; j++)
                {
                    dataGridView2.Rows[i].Cells[j].Value = flags[i, j-3];
                }
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (k < 23)
            {
                k++;
                int min = int.MaxValue;
                int ind=-1;

                for (int i = 0; i < dugi.Length / 3; i++) 
                {
                    for (int j = 0; j < dugi.Length / 3; j++) 
                    {
                        if (flags[j, 1] == 1 && flags[j, 0] == 0 && dugi[j, 2] < min) 
                        {
                            min = dugi[j, 2];
                            ind = j;
                        }
                    }
                    if (flags[i, 1] == 1 && flags[i, 0] == 0 && dugi[i, 2] == min) 
                    {
                        if (uzli[dugi[i, 0] - 1] == 1)
                        {
                            if (uzli[dugi[i, 1] - 1] != 1)
                            {
                                v = dugi[i, 1];
                                uzli[dugi[i, 1] - 1] = 1;
                                flags[ind, 0] = 1;
                                count += dugi[ind, 2];

                                for (int j = 0; j < dugi.Length / 3; j++)
                                {
                                    int v1 = dugi[j, 0];
                                    int v2 = dugi[j, 1];

                                    if (v1 == v || v2 == v)
                                    {
                                        flags[j, 1] = 1;
                                    }
                                }
                                break;
                            }
                            else 
                            {
                                min = int.MaxValue;
                                flags[ind, 0] = -1;
                                i = 0;
                            }
                        }

                        if (uzli[dugi[i, 1] - 1] == 1)
                        {
                            if (uzli[dugi[i, 0] - 1] != 1)
                            {
                                v = dugi[i, 0];
                                uzli[dugi[i, 0] - 1] = 1;
                                flags[ind, 0] = 1;
                                count += dugi[ind, 2];

                                for (int j = 0; j < dugi.Length / 3; j++)
                                {
                                    int v1 = dugi[j, 0];
                                    int v2 = dugi[j, 1];

                                    if (v1 == v || v2 == v)
                                    {
                                        flags[j, 1] = 1;
                                    }
                                }
                                break;
                            }
                            else
                            {
                                min = int.MaxValue;
                                flags[ind, 0] = -1;
                                i = 0;
                            }
                        }
                    }
                }

                textBox1.Text = count.ToString();

                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    dataGridView1.Rows[i].Cells[0].Value = uzli[i].ToString();
                }
                for (int i = 0; i < dataGridView2.RowCount; i++)
                {

                    for (int j = 3; j < 5; j++)
                    {
                        if (flags[i, 0] == 0 && flags[i, 1] == 1)
                        {
                            dataGridView2.Rows[i].DefaultCellStyle.BackColor = Color.Aqua;
                        }
                        else if (flags[i, 0] == -1 && flags[i, 1] == 1)
                        {
                            dataGridView2.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else 
                        {
                            dataGridView2.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        }
                        dataGridView2.Rows[i].Cells[j].Value = flags[i, j - 3];
                    }
                }
            }
            else 
            {
                button3.Enabled = false;
            }
        }
    }
}
