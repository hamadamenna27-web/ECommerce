
#region Models

namespace ECommerce.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }


    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set;
    }
        public decimal Price { get; set;
        }
    }

}
#endregion
