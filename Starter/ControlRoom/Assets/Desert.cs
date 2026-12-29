using System;
namespace Dust {
 public struct Pad {public bool Left,Right,Jump,Low,Punch,Dash,Enter,Pause,Reset;}
 public sealed class ControlRoom {
  public int Tick,Pressure=18,Health=100,Shield=72,Wave,Hits,Cool,Dash,Strike,Flash,Shock,FoeStun,Wind,Recovery=36,Pulses,Links;
  public float X=186,Y=793,Z,Speed;
  public bool Started,Over,Pause,Win,Low,High;
  Pad old;
  public void Next(Pad b){
   if((b.Reset&&!old.Reset)||(b.Enter&&!old.Enter&&(!Started||Over))){Reset();old=b;return;}
   if(Started&&!Over&&b.Pause&&!old.Pause)Pause=!Pause;
   if(Started&&!Pause&&!Over)Step(b);old=b;
  }
  void Reset(){
   Tick=Wave=Hits=Cool=Dash=Strike=Flash=Shock=FoeStun=Wind=Pulses=Links=0;
   Started=true;Pause=Over=Win=High=Low=false;Pressure=18;Health=100;Shield=72;Recovery=36;X=186;Y=793;Z=Speed=0;
  }
  void Step(Pad b){
    Tick++;X=Math.Max(55,Math.Min(880,X+(b.Right?4:0)-(b.Left?4:0)));
    // TODO: implement three encounters, pressure, telegraphs, dash, recovery and victory.
  }
 }
 public interface Screen2{
   void Box(int x,int y,int w,int h,int col);
   void Text(int x,int y,int size,int col,string value);
 }
 public static class Art {
   const int ink=0x101D28,ice=0x61EEE6,paper=0xFFF1CD,hot=0xFF692F,sand=0xFFBD51;
   static void Agent(Screen2 c,int x,int y,int face,int color,int reach,bool down,bool hurt,bool bot){
     int h=down?72:125,top=y-h;
     for(int d=-1;d<=1;d+=2){
        c.Box(x+d*16-9,y-42,19,42,ink);c.Box(x+d*16-12,y-11,26,11,paper);
        c.Box(x+d*17-5,y-37,11,16,color);
     }
     if(hurt)color=paper;
     c.Box(x-32,top+27,64,h-55,ink);c.Box(x-24,top+33,48,h-69,color);
     c.Box(x-18,top+42,35,12,ink);c.Box(x-15,top+43,16,5,ice);
     c.Box(x-25,top-4,50,37,ink);c.Box(x-20,top,40,26,color);
     c.Box(x+face*6-16,top+9,32,11,ink);c.Box(x+face*10-9,top+11,18,5,paper);
     if(bot){c.Box(x-2,top-22,4,18,ink);c.Box(x-6,top-26,12,9,hot);}
     c.Box(face==1?x+20:x-41-reach,top+38,21+reach,16,ink);
     c.Box(x+face*(38+reach)-13,top+32,26,27,color);
     c.Box(x-35*face-11,top+39,22,31,ink);c.Box(x-35*face-7,top+43,14,18,color);
   }
   public static void Draw(ControlRoom g,Screen2 c){
     c.Box(0,0,960,540,ink);
     for(int i=0;i<14;i++)c.Box(0,85+i*22,960,22,0xF6AD65-i*0x020504);
     for(int j=-62;j<=62;j++){int w=(int)Math.Sqrt(62*62-j*j);c.Box(682-w,191+j,w*2,1,paper);}
     for(int i=0;i<240;i++){
        int y=(int)(267+29*Math.Sin(i*.027)+12*Math.Sin(.06*i));
        c.Box(i*4,y,4,410-y,0xC65E34);
        y=(int)(335+38*Math.Cos(i*.037));c.Box(i*4,y,4,410-y,0x894536);
     }
     for(int i=0;i<47;i++)c.Box((i*541+g.Tick*4)%960,122+(i*97)%205,11+i%18,2,0xFFD082);
     for(int i=0;i<4;i++){
        int x=i*303+18;c.Box(x,86,26,338,ink);c.Box(x+5,92,4,310,0x43545A);c.Box(x-12,96,50,22,ink);
        c.Box(x-3,364,32,44,ink);c.Box(x+3,377,20,9,sand);
     }
     c.Box(0,397,960,143,ink);c.Box(0,398,960,10,sand);
     for(int i=0;i<30;i++)c.Box(i*34,398,15,10,ink);
     for(int i=0;i<12;i++){c.Box(80*i,414,76,41,0x2B3D48);c.Box(80*i+4,421,54,4,0x47616A);}
     c.Text(30,19,24,paper,"DUST   /   03");c.Text(305,20,19,ice,"PRESSURE    "+g.Pressure+"%");c.Box(306,52,347,9,0x3B4753);c.Box(306,52,Math.Min(347,g.Pressure*347/100),9,hot);
     c.Text(753,19,22,paper,"RELAY   0"+(g.Wave+1)+" / 03");c.Box(30,58,220,10,0x344D54);c.Box(30,58,Math.Max(0,g.Health)*22/10,10,ice);
     c.Box(710,58,218,10,0x344D54);c.Box(710,58,g.Shield*218/(72+22*g.Wave),10,hot);
     int a=(int)g.X,b=(int)g.Y;
     if(g.Wind>0){c.Box(b-161,g.High?304:373,161,6,hot);c.Box(b-120,188,164,34,ink);c.Text(b-112,194,17,sand,(g.High?"HIGH  /  DUCK  ":"LOW  /  JUMP  ")+g.Wind);}
     if(g.Dash>0)c.Box(a-112,326,104,14,ice);
     Agent(c,a,398-(int)g.Z,1,ice,g.Strike>0?Math.Max(0,67-Math.Abs(g.Strike-16)*13):0,g.Low,g.Shock>0,false);
     Agent(c,b,398,-1,g.FoeStun>0?sand:hot,g.Wind>0?Math.Max(0,82-g.Wind*9):0,false,g.Flash>0,true);
     if(g.Flash>0){c.Box(b-75,267,5,66,paper);c.Box(b-103,298,61,5,paper);}
     c.Text(28,466,16,ice,g.Cool==0?"K   DASH READY":"DASH    "+g.Cool);
     c.Text(740,466,17,paper,"HITS    "+g.Hits+"     "+(5400-g.Tick+59)/60+" s");
     c.Text(28,501,17,paper,"A D    MOVE          W    JUMP          S    DUCK          J    STRIKE          K    DASH          P    PAUSE");
     if(!g.Started||g.Pause||g.Over){
       c.Box(129,150,702,210,ink);c.Box(129,150,9,210,hot);
       c.Text(163,177,15,sand,"D E S E R T     /     R E L A Y      0 3");
       c.Text(162,205,41,paper,!g.Started?"CONTROL ROOM":g.Pause?"PAUSED":g.Win?"SYSTEM ONLINE":"SIGNAL LOST");
       c.Text(164,270,17,paper,"Clear three sentries before the pressure limit. Duck high. Jump low.");
       c.Text(164,314,17,ice,"ENTER    START / RETRY       R    RESTART       P    PAUSE");
     }
   }
 }
}