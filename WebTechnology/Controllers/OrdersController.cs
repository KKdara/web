using Microsoft.AspNetCore.Mvc;
using WebTechnology.Data;
using WebTechnology.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebTechnology.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            try
            {
                // 1. Берём корзину из Session
                var cartJson = HttpContext.Session.GetString("Cart");

                var cartItems = string.IsNullOrEmpty(cartJson)
                    ? new List<CartItem>()
                    : JsonConvert.DeserializeObject<List<CartItem>>(cartJson);

                if (cartItems == null || !cartItems.Any())
                {
                    return RedirectToAction("Index", "Cart");
                }

                // 2. Создаём заказ
                order.CreatedAt = DateTime.Now;
                order.Items = new List<OrderItem>();

                decimal totalPrice = 0;

                // 3. Перенос товаров из корзины в заказ
                foreach (var item in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Price = item.Price,
                        Quantity = item.Quantity
                    };

                    order.Items.Add(orderItem);

                    totalPrice += item.Price * item.Quantity;
                }

                order.TotalPrice = totalPrice;

                // 4. Сохраняем заказ (EF сам сохранит OrderItems при правильной связи)
                _context.Orders.Add(order);
                _context.SaveChanges();

                // 5. Очищаем корзину (Session)
                HttpContext.Session.SetString(
                    "Cart",
                    JsonConvert.SerializeObject(new List<CartItem>())
                );

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.ToString());
                return RedirectToAction("Index", "Cart");
            }
        }
    }
}