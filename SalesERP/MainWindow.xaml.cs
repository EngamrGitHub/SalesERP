using SalesERP.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ERPDesktop
{
    public partial class MainWindow : Window
    {
        ERPContext db = new ERPContext();

        List<InvoiceDetail> invoiceItems =
            new List<InvoiceDetail>();

        List<Item> allItems;

        public MainWindow()
        {
            InitializeComponent();

            dgItems.ItemsSource = invoiceItems;

            LoadCustomers();
            LoadItems();
            NewInvoice();

            dgItems.Loaded += DgItems_Loaded;
        }

        private void DgItems_Loaded(object sender, RoutedEventArgs e)
        {
            var comboColumn = dgItems.Columns[0] as DataGridComboBoxColumn;
            comboColumn.ItemsSource = allItems;
        }

        void LoadCustomers()
        {
            cmbCustomers.ItemsSource = db.Customers.ToList();
        }

        void LoadItems()
        {
            allItems = db.Items.ToList();
        }

        void NewInvoice()
        {
            invoiceItems.Clear();

            int last = db.Invoices
                .Select(i => (int?)i.InvoiceNumber)
                .Max() ?? 0;

            txtInvoiceNo.Text = (last + 1).ToString();

            cmbCustomers.SelectedIndex = -1;
            txtTotal.Text = "0";
        }

        private void dgItems_CurrentCellChanged(object sender, EventArgs e)
        {
            dgItems.CommitEdit(DataGridEditingUnit.Row, true);

            foreach (var row in invoiceItems)
            {
                var item = allItems.FirstOrDefault(x => x.ItemId == row.ItemId);
                if (item != null)
                {
                    row.Price = item.Price;
                    row.LineTotal = row.Quantity * row.Price;
                }
            }

            CalculateTotal();
            dgItems.Items.Refresh();
        }

        void CalculateTotal()
        {
            decimal total = invoiceItems.Sum(x => x.LineTotal ?? 0);
            txtTotal.Text = total.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            dgItems.CommitEdit(DataGridEditingUnit.Row, true);

            if (cmbCustomers.SelectedItem == null)
            {
                MessageBox.Show("Customer required");
                return;
            }

            var validItems = invoiceItems
                .Where(x => x.ItemId != 0 && x.Quantity > 0)
                .ToList();

            if (validItems.Count == 0)
            {
                MessageBox.Show("Add at least one item");
                return;
            }

            Customer c = (Customer)cmbCustomers.SelectedItem;

            Invoice inv = new Invoice()
            {
                InvoiceNumber = int.Parse(txtInvoiceNo.Text),
                CustomerId = c.CustomerId,
                Total = decimal.Parse(txtTotal.Text)
            };

            db.Invoices.Add(inv);
            db.SaveChanges();

            foreach (var item in validItems)
            {
                item.InvoiceId = inv.InvoiceId;
                db.InvoiceDetails.Add(item);
            }

            db.SaveChanges();

            MessageBox.Show("Invoice saved successfully");
            NewInvoice();
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            NewInvoice();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            int invNo = int.Parse(txtInvoiceNo.Text);

            var inv = db.Invoices.FirstOrDefault(x => x.InvoiceNumber == invNo);
            if (inv == null) return;

            var details = db.InvoiceDetails.Where(x => x.InvoiceId == inv.InvoiceId);
            db.InvoiceDetails.RemoveRange(details);
            db.Invoices.Remove(inv);

            db.SaveChanges();

            MessageBox.Show("Invoice deleted");
            NewInvoice();
        }
    }
}
