using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SalesERP.Models;

namespace SalesERP
{
    public class InvoiceItemVM : INotifyPropertyChanged
    {
        private int _itemId;
        public List<Item> AllItems { get; set; }

        public int ItemId
        {
            get => _itemId;
            set
            {
                if (_itemId == value) return;
                _itemId = value;
                OnPropertyChanged();

                Item = AllItems.FirstOrDefault(i => i.ItemId == _itemId);
            }
        }

        private Item _item;
        public Item Item
        {
            get => _item;
            set
            {
                _item = value;

                if (_item != null)
                    Price = _item.Price;

                OnPropertyChanged();
                OnPropertyChanged(nameof(ItemName));
            }
        }

        public string ItemName => Item?.ItemName ?? "";

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set
            {
                _price = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        public decimal LineTotal => Price * Quantity;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
