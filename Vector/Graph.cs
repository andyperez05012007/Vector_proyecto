using System.Collections.Generic;
using System.Drawing;

public class Graph
{
    public List<PointF> Vectores { get; } = new List<PointF>();

    public void AgregarVector(float x, float y)
    {
        Vectores.Add(new PointF(x, y));
    }
}