using L2O___D09;
using System;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using static L2O___D09.ListGenerators;
using static System.Net.Mime.MediaTypeNames;

//1. Find all products that are out of stock.
var res = ProductList.Where(p => p.UnitsInStock == 0);
foreach (var product in res)
{
    Console.WriteLine(product);
}

//2- 2. Find all products that are in stock and cost more than 3.00 per unit.
Console.WriteLine("======2=======");
var res2 = ProductList.Where(p =>p.UnitsInStock>0 && (float) p.UnitPrice >= 3.00);
foreach (var product in res2)
{
    Console.WriteLine(product);
}

//3- 3. Returns digits whose name is shorter than their value.
Console.WriteLine("======3=======");
string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var res3 = Arr.Where((name, index) => name.Length < index);
foreach (var product in res3){
    Console.WriteLine(product); 
}

//2-1 1. Get first Product out of Stock 
Console.WriteLine("======2-1=======");
var res21 = ProductList.Where(p => p.UnitsInStock == 0).Take(1);
foreach (var product in res21)
{
    Console.WriteLine(product);
}

//2-2 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
Console.WriteLine("======2-2=======");
var res22 = (from p in ProductList where p.UnitPrice > 1000 select p)
    .FirstOrDefault();
if (res22 != null)
{
    Console.WriteLine(res22);
}
else
{
    Console.WriteLine("No product found with price > 1000");
}

//2-3 3. Retrieve the second number greater than 5 
Console.WriteLine("======2-3=======");
int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res23 = Arr1.Where(p => p > 5).Skip(1).FirstOrDefault();
Console.WriteLine(res23);

//3-1 1. Find the unique Category names from Product List
Console.WriteLine("======3-1=======");
var res31 = ProductList.Select(p => p.Category).Distinct();
foreach (var product in res31)
{
    Console.WriteLine(product);
}

//3-2 2. Produce a Sequence containing the unique first letter from both product and customer names.
Console.WriteLine("======3-2=======");
var res32 = ProductList.Select(p => p.ProductName[0])
    .Union(CustomerList.Select(c => c.CompanyName[0])).Distinct();
foreach (var product in res32)
{
    Console.WriteLine(product);
}

//3-3 3. Create one sequence that contains the common first letter from both product and customer names.
Console.WriteLine("======3-3=======");
var res33 = ProductList.Select(p => p.ProductName[0])
    .Intersect(CustomerList.Select(p => p.CompanyName[0]));
foreach (var product in res33)
{
    Console.WriteLine(product);
}

//3-4 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
Console.WriteLine("======3-4=======");
var res34 = ProductList.Select(p => p.ProductName[0])
    .Except(CustomerList.Select(p => p.CompanyName[0])).Distinct();
foreach(var product in res34)
{
    Console.WriteLine(product);
}

//3-5 5. Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates
Console.WriteLine("======3-5=======");
var res35 = ProductList.Select(p => p.ProductName.Length >= 3
           ? p.ProductName.Substring(p.ProductName.Length - 3)
           : p.ProductName)
           .Concat(CustomerList.Select(c => c.CompanyName.Length >= 3
           ? c.CompanyName.Substring(c.CompanyName.Length - 3)
           : c.CompanyName));
foreach(var product in res35)
{
    Console.WriteLine(product);
}

//4-1 1. Uses Count to get the number of odd numbers in the array
Console.WriteLine("======4-1=======");
int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res41 = Arr3.Count(n => n % 2 !=0);
Console.WriteLine(res41);

//4-2 2. Return a list of customers and how many orders each has.
Console.WriteLine("======4-2=======");
var res42 = CustomerList.Select(p => new {p.CustomerID , p.CompanyName , OrdersCount = p.Orders?.Length ?? 0 } );
foreach(var customer in res42)
{
    Console.WriteLine($"{customer.CustomerID},{customer.CompanyName}");
}

//4-3 3. Return a list of categories and how many products each has
Console.WriteLine("======4-3=======");
var res43 = ProductList.GroupBy(p => p.Category).Select(p => new
{
    Category = p.Key,
    ProductCount = p.Count()
});
foreach(var i in res43)
{
    Console.WriteLine($"{i.Category} - {i.ProductCount}");
}

//4-4 4. Get the total of the numbers in an array.
Console.WriteLine("=====4-4=======");
int[] Arr5 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res44 = (from n in Arr5 select n).Sum();
Console.WriteLine(res44);

//4-5 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
Console.WriteLine("=====4-5=======");
string[] word =File.ReadAllLines("dictionary_english.txt");
var res45 = word.Sum(w => w.Length);
Console.WriteLine(res45);

//4-6 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
Console.WriteLine("=====4-6=======");
var res46 = ProductList.GroupBy(p => p.Category)
    .Select(g => new { category = g.Key, total =g.Sum(p => p.UnitsInStock)});
foreach(var i in res46)
{
    Console.WriteLine(i);
}

//4-7 7. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
Console.WriteLine("=====4-7=======");
string[] word1 = File.ReadAllLines("dictionary_english.txt");
var res47 = word1.Min(w => w.Length);
Console.WriteLine(res47);

//4-8 8. Get the cheapest price among each category's products
Console.WriteLine("=====4-8=======");
var res48 = ProductList.GroupBy(p => p.Category)
    .Select(p => new { catagory = p.Key, price = p.Min(p => p.UnitPrice) });
foreach(var i in res48)
{
    Console.WriteLine(res48);
}

//4-9 9. Get the products with the cheapest price in each category (Use Let)
var res49 =
    from p in ProductList
    group p by p.Category into g
    let minPrice = g.Min(x => x.UnitPrice)
    from p2 in g
    where p2.UnitPrice == minPrice
    select new
    {
        Category = g.Key,
        ProductName = p2.ProductName,
        Price = p2.UnitPrice
    };

foreach (var item in res49)
{
    Console.WriteLine($"Category: {item.Category} - {item.ProductName} (${item.Price})");
}


//4-10 10. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
Console.WriteLine("=====4-10=======");
string[] word3 = File.ReadAllLines("dictionary_english.txt ");
var res10= word3.Max(w => w.Length);
Console.WriteLine(res10);

//4-11 11. Get the most expensive price among each category's products.
Console.WriteLine("=====4-11=======");
var res11=ProductList.GroupBy(p => p.Category)
    .Select(p => new {category=p.Key,price=p.Max(p => p.UnitPrice) });

//4-12 12. Get the products with the most expensive price in each category.
Console.WriteLine("=====4-12=======");
var res12 = ProductList.GroupBy(p => p.Category)
    .SelectMany(x => x.Where(p => p.UnitPrice == x.Max(y => y.UnitPrice))
    .Select(p => new { category = x.Key, price = p.UnitPrice, product = p.ProductName }));

//4-13 13. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
Console.WriteLine("=====4-13=======");
string[] word4 = File.ReadAllLines("dictionary_english.txt");
var res13=word4.Average(w => w.Length);
Console.WriteLine(res13);

//4-14 14. Get the average price of each category's products.
Console.WriteLine("=====4-14=======");
var res14=ProductList.GroupBy(p => p.Category)
    .Select(p=> new {category=p.Key , price=p.Average(x=>x.UnitPrice) });
Console.WriteLine(res14);

//5-1 1. Sort a list of products by name
Console.WriteLine("=====5-1=======");
var res51 = ProductList.OrderBy(p => p.ProductName);
foreach(var item in res51)
{
    Console.WriteLine(item);
}

//5-2 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
Console.WriteLine("=====5-2=======");
string[] Arr6 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
Array.Sort(Arr6,StringComparer.OrdinalIgnoreCase);
foreach(var item in Arr6)
{
    Console.WriteLine(item);
}

//5-3 3. Sort a list of products by units in stock from highest to lowest.
Console.WriteLine("=====5-3=======");
var res53=ProductList.OrderByDescending(p => p.UnitsInStock);
foreach( var item in res53)
{
    Console.WriteLine(item);
}

//5-4 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
string[] Arr7 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var res54 = Arr7.OrderBy(d => d.Length).ThenBy(d => d);
foreach(var item in Arr7)
{
    Console.WriteLine(item);
}

//5-5 5. Sort first by word length and then by a case-insensitive sort of the words in an array.
string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
var res55 = words.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
foreach(var item in res55)
{
    Console.WriteLine(item);
}

//5-6 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
var res56 = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
foreach (var i in res56) {
    Console.WriteLine(i);
}

//5-7 7. Sort first by word length and then by a case-insensitive descending sort of the words in an array.
string[] Arr8 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
var res57=Arr8.OrderBy(a=>a.Length).ThenByDescending(a => a, StringComparer.OrdinalIgnoreCase);
foreach(var item in Arr8)
{
    Console.WriteLine(item);
}

//5-8 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
string[] Arr9 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var res58 = Arr9.Where(w => w[1] == 'i').Reverse();
foreach(var item in Arr9)
{
    Console.WriteLine(item);
}

//6-1 1. Get the first 3 orders from customers in Washington
var res61 = (from c in CustomerList
             where c.City == "Washington"
             from o in c.Orders
             select o).Take(3);
foreach (var item in res61)
{
    Console.WriteLine(item);
}

//6-2 2. Get all but the first 2 orders from customers in Washington.
var res62 = (from c in CustomerList
             where c.City == "Washington"
             from o in c.Orders
             select o).Skip(2);
foreach (var item in res62)
{
    Console.WriteLine(item);
}

//6-3 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res63 = numbers.SkipWhile((n,i)=>n<i);
foreach (var item in res63)
{
    Console.WriteLine(item);
}

//6-4 4. Get the elements of the array starting from the first element divisible by 3.
int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res64 = numbers1.SkipWhile(n => n % 3 != 0);
foreach (var item in res64)
{
    Console.WriteLine(item);
}

//6-5 5. Get the elements of the array starting from the first element less than its position.
int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res65 = numbers2.SkipWhile((n, i) => n >= i);
foreach (var item in res65)
{
    Console.WriteLine(item);
}

//7-1 1.Return a sequence of just the names of a list of products.
var res71 = ProductList.Select(p => p.ProductName);
foreach (var item in res71)
{
    Console.WriteLine(item);
}

//7-2 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
string[] words3 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
var res72 = word3.Select(w => new
{
    Upper = w.ToUpper(),
    Lower = w.ToLower(),
});

foreach (var i in res72) {
    Console.WriteLine($"Upper: {i.Upper}, Lower: {i.Lower}");
}

//7-3 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
var res73 = ProductList.Select(p => new
{
    p.ProductID,
    p.ProductName,
    Price = p.UnitPrice
});
foreach (var item in res73)
{
    Console.WriteLine(item);
}

//7-4 4. Determine if the value of ints in an array match their position in the array.
int[] Arr4 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var res74 = Arr4.Select((n, i) => new { num = n, tru = n == i });
Console.WriteLine("Result");
Console.WriteLine("Number: In-place?");
foreach (var item in res74)
{
    Console.WriteLine($"{item.num}: {item.tru}");
}

//7-5 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
int[] numbersB = { 1, 3, 5, 7, 8 };
var res75 = from a in numbersA
            from b in numbersB
            where a < b select new { A = a, B = b };
Console.WriteLine("Pairs where a < b:");
foreach (var i in res75)
{
    Console.WriteLine($"{i.A} is less than {i.B}");
}

//7-6 6. Select all orders where the order total is less than 500.00.
var res76 = from c in CustomerList from o in c.Orders
            where o.Total < 5000
            select new { Customer = c.CustomerID, Order = o.OrderID, total = o.Total };
foreach(var item in res76)
{
    Console.WriteLine(item);
}

//7-7 7. Select all orders where the order was made in 1998 or later.
var res77 = from c in CustomerList from o in c.Orders
            where o.OrderDate.Year >= 1998
            select new { Customer = c.CustomerID, Order = o.OrderID,
                OrderDate = o.OrderDate };
foreach (var item in res76)
{
    Console.WriteLine(item);
}

//8-1 1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
string[] word2 = File.ReadAllLines("dictionary_english.txt");
var res81 = word2.Any(w=>w.Contains("ei"));
Console.WriteLine(res81);

//8-2 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
var res82 = from p in ProductList group p by p.Category into g
            where g.Any(x => x.UnitsInStock == 0)
            select new { Category = g.Key, Product = g };
foreach (var item in res82)
{
    Console.WriteLine(item);
}


//8-3 3. Return a grouped a list of products only for categories that have all of their products in stock.
var res83 =
    from p in ProductList
    group p by p.Category into g
    where g.All(x => x.UnitsInStock > 0)
    select new
    {
        Category = g.Key,
        Products = g
    };

foreach (var group in res83)
{
    Console.WriteLine($"Category: {group.Category}");
    foreach (var p in group.Products)
    {
        Console.WriteLine($"   {p.ProductName} - In Stock: {p.UnitsInStock}");
    }
}

//9-1 1. Use group by to partition a list of numbers by their remainder when divided by 5
int[] numbers4 = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

var res91 =from n in numbers group n by n % 5 into g select new{r = g.Key,num = g };

foreach (var i in res91)
{
    Console.WriteLine($"Numbers with a remainder of {i.r} when divided by 5:");
    foreach (var n in i.num)
    {
        Console.WriteLine(n);
    }
    Console.WriteLine();
}

//9-2 2. Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input

string[] words5= File.ReadAllLines("dictionary_english.txt");

var res92 = words.GroupBy(w => w[0]);

foreach (var i in res92)
{
    Console.WriteLine($"Words starting with '{i.Key}':");
    foreach (var x in i)
        Console.WriteLine(x);
    Console.WriteLine();
}

//9-3 3. Consider this Array as an Input Use Group By with a custom comparer that matches words that are consists of the same Characters Together
string[] Arr10 = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };
var res93 = Arr10.Select(a => a.Trim()) .GroupBy(
        a => String.Concat(a.OrderBy(x => x)), 
        StringComparer.OrdinalIgnoreCase
    );
foreach (var i in res93)
{
    Console.WriteLine("...");
    foreach (var x in i)
        Console.WriteLine(x);
}



