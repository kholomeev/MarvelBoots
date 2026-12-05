using System;
using System.ComponentModel.DataAnnotations;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.Services
{
    internal class OrderValidator
    {
        internal static void NotEmpty(Order order)
        {
            bool orderProductExist = order.OrderProduct.Count > 0;

            if (!orderProductExist)
            {
                throw new ValidationException("Нельзя подтвердить заказ без товарных позиций.");
            }
        }
    }
}