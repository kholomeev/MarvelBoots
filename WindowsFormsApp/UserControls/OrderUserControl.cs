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
using WindowsFormsApp.Forms;
using WindowsFormsApp.Models;
using WindowsFormsApp.Services;

namespace WindowsFormsApp.UserControls
{
    public partial class OrderUserControl : UserControl
    {
        private Order _order;
        public OrderUserControl(Order order)
        {
            _order = order;
            InitializeComponent();
            ShowInfo();
            HighlightUnconfirmed();
            HighlightClosedPeriod();
        }

        private void HighlightClosedPeriod()
        {
            if (_order.OrderId <= Constant.LastOrderInClosedPeriod)
            {
                BackColor = Color.LightGray;
            }
        }

        private void HighlightUnconfirmed()
        {
            if (_order.Status == Constant.Cart)
            {
                this.BackColor = ColorTranslator.FromHtml(Constant.LightRed);
            }
        }

        private void ShowInfo()
        {
            idLabel.Text = $"Id: {_order.OrderId}";
            dateLabel.Text = $"Дата: {_order.OrderDate}";
            clientLabel.Text = $"Клиент: {_order.User}";
            statusLabel.Text = $"Статус: {_order.Status}";
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            OrderListForm currentForm = (OrderListForm)this.Parent.Parent.Parent.Parent;

            OrderDetailForm whereTo = new OrderDetailForm();
            whereTo.EntityId = _order.OrderId;

            FormManager.NavigateTo(whereTo, currentForm);
        }
    }
}
