using Linq01.Data;
using System.Diagnostics.CodeAnalysis;

namespace Linq01
{
    class EqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            return Sort(x) == Sort(y);
        }

        public int GetHashCode([DisallowNull] string obj)
        {
            return Sort(obj).GetHashCode();
        }

        string Sort(string obj)
        {
            var word = obj.ToCharArray();

            Array.Sort(word);

            return new string(word);
        }
    }

    class CustomComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Restriction Operators

            #region 1. Find all products that are out of stock.
            //var result = ListGenerator.ProductsList.Where(p => p.UnitsInStock == 0);

            //foreach (var Unit in result)
            //{
            //    Console.WriteLine(Unit);
            //}

            #endregion

            #region 2.Find all products that are in stock and cost more than 3.00 per unit.

            //var result = ListGenerator.ProductsList.Where(X => X.UnitsInStock > 0 && X.UnitPrice > 3M);

            //foreach (var unit in result)
            //{
            //    Console.WriteLine(unit);
            //}

            #endregion

            #region 3.Returns digits whose name is shorter than their value.

            //n = six => length = 3
            //i = 6

            //n = zero => 4
            // i = 0 => n > i
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.Where((n, i) => n.Length < i);

            //foreach (var n in result)
            //{
            //	Console.WriteLine(n);
            //}

            #endregion

            #endregion

            #region LINQ - Element Operators

            #region 1.Get first Product out of Stock
            //var result = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0).Take(1);


            //var result01 = ListGenerators.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            #endregion

            #region 2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ListGenerators.ProductList.FirstOrDefault(x => x.UnitPrice > 1000);

            //Console.WriteLine(result);
            #endregion

            #region 3.Retrieve the second number greater than 5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Where(n => n > 5).ElementAt(1);

            //Console.WriteLine(result);

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region 1.Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(i => i % 2 == 1);

            //var result01 = Arr.Where(i => i % 2 == 1).Count();

            //Console.WriteLine(result);


            #endregion

            #region 2.Return a list of customers and how many orders each has.

            //var result = ListGenerators.CustomerList.Select(c => new
            //{
            //	c.CustomerName,
            //	OrderCount = c.Orders.Count()
            //});

            //foreach (var order in result)
            //{
            //	Console.WriteLine(order);
            //}

            #endregion

            #region 3.Return a list of categories and how many products each has

            //var result = ListGenerators.ProductList.Select(x => new
            //{
            //	Category = x.Category,
            //	NumberOfProduct = ListGenerators.ProductList.Count(c => c.Category == x.Category)
            //}).ToHashSet();

            //foreach (var item in result)
            //{
            //	Console.WriteLine(item);
            //}

            #endregion

            #region 4.Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum();

            #endregion

            #region 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english.txt");


            //var result = words.Sum(w => w.Length);

            #endregion

            #region 6.Get the total units in stock for each product category.

            //var result = ListGenerators.ProductList.GroupBy(P => P.Category).Select(x => new
            //{
            //	Category = x.Key,
            //	UnitInStock = x.Sum(y => y.UnitsInStock),
            //});

            //foreach (var item in result)
            //{
            //	Console.WriteLine(item);
            //}

            #endregion

            #region 7.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english.txt");


            //var result = words.Min(x => x.Length);

            #endregion

            #region 8.Get the cheapest price among each category's products

            //var result = ListGenerators.ProductList.GroupBy(P => P.Category).Select(x => new
            //{
            //	Category = x.Key,
            //	UnitPrice = x.Min(y => y.UnitPrice),
            //});

            //foreach (var item in result)
            //{
            //	Console.WriteLine(item);
            //}
            #endregion

            #region 9.Get the products with the cheapest price in each category(Use Let)

            //var result = from p in ListGenerators.ProductList
            //			 group p by p.Category
            //			 into pc
            //			 let cheapest = pc.Where(p => p.UnitPrice == pc.Min(x => x.UnitPrice))
            //			 select cheapest;


            //foreach (var item in result)
            //{
            //	foreach (var i in item)
            //	{
            //		Console.WriteLine($"Category {i.Category} , UnitPrice {i.UnitPrice} , ProductName {i.ProductName}");
            //	}
            //}


            #endregion

            #region 10.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english.txt");


            //var result = words.MAX(x => x.Length);
            #endregion

            #region 11.Get the most expensive price among each category's products.

            #region Method Syntax
            //var result = ListGenerators.ProductList.GroupBy(p => p.Category).Select(x => new
            //{
            //	Category = x.Key,
            //	UnitPrice = x.Max(C => C.UnitPrice)
            //}); 
            #endregion


            #region Query Syntax
            //var result = from p in ListGenerators.ProductList
            //			 group p by p.Category
            //	 into pc
            //			 let expensive = pc.Where(p => p.UnitPrice == pc.Max(p => p.UnitPrice))
            //			 select expensive; 
            #endregion


            #endregion

            #region 13.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).


            //var words = File.ReadAllLines("dictionary_english.txt");


            //var result = words.Average(x => x.Length);
            #endregion

            #region 14.Get the average price of each category's products.

            //var result = ListGenerators.ProductList.GroupBy(c => c.Category).Select(x => new
            //{
            //	x.Key,
            //	avgprice = x.Average(i => i.UnitPrice)
            //});

            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region 1.Sort a list of products by name

            //var result = ListGenerators.ProductList.OrderBy(x => x.ProductName);

            #endregion

            #region 2.Uses a custom comparer to do a case-insensitive sort of the words in an array.

            //string[] wordss = { "APPLE", "apple", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };


            //var result = wordss.OrderBy(x => x, new CustomComparer());

            //foreach (var word in result)
            //{
            //	Console.WriteLine(word);
            //}



            #endregion

            #region 3.Sort a list of products by units in stock from highest to lowest.

            //var result = ListGenerators.ProductList.OrderByDescending(p => p.UnitsInStock);

            #endregion

            #region 4.Sort a list of digits, first by length of their name, then alphabetically by the name itself.

            //string[] Digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Digits.OrderBy(x => x.Length).ThenBy(x => x);


            //foreach (var digit in result)
            //{
            //	Console.WriteLine(digit);
            //}


            #endregion

            #region 5.Sort first by-word length, then by a case-insensitive sort of the words in an array.

            //string[] wordss = { "APPLE", "apple", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = wordss.OrderBy(x => x.Length).ThenBy(x => x,new CustomComparer());

            #endregion

            #region 6.Sort a list of products, first by category, then by unit price, from highest to lowest.

            //var result = ListGenerators.ProductList.OrderByDescending(x => x.Category).ThenByDescending(X => X.UnitPrice);

            #endregion

            #region 7.Sort first by-word length, then by a case-insensitive descending sort of the words in an array.


            //string[] wordss = { "APPLE", "apple", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = wordss.OrderByDescending(x => x.Length).ThenByDescending(x => x, new CustomComparer());


            #endregion

            #region 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };


            //var result = Arr.Where(w => w[1] == 'i').Reverse();

            //foreach (var item in result)
            //{
            //	Console.WriteLine(item);
            //}

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region 1.Return a sequence of just the names of a list of products.

            //var result = ListGenerators.ProductList.Select(p => p.ProductName);

            //foreach (var p in result)
            //{
            //	Console.WriteLine(p);
            //}


            #endregion

            #region 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] wordss = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = wordss.Select(x => new
            //{
            //	Uppercase = x.ToUpper(),
            //	LowerCase = x.ToLower(),
            //});

            //foreach (var item in result)
            //{
            //	Console.WriteLine(item);
            //}

            #endregion

            #region 3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ListGenerators.ProductList.Select(p => new
            //{
            //	p.ProductName,
            //	p.UnitsInStock,
            //	Price = p.UnitPrice,
            //});

            #endregion

            #region 4.Determine if the value of int in an array match their position in the array.

            //Result
            //Number: In - place ?
            //5 : False
            //4: False
            //1: False
            //3: True
            //9: False
            //8: False
            //6: True
            //7: True
            //2: False
            //0: False


            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((n, i) => new
            //{
            //	Number = n,
            //	x = i == n ? "true" : "false",
            //});

            //foreach (var i in result)
            //{
            //	Console.WriteLine(i);
            //}

            #endregion

            #region 5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.

            //Result:
            //Pairs where a < b:
            //0 is less than 1
            //0 is less than 3
            //0 is less than 5
            //0 is less than 7
            //0 is less than 8
            //2 is less than 3
            //2 is less than 5
            //2 is less than 7
            //2 is less than 8
            //4 is less than 5
            //4 is less than 7
            //4 is less than 8
            //5 is less than 7
            //5 is less than 8
            //6 is less than 7
            //6 is less than 8


            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };


            //var result = from a in numbersA
            //			 from b in numbersB
            //			 where a < b
            //			 select new {NumberA = a, NumberB = b};

            //foreach (var x in result)
            //{
            //	Console.WriteLine(x);
            //}

            #endregion

            #region 6.Select all orders where the order total is less than 500.00.

            //var result = ListGenerators.CustomerList.SelectMany(o => o.Orders).Where(x => x.Total < 500);

            //foreach (var order in result)
            //{
            //	Console.WriteLine(order);
            //}

            #endregion

            #region 7.Select all orders where the order was made in 1998 or later.

            //var result = ListGenerators.CustomerList.SelectMany(O => O.Orders).Where(X => X.OrderDate.Year >= 1998);
            #endregion

            #endregion


        }
    }
}
  
