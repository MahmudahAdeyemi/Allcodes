namespace Vegs.CartSession
{
    using Microsoft.AspNetCore.Http;
    using Newtonsoft.Json;
    using Vegs.Models.Entities;

    public static class CartSessionHelper
    {
        private const string CartSessionKey = "Cart";

        public static Cart GetCart(ISession session)
        {
            var cartJson = session.GetString(CartSessionKey);
            if (!string.IsNullOrEmpty(cartJson))
            {
                return JsonConvert.DeserializeObject<Cart>(cartJson);
            }

            return new Cart { CreatedAt = DateTime.UtcNow };
        }

        public static void SaveCart(ISession session, Cart cart)
        {
            cart.UpdatedAt = DateTime.UtcNow;
            var cartJson = JsonConvert.SerializeObject(cart);
            session.SetString(CartSessionKey, cartJson);
        }

        public static void ClearCart(ISession session)
        {
            session.Remove(CartSessionKey);
        }
    }

}
