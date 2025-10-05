using App_service.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_service.Core.Domain_Models
{
    public class Product  : Entity
    {
        public required string Name
        {
            get;
            set;
        }
        public required string Description
        {
            get;
            set;
        }
        public decimal Price
        {
            get;
            set;
        }
        public int Stock
        {
            get;
            set;
        }
        public string? Image
        {
            get;
            set;
        }
    }
}
