using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace mssa_3._4
{
    public partial class MainForm : Form
    {
        private List<Coffee> coffees = new List<Coffee>();

        public MainForm()
        {
            InitializeComponent();
            dataGridView1.DataSource = new BindingSource { DataSource = coffees };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var coffee = new Coffee
            {
                Name = txtName.Text,
                Size = txtSize.Text,
                Price = decimal.TryParse(txtPrice.Text, out var price) ? price : 0,
                RoastLevel = txtRoastLevel.Text,
                IsDecaf = chkIsDecaf.Checked
            };
            coffees.Add(coffee);
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow?.DataBoundItem is Coffee selectedCoffee)
            {
                coffees.Remove(selectedCoffee);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new BindingSource { DataSource = coffees };
        }
    }
}