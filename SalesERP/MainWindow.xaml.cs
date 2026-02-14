using Microsoft.EntityFrameworkCore;
using SalesERP;
using SalesERP.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ERPDesktop
{
    public partial class MainWindow : Window
    {
        public int? InvoiceToLoad { get; set; }
        public int? CurrentInvoiceId = null;

        ERPContext db = new ERPContext();

        public ObservableCollection<InvoiceItemVM> InvoiceItems { get; set; }
            = new ObservableCollection<InvoiceItemVM>();

        public List<Item> AllItems { get; set; }


        public MainWindow() : this(null)
        {
        }

        public MainWindow(int? invoiceNo = null)
        {
            InitializeComponent();

            InvoiceToLoad = invoiceNo;

            DataContext = this;
            dgItems.ItemsSource = InvoiceItems;

            LoadCustomers();
            LoadItems();

            if (InvoiceToLoad == null)
                NewInvoice();
            else
                LoadInvoice(InvoiceToLoad.Value);
        }

private void BtnFind_Click(object sender, RoutedEventArgs e)
    {
        InvoiceListWindow win = new InvoiceListWindow();
        if (win.ShowDialog() == true)
        {
            LoadInvoice(win.SelectedInvoiceNumber.Value);
        }
    }

    public void LoadInvoice(int invoiceNumber)
        {
            var inv = db.Invoices
        .Include(i => i.Customer)
        .FirstOrDefault(x => x.InvoiceNumber == invoiceNumber);

            if (inv == null)
            {
                MessageBox.Show("Invoice not found");
                return;
            }
            CurrentInvoiceId = inv.InvoiceId;

            txtInvoiceNo.Text = inv.InvoiceNumber.ToString();
            cmbCustomers.SelectedValue = inv.CustomerId;

            InvoiceItems.Clear();

            var details = db.InvoiceDetails
                .Where(x => x.InvoiceId == inv.InvoiceId)
                .ToList();

            foreach (var d in details)
            {
                InvoiceItemVM row = new InvoiceItemVM();

                row.AllItems = AllItems;
                row.ItemId = d.ItemId;   
                row.Quantity = d.Quantity;
                row.Price = d.Price;

                row.PropertyChanged += Row_PropertyChanged;

                InvoiceItems.Add(row);
            }

            CalculateTotal();
        }
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(null); 
            main.Show();
        }
        void LoadCustomers()
        {
            cmbCustomers.ItemsSource = db.Customers.ToList();
        }

        void LoadItems()
        {
            AllItems = db.Items.ToList();
        }

        void NewInvoice()
        {
            InvoiceItems.Clear();
            var row = new InvoiceItemVM();
            row.AllItems = AllItems;
            row.PropertyChanged += Row_PropertyChanged;

            InvoiceItems.Add(row);

            int last = db.Invoices
                .Select(i => (int?)i.InvoiceNumber)
                .Max() ?? 0;

            txtInvoiceNo.Text = (last + 1).ToString();

            cmbCustomers.SelectedIndex = -1;
            txtTotal.Text = "0.00";
        }

        void CalculateTotal()
        {
            decimal total = InvoiceItems.Sum(x => x.LineTotal);
            txtTotal.Text = total.ToString("0.00");
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCustomers.SelectedItem == null)
            {
                MessageBox.Show("Customer required");
                return;
            }

            var validItems = InvoiceItems
                .Where(x => x.ItemId != 0 && x.Quantity > 0)
                .ToList();

            if (validItems.Count == 0)
            {
                MessageBox.Show("Add at least one item");
                return;
            }

            Customer c = (Customer)cmbCustomers.SelectedItem;

            Invoice inv;

            if (CurrentInvoiceId == null)
            {
                inv = new Invoice();
                db.Invoices.Add(inv);
            }
            else
            {
                inv = db.Invoices.First(x => x.InvoiceId == CurrentInvoiceId);
            }

            inv.InvoiceNumber = int.Parse(txtInvoiceNo.Text);
            inv.CustomerId = c.CustomerId;
            inv.Total = decimal.Parse(txtTotal.Text);

            db.SaveChanges();


            if (CurrentInvoiceId != null)
            {
                var oldDetails = db.InvoiceDetails
                    .Where(x => x.InvoiceId == inv.InvoiceId);

                db.InvoiceDetails.RemoveRange(oldDetails);
                db.SaveChanges();
            }

            foreach (var vm in validItems)
            {
                InvoiceDetail d = new InvoiceDetail();
                d.InvoiceId = inv.InvoiceId;
                d.ItemId = vm.ItemId;
                d.Quantity = vm.Quantity;
                d.Price = vm.Price;
                d.LineTotal = vm.LineTotal;

                db.InvoiceDetails.Add(d);
            }

            db.SaveChanges();

            MessageBox.Show("Saved Successfully");

            NewInvoice();
        }
        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            NewInvoice();
        }

        
        private void Row_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "LineTotal" || e.PropertyName == "Quantity" || e.PropertyName == "Price")
            {
                CalculateTotal();
            }
        }

        private void dgItems_InitializingNewItem(object sender, System.Windows.Controls.InitializingNewItemEventArgs e)
        {
            InvoiceItemVM row = e.NewItem as InvoiceItemVM;

            row.AllItems = AllItems;

            row.PropertyChanged += Row_PropertyChanged;
        }
       
    }
}
