using static Raylib_cs.Raylib;
using static Raylib_cs.Color;

using xeyes;

internal class Program
{
  private const int screenWidth = 600;
  private const int screenHeight = 600;

  static void Main()
  {
    Eye e1 = new Eye(200, 300);
    Eye e2 = Eye.FromAnother(e1, 200, 0);

    InitWindow(screenWidth, screenHeight, "Xeyes");
    SetTargetFPS(60);
    
    while (!WindowShouldClose())
    {
      e1.UpdatePupil();
      e2.UpdatePupil();

      BeginDrawing();
        ClearBackground(Black);

        e1.Render();
        e2.Render();
        
        DrawFPS(10, 10);
      EndDrawing();
    }

    CloseWindow();
  }
}
