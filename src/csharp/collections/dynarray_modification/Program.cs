IList<int> list = new List<int>();
list.Add(0);
list.Add(1);
list.Add(2);

foreach (int i in list) {
  Console.WriteLine(i);
  if (i==1) {
    list.Remove(1);
  }
}
