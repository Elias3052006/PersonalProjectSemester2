using System.Text.Json;
using LogicLayer.Domain;
using LogicLayer.Request;
using LogicLayer.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ViewLayer.Models;

namespace ViewLayer.Controllers
{
    public class CartController : Controller
    {
        private const string CartKey = "Cart";

        private readonly CartService _cartService;
        private readonly OrderService _orderService;

        public CartController(CartService cartService, OrderService orderService)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<CartItem> cart = GetCart();
            List<OrderLine> lines = _cartService.GetLines(cart);

            if (lines.Count != cart.Count)
            {
                List<CartItem> cleanedCart = new List<CartItem>();

                foreach (OrderLine line in lines)
                {
                    CartItem item = new CartItem();
                    item.ProductId = line.Product.ProductId;
                    item.Quantity = line.Quantity;
                    cleanedCart.Add(item);
                }

                SaveCart(cleanedCart);
            }

            CartViewModel model = new CartViewModel();

            foreach (OrderLine line in lines)
            {
                CartLineViewModel lineModel = new CartLineViewModel();
                lineModel.ProductId = line.Product.ProductId;
                lineModel.Title = line.Product.Title;
                lineModel.PhotoUrl = line.Product.Photos[0].URL;
                lineModel.UnitPrice = line.UnitPrice;
                lineModel.Quantity = line.Quantity;
                lineModel.LineTotal = line.LineTotal;
                model.Lines.Add(lineModel);
            }

            model.Total = _cartService.GetCartTotal(lines);

            if (TempData["Error"] != null)
            {
                model.ErrorMessage = TempData["Error"].ToString();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AddToCartViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Quantity must be between 1 and 100";
                return RedirectToAction("Index");
            }

            List<CartItem> cart = GetCart();

            try
            {
                _cartService.AddItem(cart, model.ProductId, model.Quantity);
                SaveCart(cart);
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (KeyNotFoundException)
            {
                TempData["Error"] = "This product does not exist";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            List<CartItem> cart = GetCart();

            _cartService.RemoveItem(cart, productId);
            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
            }

            int userId = HttpContext.Session.GetInt32("UserId").Value;

            List<CartItem> cart = GetCart();
            List<OrderItemRequest> items = new List<OrderItemRequest>();

            foreach (CartItem item in cart)
            {
                OrderItemRequest orderItem = new OrderItemRequest(item.ProductId, item.Quantity);
                items.Add(orderItem);
            }

            try
            {
                CreateOrderRequest request = new CreateOrderRequest(userId, items);
                _orderService.CreateOrder(request);

                HttpContext.Session.Remove(CartKey);
                return RedirectToAction("Confirmation");
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException)
            {
                TempData["Error"] = "One of the products no longer exists";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Confirmation()
        {
            return View();
        }

        private List<CartItem> GetCart()
        {
            string json = HttpContext.Session.GetString(CartKey);

            if (string.IsNullOrEmpty(json))
            {
                return new List<CartItem>();
            }

            List<CartItem> cart = JsonSerializer.Deserialize<List<CartItem>>(json);

            if (cart == null)
            {
                return new List<CartItem>();
            }

            return cart;
        }

        private void SaveCart(List<CartItem> cart)
        {
            string json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartKey, json);
        }
    }
}