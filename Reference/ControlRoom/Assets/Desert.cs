using System;
namespace Dust {
 public struct Pad {public bool Left,Right,Jump,Low,Punch,Dash,Enter,Pause,Reset;}
 // Sample at display rate, deliver edges exactly once at the next 60 Hz update.
 public sealed class PadBuffer {
   Pad presses;
   public void Collect(Pad down){
    presses.Enter|=down.Enter;presses.Pause|=down.Pause;presses.Reset|=down.Reset;
    presses.Punch|=down.Punch;presses.Jump|=down.Jump;presses.Dash|=down.Dash;
    presses.Low|=down.Low;presses.Left|=down.Left;presses.Right|=down.Right;
   }
   public void Clear(){presses=default(Pad);}
   public void Step(ControlRoom game,Pad physical){
     var edges=presses;Clear();
     physical.Left|=edges.Left;physical.Right|=edges.Right;physical.Low|=edges.Low;
     game.Next(physical,edges);
   }
 }
 public sealed class ControlRoom {
  public int Tick,Pressure=18,Health=100,Shield=72,Wave,Hits,Cool,Dash,Strike,Flash,Shock,FoeStun,Wind,Recovery=36,Pulses,Links;
  public float X=186,Y=793,Z,Speed;
  public bool Started,Over,Pause,Win,Low,High;
  Pad old;
  public void Next(Pad b,Pad down=default(Pad)){
   if(((down.Reset||(b.Reset&&!old.Reset)))||((down.Enter||(b.Enter&&!old.Enter))&&(!Started||Over))){Reset();old=b;return;}
   if(Started&&!Over&&(down.Pause||(b.Pause&&!old.Pause)))Pause=!Pause;
   if(Started&&!Pause&&!Over)Step(b,down);old=b;
  }
  void Reset(){
   Tick=Wave=Hits=Cool=Dash=Strike=Flash=Shock=FoeStun=Wind=Pulses=Links=0;
   Started=true;Pause=Over=Win=High=Low=false;Pressure=18;Health=100;Shield=72;Recovery=36;X=186;Y=793;Z=Speed=0;
  }
  void Step(Pad b,Pad down){
   Tick++;
   if(Flash>0)Flash--;if(Shock>0)Shock--;if(Recovery>0)Recovery--;
   if(Cool>0)Cool--;if(FoeStun>0)FoeStun--;
   if(Tick%45==0)Pressure++;
   if((down.Jump||(b.Jump&&!old.Jump))&&Z==0&&Shock==0){Speed=12;}
   Z=Math.Max(0,Z+Speed);Speed=Z==0?0:Speed-.72f;
   Low=b.Low&&Z==0&&Dash==0;
   if(!Low&&Shock==0&&(down.Dash||(b.Dash&&!old.Dash))&&Cool==0){Dash=8;Cool=78;}
   if(Dash>0){Dash--;X+=b.Left?-13:13;}
   else if(Shock==0&&!Low)X+=(b.Right?4:0)-(b.Left?4:0);
   X=Math.Max(55,Math.Min(Y-65,X));
   if(!Low&&Shock==0&&Strike==0&&(down.Punch||(b.Punch&&!old.Punch)))Strike=23;
   if(Strike>0){
    if(Strike==17&&Y-X<=126&&Z<60){
      int dmg=FoeStun>0?17:11;
      Shield=Math.Max(0,Shield-dmg);Hits++;Flash=7;Y=Math.Min(900,Y+33);
      Pressure=Math.Max(0,Pressure-2);
    }
    Strike--;
   }
   if(Shield==0){
    Links++;Pressure=Math.Max(0,Pressure-18);
    if(Links==3){Over=Win=true;return;}
    Wave++;Y=816;X=158;Shield=72+Wave*22;Wind=FoeStun=Strike=0;Recovery=40;
   }
   if(FoeStun==0){
    if(Wind==0){
      if(Y-X>107)Y-=2.1f+.4f*Wave;
      else if(Recovery==0){High=Pulses%2==0;Wind=31-Wave*4;Pulses++;}
    }else if(--Wind==0){
      if(Y-X<=167){
       if(Dash>0||(High?Low:Z>35)){FoeStun=33;Pressure=Math.Max(0,Pressure-9);}
       else{Health-=13+Wave;Pressure+=12;Shock=12;Strike=0;X=Math.Max(55,X-38);}
      }
      Recovery=32;
    }
   }
   if(Pressure>=100||Health<=0||Tick>=5400)Over=true;
  }
  public Pad Demo(){
   var b=new Pad{Right=Y-X>85};
   if(Wind>0&&Wind<=12){b.Low=High;b.Jump=!High&&Wind==11;}
   else if(Y-X<116&&Strike==0&&Z<60)b.Punch=true;
   return b;
  }
 }
 public interface Screen2{
   void Box(int x,int y,int w,int h,int col);
   void Text(int x,int y,int size,int col,string value);
 }
 public static class Art {
    const int ink=0x111426, navy=0x1C2137, steel=0x45435A, shade=0x2B2E47,
              ice=0x41EEDE, mint=0xBCFFF2, paper=0xFFF4CF, gold=0xFFBD49,
              red=0xFF6748, pale=0xA6B6C9, ash=0x65758A;
    static readonly string[] Names={"SCOUT","VIPER","TITAN"};
    static readonly int[] Foe={0xFF6538,0xFF456A,0xFFA124};
    static int Mix(int a,int b,int f,int n){
       int t=n-f; return ((((a>>16)*t+(b>>16)*f)/n)<<16) |
         (((((a>>8)&255)*t+((b>>8)&255)*f)/n)<<8) | ((a&255)*t+(b&255)*f)/n;
    }
    // Raster strokes and bevels stay on the virtual pixel grid.
    static void Line(Screen2 c,int x,int y,int u,int v,int r,int col){
       int count=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y))/2);
       for(int i=0;i<=count;i++)c.Box(x+(u-x)*i/count-r,y+(v-y)*i/count-r,2*r+1,2*r+1,col);
    }
    static void Panel(Screen2 c,int x,int y,int w,int h,int col,int cut=7){
       c.Box(x+cut,y,w-cut,h-cut,col);c.Box(x,y+cut,w-cut,h-cut,col);
       for(int i=0;i<cut;i++)c.Box(x+cut-i,y+i,w-cut,1,col);
       c.Box(x,y+cut,w,h-2*cut,col);
       for(int i=0;i<cut;i++)c.Box(x,y+h-cut+i,w-1-i,1,col);
    }
    // Five-column display capitals, drawn here to keep the title independent of fonts.
    static readonly int[] type={
       0x0E11111F,0x1E11111E,0x0F101010,0x1E111111,0x1F10101E,0x1F10101E,
       0x0F101013,0x1111111F,0x1F040404,0x07020202,0x11121418,0x10101010,
       0x111B1515,0x11191915,0x0E111111,0x1E11111E,0x0E111111,0x1E11111E,
       0x0F10100E,0x1F040404,0x11111111,0x11111111,0x11111115,0x11110A04,
       0x11110A04,0x1F010204};
    static readonly int[] tails={
       0x111111,0x11111E,0x10100F,0x11111E,0x10101F,0x101010,
       0x11110F,0x111111,0x04041F,0x12120C,0x141211,0x10101F,
       0x111111,0x131311,0x11110E,0x101010,0x15120D,0x141211,
       0x01011E,0x040404,0x11110E,0x110A04,0x151B11,0x0A1111,0x040404,0x08101F};
    static void Titling(Screen2 c,int x,int y,string word,int k,int col){
       for(int l=0;l<word.Length;l++){
          int b=word[l]-'A';if(b<0)continue;
          for(int i=0;i<7;i++){
             int bits=i<4?type[b]>>(24-8*i):tails[b]>>(48-8*i);
             for(int j=0;j<5;j++)if((bits&(16>>j))!=0)
                c.Box(x+k*(l*6+j)+(6-i)*k/4,y+k*i,k+(i==6?0:k/4),k,col);
          }
       }
    }
    static void Tower(Screen2 c,int x,int y,int span,int col,int rim){
       int w=span/4;
       c.Box(x-3,y-22,5,34,col);c.Box(x-2,y-24,3,3,paper);
       c.Box(x-w,y,w*2,6,col);c.Box(x-w+1,y,w,2,rim);
       for(int j=0;j<4;j++){
          int k=y+6+18*j;
          c.Box(x-6-j,k,4,18,col);c.Box(x+4+j,k,4,18,col);
          Line(c,x-4-j,k,x+4+j,k+16,1,col);Line(c,x+4+j,k,x-4-j,k+16,1,col);
          c.Box(x-w,k+13,w*2,3,col);
       }
       c.Box(x-13,y+76,27,85,col);
    }
    static void Peaks(Screen2 c,int[] pts,int face,int light,int dark,int salt){
       int j=0;
       for(int x=0;x<960;x+=3){
          while(x>=pts[j+2])j+=2;
          int m=pts[j+3]-pts[j+1],span=pts[j+2]-pts[j];
          int y=pts[j+1]+(x-pts[j])*m/span;
          int seed=(((x+salt)*1417)^(x*1773+313))&255;
          y=y/3*3+(seed%3)*2;
          bool lit=x<630?m>0:m<0;
          c.Box(x,y,3,400-y,lit?light:face);
          int d=10+(seed/4%29)+(x/15%6)*5;
          c.Box(x,y+d,3,Math.Max(0,400-y-d),lit?face:dark);
          if(seed%3==0)c.Box(x,y+3,3,6,light);
       }
    }
    static readonly int[] back={0,162,90,178,116,211,178,215,203,249,276,267,334,238,396,237,420,223,445,224,469,255,541,272,601,245,632,243,662,224,722,235,747,201,783,198,802,161,871,156,903,183,960,169};
    static readonly int[] mid={0,180,68,212,147,231,169,258,249,279,308,303,381,293,411,282,431,273,471,271,503,286,531,290,623,316,693,277,717,274,734,248,795,245,817,210,880,203,910,182,960,171};
    static readonly int[] fore={0,228,92,247,112,281,208,313,274,326,330,329,380,344,419,323,487,318,511,330,555,337,630,329,737,333,787,304,858,301,907,244,960,219};
    public static void Backdrop(Screen2 c){
       c.Box(0,0,960,540,ink);
       for(int y=54;y<382;y+=2){
          int col=y<174?Mix(0x883F6D,0xFB7754,y-54,120):
            y<268?Mix(0xFB7754,0xFFCF6D,y-174,94):0xFFCF6D;
          c.Box(0,y,960,2,col);
       }
       for(int i=0;i<17;i++){
          int x=(i*173+35)%960,y=110+i*63%123,w=24+i*37%92;
          int col=y<152?0xEC7068:0xFFAC63;
          c.Box(x,y,w,3,col);c.Box(x+17,y-4,w/2,4,col);c.Box(x-12,y+7,w/3,2,col);
       }
       // Continuous solar disc with a warm halo. No gaps between spans.
       for(int r=86;r>=74;r-=6)for(int j=-r;j<=r;j++){
          int w=(int)Math.Sqrt(r*r-j*j);
          int col=r==74?Mix(0xFFFAD5,0xFFE079,j+r,r*2):r==80?0xFFBF5A:0xFF9F57;
          c.Box(637-w,194+j,w*2+1,1,col);
       }
       c.Box(511,211,103,3,0xFFCF6D);c.Box(680,185,98,3,0xFFD06A);
       c.Box(696,180,51,5,0xFFD06A);c.Box(664,189,62,2,0xFFD06A);
       Peaks(c,back,0xD4674C,0xFC9652,0xC6584D,4);
       Tower(c,363,190,54,0xAE4C52,0xF98C55);
       Tower(c,756,199,40,0xA94555,0xF98C55);
       for(int x=0;x<960;x+=2){
          int u=x-363;int y=196+u*9/393+u*(393-u)/835;
          if(u>=0&&u<=393){c.Box(x,y,2,1,0xB65A50);c.Box(x,y+7,2,1,0xB65A50);}
       }
       Peaks(c,mid,0xA04350,0xCB5747,0x93394B,11);
       for(int i=0;i<28;i++){
          int x=i*36,y=286+i*73%44;
          c.Box(x,y,43,81,0x7D394A);c.Box(x+8,y-6,20,7,0x7D394A);
          if(i%4==0)c.Box(x+17,y-29,4,34,0x7D394A);
          for(int j=0;j<3;j++)c.Box(x+6+j*8,y+5,4,3,0xF88452);
       }
       Peaks(c,fore,0x582F47,0x863C49,0x512943,16);
       // Observatory trusses, recessed lamps, dual bus rails.
       for(int side=0;side<2;side++){
          int x=side==0?0:916;
          c.Box(x,72,44,326,ink);c.Box(x+7,78,25,298,shade);c.Box(x+10,82,4,290,steel);
          for(int j=0;j<5;j++){
             c.Box(x+4,102+j*55,33,38,navy);c.Box(x+7,105+j*55,28,4,steel);
             c.Box(x+13,121+j*55,18,3,j%2==0?gold:ash);
          }
          for(int j=0;j<24;j++){
             int u=side==0?j*4:960-j*4-16;
             c.Box(u,80,16,115-j*4,ink);c.Box(u,191-j*4,16,5,steel);
          }
          for(int j=0;j<4;j++){
             int u=side==0?j*15:960-(j+1)*15;
             c.Box(u,266+j*16,15,119,ink);c.Box(u+2,275+j*16,10,44,shade);
          }
       }
       c.Box(0,68,960,19,ink);c.Box(0,87,960,3,steel);
       for(int i=0;i<6;i++){
          int x=103+i*144;
          c.Box(x-20,84,76,12,ink);c.Box(x-14,90,63,4,0x95505A);
          c.Box(x-8,91,52,2,0xFFCF84);
       }
       for(int j=0;j<2;j++){
          int y=358+j*17;
          c.Box(0,y,960,6,navy);c.Box(0,y,960,2,0xAE5B56);
       }
       for(int i=0;i<13;i++){int x=79*i;c.Box(x,350,9,45,navy);c.Box(x+1,354,6,3,gold);}
       c.Box(0,389,960,60,navy);c.Box(0,389,960,3,0xEC7D52);
       c.Box(0,392,960,7,0x965565);c.Box(0,399,960,17,steel);
       for(int i=-1;i<17;i++){
          int x=i*60;
          Line(c,x,391,x+(x-480)/27,416,1,navy);
          c.Box(x,403,36,2,0x77566A);c.Box(x+19,411,8,1,0xBA7562);
       }
       c.Box(0,416,960,4,ink);c.Box(0,420,960,3,0xFF9B50);
       for(int i=0;i<12;i++){
          int x=80*i;
          c.Box(x+1,423,78,23,shade);c.Box(x+1,424,78,2,steel);
          c.Box(x+8,431,4,4,ash);c.Box(x+68,431,4,4,ash);
          for(int j=0;j<5;j++)c.Box(x+21+j*8,430,5,11,ink);
       }
    }
    // Helmets are authored facing right. A mirrored palette separates each guard.
    static readonly string[] pilot={
      "    #########   ",
      "   #HHHHHHHHC#  ",
      "  #HCCWCCCCCCC# ",
      "  #CCCWCCDDDDDD#",
      " #DCC###########",
      " #DD##BBBBBWWWW#",
      " #DS#DBIIIIIYWW#",
      " #WS#B######### ",
      "  #DD#CCCCCDDH# ",
      "  #SS##DCCCCH#  ",
      "   ######SSS#   ",
      "      ######    "};
    static readonly string[] sentry={
      "    ########    ",
      "   #HHHHHHHH##  ",
      "  #HCCCCCCWCCC# ",
      "  #CCCDDDDDDDDC#",
      " #DS########### ",
      " #SC#BBBBBBBBB# ",
      " #SC#BBBYYYWWWW#",
      " #DS#DD######## ",
      "  #DCCDDSSSDDH# ",
      "   #SDCD#S#S##  ",
      "    #SSD#S#S#   ",
      "     #######    "};
    static readonly string[] chest={
      "   ##########   ",
      "  #DCCCCCCCHH#  ",
      " #SDCCCCCHHCCC# ",
      " #DDDDDDCCCCCC# ",
      " #SS###DDCCCCH# ",
      " #S#BBB######D# ",
      " #S#BIIIIII#S#  ",
      "  #D#######SD#  ",
      "  #SCCCCCCCD#   ",
      "  #DSSSSSSSS#   ",
      "   #BBBDDBB#    ",
      "   #########    "};
    static void Stamp(Screen2 c,string[] map,int x,int y,int sign,int step,int main,int hi,int lo,int lamp){
       for(int row=0;row<map.Length;row++){
          string s=map[row];
          for(int i=0;i<s.Length;){
             char p=s[i];int j=i+1;while(j<s.Length&&s[j]==p)j++;
             if(p!=' '){
                int col=p=='#'?0x0C1022:p=='C'?main:p=='H'?hi:p=='D'?lo:p=='S'?steel:p=='B'?navy:p=='Y'?gold:p=='W'?paper:lamp;
                c.Box(x+(sign==1?i-8:8-j)*step,y+row*step,(j-i)*step,step,col);
             }
             i=j;
          }
       }
    }
    static void Joint(Screen2 c,int x,int y,int r,int col,int light){
       Panel(c,x-r-3,y-r-3,2*r+6,2*r+6,ink,4);
       Panel(c,x-r,y-r,2*r,2*r,col,3);
       c.Box(x-r+3,y-r,2*r-6,3,light);
    }
    static void Leg(Screen2 c,int s,int x,int hip,int knee,int ky,int toe,int fy,int tone,int hi,int lo){
       Line(c,x,hip,knee,ky,9,ink);Line(c,x,hip,knee,ky,6,lo);
       Line(c,knee,ky,toe,fy-10,10,ink);Line(c,knee,ky,toe,fy-10,7,tone);
       Line(c,knee,ky,toe,fy-10,3,lo);
       Joint(c,knee,ky,7,tone,hi);c.Box(knee-4,ky-2,8,4,navy);
       Joint(c,toe+3*s,fy-10,8,lo,tone);
       int l=toe+(s>0?-10:-19);c.Box(l,fy-11,30,11,ink);
       c.Box(l+3,fy-9,24,5,hi);c.Box(l+4,fy-4,22,2,lo);
    }
    static void Arm(Screen2 c,int s,int x,int y,int ex,int ey,int fx,int fy,int main,int hi,int lo,int z){
       Line(c,x,y,ex,ey,9,ink);Line(c,x,y,ex,ey,5,lo);
       Line(c,ex,ey,fx,fy,10,ink);Line(c,ex,ey,fx,fy,6,steel);
       Joint(c,ex,ey,6,lo,hi);Joint(c,x,y,10+z,main,hi);
       c.Box(x-6,y,12,4,lo);c.Box(x-5,y-5,10,3,hi);
       Joint(c,fx,fy,10+z,main,hi);c.Box(fx-8,fy+5,16,4,lo);
       c.Box(fx+6*s-2,fy-6,4,9,hi);c.Box(fx-5,fy-3,7,4,lo);
    }
    static void Fighter(Screen2 c,ControlRoom g,bool bot,bool moving,bool live){
       int s=bot?-1:1,t=g.Tick,id=g.Wave;
       int x=bot?(int)g.Y:(int)g.X,zz=bot?0:(int)g.Z,y=398-zz;
       bool air=zz>0,duck=!bot&&g.Low&&!g.Over,run=!bot&&live&&g.Dash>0;
       bool win=!bot&&g.Win,hurt=live&&(bot?g.Flash>0:g.Shock>0),stun=live&&bot&&g.FoeStun>0;
       bool wind=live&&bot&&g.Wind>0,swing=live&&!bot&&g.Strike>0;
       int push=swing?Math.Max(0,64-9*Math.Abs(g.Strike-16)):wind?Math.Max(0,80-7*g.Wind):0;
       int stride=moving&&!air&&!duck&&!swing&&!run&&!wind?(int)(Math.Sin(t*.33)*14):0;
       int bob=live?((t/15)%2)*2:0, bulk=bot?id+1:0;
       int main=bot?Foe[id]:ice,hi=bot?(id==1?0xFFBBBA:0xFFE284):mint;
       int lo=bot?(id==1?0x922458:id==0?0xB53839:0xBE4D2C):0x167F94;
       if(hurt){main=paper;hi=0xFFFFFF;lo=bot?red:ice;}
       int lean=hurt||stun?-11:run?19:duck?10:push/6;
       int hip=y-54+(duck?25:run?12:0)+bob+Math.Abs(stride)/4;
       int shoulder=hip-29+(duck?9:run?5:0)-bulk*2;
       int body=x+s*lean;
       int head=body+s*(stun?9:run?8:4),top=shoulder-44+(duck?9:0)+(stun?11:0);
       if(run)for(int i=0;i<5;i++)c.Box(x-109+i*12,y-96+i*18,91-i*9,3+i%2, i%2==0?ice:mint);
       if(!bot){
          for(int i=0;i<12;i++){
             int by=shoulder-10+(int)(Math.Sin((i+t*.2)*.63)*4)-i/3;
             c.Box(body-17-i*4,by,5,9-i/2,0xCE3B31);c.Box(body-17-i*4,by,5,3,gold);
          }
       }
       Leg(c,s,x-10*s,hip,x-s*(duck?21:13),hip+(duck?11:19),x-s*((run?48:25)+stride),y-(air?21:Math.Max(0,stride/2)),lo,main,shade);
       Leg(c,s,x+9*s,hip,x+s*(air?34:duck?29:22),hip+(air?-2:duck?4:17),x+s*(air?15:23+stride),y-(air?34:Math.Max(0,-stride/2)),main,hi,lo);
       int fx=body+s*(win?45:36+push),fy=shoulder+(win?-58:hurt?24:wind&&!g.High?46:wind?-9:push>0?1:-5);
       if(swing&&g.Flash>0)fx=Math.Min(fx,(int)g.Y-31);
       Arm(c,s,body+11*s,shoulder,body+s*(win?39:23+Math.Min(push,Math.Max(0,Math.Abs(fx-body)-36))/2),shoulder+(win?-23:push>4?4:16),fx,fy,main,hi,lo,bulk);
       Stamp(c,chest,body,shoulder-5,s,3,main,hi,lo,bot?gold:ice);
       c.Box(body-14,hip-7,28,6,ink);c.Box(body-3,hip-6,10,4,bot?gold:paper);
       if(bot){
          if(id==0){c.Box(head+11,top-18,4,23,ink);Joint(c,head+13,top-17,3,gold,paper);}
          if(id==1){
             for(int j=0;j<3;j++)Line(c,head+4+j*7,top+6,head+12+j*10,top-14+j*3,4,ink);
             for(int j=0;j<3;j++)Line(c,head+4+j*7,top+6,head+12+j*10,top-14+j*3,2,main);
          }
          if(id==2){
             for(int j=-1;j<=1;j+=2){
                Line(c,head+j*16,top+11,head+j*29,top-10,7,ink);
                Line(c,head+j*16,top+11,head+j*29,top-10,4,hi);
                c.Box(body+j*22-8,shoulder-14,19,23,ink);c.Box(body+j*22-5,shoulder-11,13,6,main);
             }
          }
       }
       Stamp(c,bot?sentry:pilot,head,top,s,3,main,hi,lo,bot?red:ice);
       if(!bot){c.Box(body-17,shoulder-11,35,8,0xC43E30);c.Box(body-15,shoulder-11,34,3,gold);}
       if(bot&&id==1)c.Box(head-24,top+19,36,3,0xFF8ED0);
       if(bot&&id==2){c.Box(head-11,top+5,6,7,ink);c.Box(head,top+5,6,7,ink);}
       int back=body-s*17;
       Arm(c,s,back,shoulder+3,body-s*(run?44:25),shoulder+23,body+s*(push>0||run?-28:stun?0:3),shoulder+(stun?35:push>0?28:10),main,hi,lo,bulk);
       if(bot&&id==2)for(int j=0;j<3;j++)c.Box(back-8+j*6,shoulder,3,9,ink);
       if(win)for(int i=0;i<5;i++){int dx=(i-2)*8;Line(c,fx+dx,fy-20+Math.Abs(dx)/2,fx+dx*2,fy-36+Math.Abs(dx),1,gold);}
    }
    static void Arena(Screen2 c,ControlRoom g,bool heroMove,bool enemyMove,bool live){
       int a=(int)g.X,b=(int)g.Y;
       for(int i=0;i<23;i++){
          int x=(i*313+g.Tick*(1+i%2))%966;
          c.Box(x,168+i*87%212,3+i%4,2,i%3==0?paper:gold);
       }
       c.Box(a-46,396,92,5,ink);c.Box(a-35,401,68,2,shade);
       c.Box(b-44,396,88,5,ink);c.Box(b-34,401,68,2,shade);
       if(live&&g.Wind>0){
          int y=g.High?304:375;
          for(int i=0;i<10;i++)c.Box(b-167+i*16,y,12,4,red);
          c.Box(b-167,y-4,3,12,paper);c.Box(b-166,y+1,158,1,paper);
       }
       if(!g.Win)Fighter(c,g,true,enemyMove,live);
       else{
          for(int i=-2;i<=2;i++){
             int x=b+i*16,y=377+Math.Abs(i)*5;
             c.Box(x-8,y,19,398-y,ink);c.Box(x-4,y+3,11,5,Foe[g.Wave]);
          }
          Stamp(c,sentry,b,359,-1,3,steel,ash,navy,ash);
          c.Box(b-21,377,27,3,shade);
       }
       Fighter(c,g,false,heroMove,live);
       if(live&&g.Flash>0){
          int reach=Math.Max(0,64-9*Math.Abs(g.Strike-16));
          int x=Math.Min(b-23,a+44+reach+reach/6),y=316-(int)g.Z,age=8-g.Flash;
          for(int i=0;i<9;i++){
             double t=i*6.283/9;int dx=(int)(Math.Cos(t)*9),dy=(int)(Math.Sin(t)*9);
             Line(c,x+dx*age/2,y+dy*age/2,x+dx*(age+4)/2,y+dy*(age+4)/2,1,i%2==0?gold:paper);
          }
          c.Box(x-12,y-3,24,6,paper);c.Box(x-3,y-12,6,24,paper);
       }
    }
    static string Two(int n){return n.ToString("00");}
    static void Track(Screen2 c,ControlRoom g){
       c.Box(0,0,960,70,ink);
       for(int i=0;i<3;i++){
          int x=26+i*311;
          bool done=i<g.Links,on=g.Wave==i&&!g.Win;
          int accent=done?ice:on?Foe[i]:ash;
          c.Box(x,19,4,34,accent);
          c.Text(x+14,13,12,accent,"RELAY   0"+(i+1));
          c.Text(x+13,29,19,on||done?paper:pale,Names[i]);
          c.Text(x+174,24,13,accent,done?"ONLINE":on?(g.Over?"OFFLINE":g.Started?"ACTIVE":"READY"):"LOCKED");
          if(done){Line(c,x+264,33,x+269,38,1,ice);Line(c,x+269,38,x+279,26,1,ice);}
          else if(on)for(int j=0;j<3;j++)c.Box(x+262+5*j,29-j*3,3,9+j*3,accent);
          if(i!=2)c.Box(x+294,20,1,31,steel);
       }
    }
    static void Bar(Screen2 c,int x,int y,int w,int value,int max,int col,bool flip){
       int fill=Math.Max(0,Math.Min(value,max))*w/max,at=x+(flip?w-fill:0);
       c.Box(x,y,w,10,shade);c.Box(at,y,fill,10,col);c.Box(at,y,fill,2,Mix(col,paper,1,2));
       for(int i=1;i<10;i++)c.Box(x+i*w/10,y,2,10,ink);
    }
    static void Hud(Screen2 c,ControlRoom g){
       c.Box(0,0,960,70,ink);
       int foe=Foe[g.Wave];int sec=(5400-g.Tick+59)/60;
       c.Text(26,9,18,ice,"PILOT");c.Text(104,13,12,pale,"HEALTH");
       c.Text(289,10,17,paper,g.Health.ToString());
       Bar(c,26,39,296,g.Health,100,ice,false);
       c.Text(640,9,18,foe,Names[g.Wave]);c.Text(746,13,12,pale,"SHIELD");
       c.Text(901,10,17,paper,g.Shield.ToString());
       Bar(c,638,39,296,g.Shield,72+22*g.Wave,foe,true);
       c.Text(359,8,12,pale,"RELAY");c.Text(356,25,18,paper,"0"+(g.Wave+1)+" / 03");
       for(int i=0;i<3;i++)c.Box(359+i*23,52,19,4,i<g.Links?ice:i==g.Wave?gold:steel);
       c.Text(453,8,35,sec<=10?red:paper,Two(sec));
       c.Text(527,8,12,pale,"PRESSURE");c.Text(526,25,18,g.Pressure>=75?red:gold,g.Pressure+"%");
       c.Box(528,52,77,4,steel);c.Box(528,52,77*g.Pressure/100,4,g.Pressure>=75?red:gold);
       int x=Math.Max(52,Math.Min(722,(int)g.Y-141));
       if(g.Wind>0||g.FoeStun>0){
          bool counter=g.FoeStun>0&&g.Wind==0;
          int col=counter?ice:gold;
          int frames=counter?g.FoeStun:g.Wind;
          int span=counter?33:31-g.Wave*4;
          int y=122;
          Panel(c,x,y,180,45,ink);
          c.Box(x+9,y+38,161,3,steel);c.Box(x+9,y+38,161*frames/span,3,col);
          c.Text(x+10,y+9,15,col,counter?"COUNTER":g.High?"HIGH   /   DUCK":"LOW   /   JUMP");
          c.Text(x+143,y+9,16,paper,Two(frames));
       }
       c.Text(29,456,15,g.Cool>0?pale:ice,g.Cool>0?"DASH   "+Two(g.Cool):"DASH READY");
       c.Box(171,464,143,6,steel);c.Box(171,464,143*(78-g.Cool)/78,6,g.Cool>0?gold:ice);
       c.Text(426,456,15,paper,"HITS     "+Two(g.Hits));
       c.Text(809,456,14,pale,"R    RESTART");
    }
    static void Key(Screen2 c,int x,string key,string action){
       int w=key.Length>1?46:29;
       Panel(c,x,496,w,26,shade,4);c.Box(x+4,520,w-8,2,ash);
       c.Text(x+7,499,14,mint,key);c.Text(x+w+11,499,14,paper,action);
    }
    static void Controls(Screen2 c){
       c.Box(27,485,906,1,shade);
       Key(c,28,"A D","MOVE");Key(c,209,"W","JUMP");Key(c,352,"S","DUCK");
       Key(c,500,"J","STRIKE");Key(c,672,"K","DASH");Key(c,822,"P","PAUSE");
    }
    static void Overlay(Screen2 c,ControlRoom g){
       Track(c,g);
       bool start=!g.Started,finish=g.Over;
       int accent=start?gold:finish&&!g.Win?red:ice;
       string title=start?"DUST RELAY":!finish?"PAUSED":g.Win?"ONLINE":"OFFLINE";
       int k=start?6:7,w=start?404:344;
       int x=start||g.X>480?70:960-w-70,y=115;
       Panel(c,x,y,w,113,ink,12);
       c.Box(x+14,y,53,4,accent);
       c.Text(x+21,y+10,12,accent,start?"DESERT CONTROL ROOM    /    ARCADE":!finish?"RELAY    0"+(g.Wave+1)+"    /    "+Names[g.Wave]:g.Win?"MISSION COMPLETE    /    03 OF 03":"SIGNAL LOST    /    0"+g.Links+" OF 03");
       Titling(c,x+21,y+36,title,k,0x713850);Titling(c,x+21,y+33,title,k,paper);
       string detail=start?"90 seconds. 3 guards. Keep pressure below 100%.":!finish?"Press P to return to the fight.":g.Win?"All three relays restored.":g.Health<=0?"Pilot health depleted.":g.Pressure>=100?"Pressure limit reached.":"Time expired.";
       c.Text(x+20,y+87,14,accent,detail);
       if(finish){
          c.Text(29,460,12,pale,"TOTAL HITS");c.Text(28,480,29,paper,Two(g.Hits));
          c.Text(183,460,12,pale,"TIME LEFT");c.Text(182,480,29,paper,Two(Math.Max(0,(5400-g.Tick+59)/60))+" s");
          c.Text(335,460,12,pale,"HEALTH");c.Text(334,480,29,ice,Math.Max(0,g.Health).ToString());
          c.Text(488,460,12,pale,"PRESSURE");c.Text(487,480,29,gold,g.Pressure+"%");
          Panel(c,690,466,237,48,accent);
          c.Text(709,480,16,ink,"ENTER     PLAY AGAIN");
       }else{
          Panel(c,28,452,200,28,accent,5);
          c.Text(44,456,15,ink,start?"ENTER    START RUN":"P    RESUME");
          c.Text(259,457,14,paper,start?"Duck high strikes. Jump low sweeps. Counter when the guard is stunned.":"R    Restart from the first relay");
          Controls(c);
       }
    }
    public static void Draw(ControlRoom g,Screen2 c){Backdrop(c);Foreground(g,c,false,false);}
    public static void Foreground(ControlRoom g,Screen2 c,bool heroMove,bool enemyMove){
       bool live=g.Started&&!g.Pause&&!g.Over;
       Arena(c,g,heroMove,enemyMove,live);
       if(live){Hud(c,g);Controls(c);}else Overlay(c,g);
    }
 }
}

