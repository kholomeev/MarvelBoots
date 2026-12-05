using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp.Constants;
using WindowsFormsApp.Models;

namespace WindowsFormsApp.Services
{
    class ProductManager
    {
        internal static void RecalculateStock()
        {
            // STUD Остатки восстанавливаем - как на начало периода.
            List<ShoesSize> allProductSizes = Program.context.ShoesSize.ToList();

            foreach (ShoesSize ss in allProductSizes)
            {
                // ss.Stock = ss.InitialStock;
            }
            // STUD Выбрать все ПОДТВЕРЖДЕННЫЕ заказы в ОТКРЫТОМ периоде.
            List<Order> confirmedOrders = Program.context.Order.Where(o => o.Status == Constant.Confirmed && o.OrderId > Constant.LastOrderInClosedPeriod).ToList();

            // STUD Внешний цикл: проходим по всем подтвержденным заказам.           
            foreach (Order order in confirmedOrders)
            {
                // STUD Вложенный цикл:  проходим по всем их товарным позициям в заказе.
                foreach (OrderProduct op in order.OrderProduct)
                {
                    // STUD У товарной позиции в заказе есть товар, размер количество. Выбираем из ProductSize запись, где товар и размер совпадающют с товарной позицией в заказе.
                    ShoesSize ps = Program.context.ShoesSize.Where(prs => prs.ProductId == op.IdProduct && prs.Size == op.Size).FirstOrDefault();
                    // STUD Вычитаем количество в заказе из остатков.
                    // ps.Stock -= op.Amount;
                }
            }

            // STUD Сохраняем.
            Program.context.SaveChanges();
        }
    }
}
