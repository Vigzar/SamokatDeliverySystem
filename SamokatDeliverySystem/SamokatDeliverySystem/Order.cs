using System.Collections.Generic;
using System.Linq;

namespace SamokatDeliverySystem
{
    public class Order
    {
        public List<MenuItem> Items = new List<MenuItem>();
        public decimal TotalPrice => Items.Sum(item => item.Price);
    }
}
