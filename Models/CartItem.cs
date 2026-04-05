using System.ComponentModel.DataAnnotations;
using CetBookStore.Models;

namespace CetBookStore.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public virtual Book Book { get; set; } = null!;
    }
}