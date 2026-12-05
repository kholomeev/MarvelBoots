using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Forms;
using WindowsFormsApp.Models;
using WindowsFormsApp.Services;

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
            sizeLabel.Text = $"Категория: {_orderProduct.Size}";
            stockLabel.Text = $"Количество: {_orderProduct.Product.GetStock()} шт.";
            totalLabel.Text = $"Цена:\n {_orderProduct.Product.GetPrice()} руб.";
            idLabel.Text = $"Id: {_orderProduct.Product.ProductId}";
            photoPictureBox.Image = _orderProduct.Product.GetImage();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // STUD Удалить товарную позицию.
            OrderManager.DeleteOrderProduct(_orderProduct);

            // STUD Перейти на форму заказа.
            OrderDetailForm whereTo = (OrderDetailForm)this.Parent.Parent.Parent.Parent;
            OrderDetailForm currentForm = new OrderDetailForm();
            whereTo.EntityId = currentForm.EntityId;
            FormManager.NavigateTo(whereTo, currentForm, false);
        }
    }
}
