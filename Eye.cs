using System.Numerics;
using static System.MathF;

using static Raylib_cs.Raylib;
using static Raylib_cs.Color;

namespace xeyes;

public class Eye
{
  public Vector2 scleraPos = new(0, 0);
  private const int pupilVelocity = 250;
  private Vector2 pupilPos = new(0, 0);

  private int pupilRadiusH = 30; 
  private int pupilRadiusV = 35; 

  private int scleraRadiusH = 80; 
  private int scleraRadiusV = 200; 

  public Eye(int posX, int posY) 
  {
    // definitive values of where the sclera shall be
    scleraPos.X = posX;
    scleraPos.Y = posY;
    // initial values of pupil positions
    pupilPos.X = posX;
    pupilPos.Y = posY;
  }

  public static Eye FromAnother(in Eye other, int offsetX, int offsetY)
  {
    return new((int)other.scleraPos.X + offsetX, (int)other.scleraPos.Y + offsetY);
  }

  public void Render()
  {
    DrawEllipseV(scleraPos, scleraRadiusH, scleraRadiusV, White); // Sclera
    DrawEllipseV(pupilPos, pupilRadiusH, (pupilRadiusV+30), Black); // pupil
  }

  public void UpdatePupil(float delta)
  {
    // has to be at the start of the update cycle for some reason
    pupilPos = GetMousePosition();

    if (!CheckCollisionPointCircle(pupilPos, scleraPos, scleraRadiusH - pupilRadiusH))
    {
      float dx = pupilPos.X - scleraPos.X;
      float dy = pupilPos.Y - scleraPos.Y;

      float angle = Atan2(dy, dx);
      float dxx = (scleraRadiusH - pupilRadiusH)*Cos(angle);
      float dyy = (scleraRadiusH - pupilRadiusH)*Sin(angle);

      pupilPos.X = scleraPos.X + dxx;
      pupilPos.Y = scleraPos.Y + dyy;
    }
    else if (!CheckCollisionPointCircle(pupilPos, scleraPos, scleraRadiusV - (pupilRadiusV+30)))
    {
      float dx = pupilPos.X - scleraPos.X;
      float dy = pupilPos.Y - scleraPos.Y;

      float angle = Atan2(dy, dx);
      float dxx = (scleraRadiusV - (pupilRadiusV+30))*Cos(angle);
      float dyy = (scleraRadiusV - (pupilRadiusV+30))*Sin(angle);

      pupilPos.X = scleraPos.X + dxx;
      pupilPos.Y = scleraPos.Y + dyy;
    }
  }
}
