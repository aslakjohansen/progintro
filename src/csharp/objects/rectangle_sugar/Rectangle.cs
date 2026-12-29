Rectangle r = new Rectangle(1, 2, 3, 4);
Console.WriteLine(r.Area());
Console.WriteLine(r.Circumference());

class Rectangle {
  public double CenterX, CenterY;
  public double Width, Height;
  
  public Rectangle (double x, double y, double w, double h) {
    CenterX = x;
    CenterY = y;
    Width = w;
    Height = h;
  }
  
  public double Area () {
    return Width * Height;
  }
  
  public double Circumference () {
    return 2*Width + 2*Height;
  }
  
  public void MoveTo (double x, double y) {
    CenterX = x;
    CenterY = y;
  }
}
