using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp.Constants;
using WindowsFormsApp.Models;
using WindowsFormsApp.Services;
using WindowsFormsApp.UserControls;

namespace WindowsFormsApp.Forms
{
    public partial class OrderDetailForm : ParentForm
    {
        private Order _order;
        public OrderDetailForm()
        {
            InitializeComponent();
        }

        private void OrderDetailForm_Load(object sender, EventArgs e)
        {
            ShowInfo();
            SelectData();
            ShowConfirmIcon();
            ShowDeleteIcon();
            SetTitle($"Заказ {EntityId}");
            ShowOrderProduct();
            HighlightClosedPeriod();
            ShowEditIcon();
        }

        private void ShowEditIcon()
        {
            pictureBox2.Visible = OrderManager.CanEdit(_order);
        }

        private void HighlightClosedPeriod()
        {
            if (_order.OrderId <= Constant.LastOrderInClosedPeriod)
            {
                BackColor = Color.LightGray;
            }
        }
        private void ShowOrderProduct()
        {
            foreach (OrderProduct op in _order.OrderProduct)
            {
                flowLayoutPanel.Controls.Add(new OrderProductUserControl(op));
            }
        }

        private void ShowDeleteIcon()
        {
            deletePictureBox.Visible = OrderManager.CanDelete(_order);
        }

        private void ShowConfirmIcon()
        {
            confirmPictureBox.Visible = OrderManager.CanEditAndConfirmCart(_order);
        }
        
        private void ShowInfo()
        {
            _order = Program.context.Order.Find(EntityId);
        }

        private void SelectData()
        {
            clientLabel.Text = $"Клиент: {_order.User}";
            dateLabel.Text = $"Дата: {_order.OrderDate}";
            statusLabel.Text = $"Статус: {_order.Status}";
            grandTotalLabel.Text = $"Итого по заказу:\n{_order.GrandTotal()} руб.";

        }

        private void deletePictureBox_Click(object sender, EventArgs e)
        {
            // STUD Удалить заказ.
            OrderManager.DeleteOrder(_order);

            // STUD Пересчитать итоги.
            ProductManager.RecalculateStock();

            // STUD Переадресация без сохранения истории.
            FormManager.NavigateTo(new ProductListForm(), this, false);
        }

        private void confirmPictureBox_Click(object sender, EventArgs e)
        {
            // STUD Подтвердить заказ.
            OrderManager.UpdateOrder(_order, DateTime.Now, Constant.Confirmed);

            // STUD Пересчитать итоги.
            ProductManager.RecalculateStock();

            // STUD Переадресация.
            FormManager.NavigateTo(new ProductListForm(), this);
        }
    }
}
