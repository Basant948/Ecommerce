namespace Ecomm.Data.Services
{
    public class OrderHelper
    {
        public static decimal ShippingFee { get; } = 5;
        public static Dictionary<string, string> PaymentMethods { get; } = new()
        {
            {"Cash", "cash on Delivery" },
            {"Paypal", "paypa;" },
            {"Credit card" ,"Credit card" }
        };
        public static List<string> PaymentStatuses { get; } = new()
        {
            "Pending","Accepted","Canceled","Shipped","Delivered","Returned"

        };
        public static List<string> OrderStatuses { get; } = new()
        {
            "Created","Accepted","Canceled" ,"Shipped","Delivered","Returned"

        };

        public static Dictionary<int,int> GetProductDictionary (string productIdentifiers)
        {
            var productDictionary = new Dictionary<int, int>();
            if (productIdentifiers.Length >0)
            {
                string[] productIdArray = productIdentifiers.Split('-');
                foreach(var productId in productIdArray)
                {
                    try
                    {
                        int id = int.Parse(productId);
                        if(productDictionary.ContainsKey(id))
                        {
                            productDictionary[id] += 1;
                        }
                        else
                        {
                            productDictionary.Add(id, 1);
                        }
                    }
                    catch (Exception) { }
                }
            }
            return productDictionary;
        }
    }
}
