using System;
using System.Collections.Generic;
using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SiposRaulMihaiLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string ShopName { get; set; }
        public string Adress { get; set; }

        public string ShopDetails => ShopName + " " + Adress;

        [OneToMany]
        public List<ShopList> ShopLists { get; set; }
    }
}
