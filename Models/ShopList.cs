using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace IusanIrinaLab7.Models;

    
public class ShopList
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [MaxLength(250), Unique]
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }

    public DateTime Date { get; set; }
}