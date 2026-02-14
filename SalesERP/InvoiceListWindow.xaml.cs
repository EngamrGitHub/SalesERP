using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ERPDesktop;
using System.Linq;
using SalesERP.Models;
using Microsoft.EntityFrameworkCore;

namespace SalesERP
{
    /// <summary>
    /// Interaction logic for InvoiceListWindow.xaml
    /// </summary>
    public partial class InvoiceListWindow : Window
    {
        ERPContext db = new ERPContext();

        public int? SelectedInvoiceNumber { get; set; }

        public InvoiceListWindow()
        {
            InitializeComponent();
            LoadInvoices();
        }


        void LoadInvoices()
        {
            dgInvoices.ItemsSource = db.Invoices
                               .Include(i => i.Customer)
                               .ToList();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var inv = dgInvoices.SelectedItem as Invoice;

            if (inv == null)
            {
                MessageBox.Show("Select invoice first");
                return;
            }

            SelectedInvoiceNumber = inv.InvoiceNumber;
            DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var inv = dgInvoices.SelectedItem as Invoice;

            if (inv == null)
                return;

            var details = db.InvoiceDetails.Where(x => x.InvoiceId == inv.InvoiceId).ToList();
            db.InvoiceDetails.RemoveRange(details);

            db.Invoices.Remove(inv);
            db.SaveChanges();

            LoadInvoices();
        }


    }
}

