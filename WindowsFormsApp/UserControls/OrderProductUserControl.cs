using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.UserControls
{
    public partial class OrderProductUserControl : UserControl
    {
        private OrderProduct _orderProduct;
        public OrderProductUserControl(OrderProduct orderProduct)
        {
            InitializeComponent();
            _orderProduct = orderProduct;
            ShowInfo();
        }

        private void ShowInfo()
        {
            manufacturerLabel.Text = $"{_orderProduct.Product.Manufacturer.ManufacturerName}";
            categoryLabel.Text = $"Категория: {_orderProduct.Product.ShoesType}";
            stockLabel.Text = $"Количество: {_orderProduct.Product.GetStock()} шт.";
            totalLabel.Text = $"Цена:\n {_orderProduct.Product.GetPrice()} руб.";
            idLabel.Text = $"Id: {_orderProduct.Product.ProductId}";
            photoPictureBox.Image = _orderProduct.Product.GetImage();
        }
    }
}
