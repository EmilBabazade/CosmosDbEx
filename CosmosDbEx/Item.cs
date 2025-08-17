using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CosmosDbEx;
public class Item
{
    public string category { get; set; }
    public string id { get; set; }

    public override string ToString()
    {
        return $"\tCategory: {category}\tName: {id}";
    }
}
