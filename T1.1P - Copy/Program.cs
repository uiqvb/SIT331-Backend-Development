using System;
string[] d = { "NORTH", "EAST", "SOUTH", "WEST" };
int n = 0, x = 0, y = 0, f = -1;
while (Console.ReadLine()?.Split(' ', ',') is string[] c)
{
    if (c.Length > 3 && int.TryParse(c[1], out int tx) && int.TryParse(c[2], out int ty) && Array.IndexOf(d, c[3]) is int tf && tf >= 0 && tx >= 0 && (n == 0 ? (n = Math.Clamp(tx + 5, 2, 100)) > 0 : tx < n) && ty >= 0 && ty < n) (x, y, f) = (tx, ty, tf);
    else if (c[0] == "PLACE") Console.WriteLine("Placement Failed: Coordinate out of bounds (2-100) or missing direction.");
    if (f >= 0) f = c[0] == "LEFT" ? (f + 3) % 4 : c[0] == "RIGHT" ? (f + 1) % 4 : f;
    if (f >= 0 && c[0] == "MOVE") (x, y) = (x + (f == 1 ? 1 : f == 3 ? -1 : 0) is int nx && y + (f == 0 ? 1 : f == 2 ? -1 : 0) is int ny && nx >= 0 && nx < n && ny >= 0 && ny < n) ? (nx, ny) : (x, y);
    Console.Write(f < 0 ? (c[0] == "PLACE" ? "" : "Robot not placed yet.\n") : $"Position: {x},{y},{d[f]}\n");
}