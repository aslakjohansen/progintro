IList<int> list = new List<int>();
list.Add(0);
list.Add(1);
list.Add(2);

IEnumerator<int> enumerator = list.GetEnumerator();
while (enumerator.MoveNext()) {
  int val = enumerator.Current;
  Console.WriteLine(val);
}
