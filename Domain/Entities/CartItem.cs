//using Domain.Exceptions;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Domain.Entities
//{
//    public  class CartItem
//    {
//        public Guid ProductId { get; set; }

//        public Guid Id { get; set; }

//        public int Quanitity { get; set; }

//        private CartItem() { }

//        public CartItem(Guid productId,int quantity)
//        {
//            if (Quanitity <= 0)
//                throw new DomainException("Quanity must be greater than zero");

//            ProductId = productId;
//            Quanitity = quantity;   
//        }

//        public void IncreaseQuantity(int amount)
//        {
//            Quanitity += amount;
//        }


//    }
//}
