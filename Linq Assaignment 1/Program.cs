namespace Linq_Assaignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1-q13
            //q1
            var seafoodProducts = ProductList
    .Where(p => p.Category == "Seafood");

            foreach (var p in seafoodProducts)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
             
            ///////////////////////////////////////////////////////////////////////
            //q2
            var productNames = ProductList
    .Select(p => p.ProductName);

            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }

            /////////////////////////////////////////////////////////////////////////
            //q3
            var sortedProducts = ProductList
    .OrderBy(p => p.UnitPrice);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }

            /////////////////////////////////////////////////////////////////////////
            //q4
            var productsInRange = ProductList
    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in productsInRange)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }

            //////////////////////////////////////////////////////////////////////////
          
            //q5
            var availableCondiments = ProductList
    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in availableCondiments)
            {
                Console.WriteLine(p.ProductName);
            }

            ///////////////////////////////////////////////////////////////////
            //q6
            var result = ProductList
    .Select(p => new
    {
        Name = p.ProductName,
        Price = p.UnitPrice,
        StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
    });

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
            }

            //////////////////////////////////////////////////////////////////
            //q7
            var indexedProducts = ProductList
    .Select((p, index) => new
    {
        Index = index + 1,
        Name = p.ProductName
    });

            foreach (var item in indexedProducts)
            {
                Console.WriteLine($"{item.Index}. {item.Name}");
            }

            /////////////////////////////////////////////////////////////////////
            //q8
            var sorted = ProductList
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sorted)
            {
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            }

            //////////////////////////////////////////////////////////////////////
            //q9
            var beverages = ProductList
    .Where(p => p.Category == "Beverages")
    .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beverages)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            }

            /////////////////////////////////////////////////////////////////////
            //q10
            var orders = from c in Customers
                         from o in c.Orders
                         where o.OrderDate.Year >= 1997
                         select new
                         {
                             c.CustomerID,
                             o.OrderDate
                         };

            foreach (var o in orders)
            {
                Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");
            }

            ////////////////////////////////////////////////////////////////////
            //q11
            var result2 = ProductList
    .Select((p, index) => new
    {
        Position = index + 1,
        p.ProductName
    });

            foreach (var item in result2)
            {
                Console.WriteLine($"{item.Position} - {item.ProductName}");
            }

            ////////////////////////////////////////////////////////////////////////
            //q12
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }

            /////////////////////////////////////////////////////////////////////////
            //q13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result3 = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var d in result3)
            {
                Console.WriteLine(d);
            }
            #endregion

        }
    }
}
