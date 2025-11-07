//List<int> numbers = new List<int>();
/*numbers.Add(1);
numbers.Add(2);
numbers.Add(3);
numbers.Add(4);
numbers.Add(5);
numbers.Insert(0, 6);
numbers.Insert(1, 7);
numbers.Remove(6);
numbers.RemoveAt(0);
foreach (var item in numbers)
{
    Console.WriteLine(item);
}*/


/*List <string> names  = new List<string>();
names.Add("ad");
names.Add("da");
names.Add("sa");
names.Add("as");

Console.WriteLine(names.Contains("ad"));
Console.WriteLine(names.IndexOf("as"));
Console.WriteLine(names.LastIndexOf("sa"));*/
/*
Console.WriteLine("-----------------------");
List <int> scores = new List<int>();
scores.Add(10);
scores.Add(14);
scores.Add(23);
scores.Add(13);
scores.Add(94);
scores.Add(15);
scores.Add(16);
scores.Sort();
foreach (int score in scores) {
    Console.WriteLine(score);
}*/



/*List<int> datas = new List<int>();
datas.Add(1);
datas.Add(2);
datas.Add(3);

datas.Add(-4);
datas.Add(-5);

datas.Add(-6);
datas.Add(7);

datas.RemoveAll(x => x < 0);
foreach (int x in datas)
{
    Console.WriteLine(x);
}*/

/*Console.WriteLine("----------------");
List <int> nums = new List<int>() {  1,3,6,13,16,18,33,45,9,21};
List<int> newNums=nums.GetRange(0,3);
foreach (var n in newNums) {
    Console.WriteLine(n);
}*/

/*List<int> big = new List<int>();
for (int i = 0; i <1000; i++) { 
    big.Add(i);
}
Console.WriteLine(big.Count);
Console.WriteLine(big.Capacity);
big.TrimExcess();

Console.WriteLine(big.Count);
Console.WriteLine(big.Capacity);*/

/*List<string> emails = new List<string>() { "asd@gmail.com","das@gmail.","sa.gmail.com"};
var notEmail=emails.Find(x => !x.Contains("@"));
Console.WriteLine(notEmail);
var isFind = emails.Exists(x => x.Contains(".com"));
Console.WriteLine(isFind);*/



/*List<int> numbers= new List<int>() { 2,3,4,5,1,10};
var powNums = numbers.ConvertAll
    (x => x*x);

foreach (var sqrNums in powNums)
{
    Console.WriteLine(sqrNums);
}*/



/*List<int> a = new List<int>() {1,2,3,4,5};
List<int> b = new List<int>();

b = a;
foreach (int i in b) {
    Console.WriteLine(i);
}  */




/*List<int> l1 = new List<int>() {1,2,3,4,5 };
List <int> l2 = new List<int>() {5,2,1,6,7,8 };
List <int> mergedUnique =new List<int>();
mergedUnique.AddRange(l1);

foreach (int i in l2)
{
    if (!mergedUnique.Contains(i))
        { mergedUnique.Add(i); }

}
foreach (int i in mergedUnique) {
    Console.WriteLine(i);
}*/
using List;

List <Student> students= new List<Student>() ;













