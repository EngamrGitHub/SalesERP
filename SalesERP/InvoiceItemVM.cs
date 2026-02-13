using System.ComponentModel;

namespace SalesERP.Models
{
    public class InvoiceItemVM : INotifyPropertyChanged
    {
        private int? itemId;
        private decimal price;
        private int quantity;

        public int? ItemId
        {
            get => itemId;
            set
            {
                itemId = value;
                OnPropertyChanged(nameof(ItemId));
                CalculateTotal();
            }
        }

        public decimal Price
        {
            get => price;
            set
            {
                price = value;
                OnPropertyChanged(nameof(Price));
                CalculateTotal();
            }
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged(nameof(Quantity));
                CalculateTotal();
            }
        }

        public decimal LineTotal { get; private set; }

        void CalculateTotal()
        {
            LineTotal = Price * Quantity;
            OnPropertyChanged(nameof(LineTotal));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
