using System;
using System.Drawing;
using System.Windows.Forms;
using Dust;
class Surface:Form, Screen2{
 ControlRoom g=new ControlRoom();
 Bitmap img=new Bitmap(960,540);
 Graphics dc;Timer timer=new Timer();Pad held;
 public Surface(){
  Text="Desert control room | WinForms preview";ClientSize=new Size(960,540);
  FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;DoubleBuffered=true;
  dc=Graphics.FromImage(img);
  var t=System.Diagnostics.Stopwatch.StartNew();long last=0;
  timer.Interval=12;timer.Tick+=(s,e)=>{long now=t.ElapsedMilliseconds*60/1000;last=Math.Max(now-6,last);while(last<now){g.Next(held);last++;}Invalidate();};
  KeyDown+=(s,e)=>Map(e.KeyCode,true);KeyUp+=(s,e)=>Map(e.KeyCode,false);
  Deactivate+=(s,e)=>{held=new Pad();if(g.Started&&!g.Over)g.Pause=true;};
 }
 void Map(Keys k,bool v){
  switch(k){case Keys.A:held.Left=v;break;case Keys.D:held.Right=v;break;case Keys.W:held.Jump=v;break;
  case Keys.S:held.Low=v;break;case Keys.J:held.Punch=v;break;case Keys.K:held.Dash=v;break;
  case Keys.P:held.Pause=v;break;case Keys.R:held.Reset=v;break;case Keys.Enter:held.Enter=v;break;}
 }
 protected override void OnPaint(PaintEventArgs e){Art.Draw(g,this);e.Graphics.DrawImageUnscaled(img,0,0);}
 Color C(int n)=>Color.FromArgb(255,(n>>16)&255,(n>>8)&255,n&255);
 public void Box(int x,int y,int w,int h,int col){using(var brush=new SolidBrush(C(col)))dc.FillRectangle(brush,x,y,w,h);}
 void Screen2.Text(int x,int y,int size,int col,string value){using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))using(var b=new SolidBrush(C(col)))dc.DrawString(value,f,b,x,y);}
 static int total;
 static void OK(bool result,string tag){if(!result)throw new Exception(tag);total++;Console.WriteLine("PASS "+tag);}
 static ControlRoom Duel(){return new ControlRoom{X=400,Y=502,Started=true};}
   // Keep the original 18 assertions and exercise the presentation separately.
   static void Inspect(Surface w){
     var f=new ControlRoom();var r=new Trace();
     r.Capture(f);OK(!r.Telegraph&&r.Has("START RUN")&&r.Compact,"menu clear and compact");
     f.Next(new Pad{Enter=true});
     bool[] seen=new bool[3];bool low=false,hit=false,window=false;
     while(!f.Over&&f.Tick<5401){
       f.Next(f.Demo());
       if(!seen[f.Wave]&&f.Wind==10){
          seen[f.Wave]=true;r.Capture(f);
          OK(r.Has(new[]{"SCOUT","VIPER","TITAN"}[f.Wave])&&r.Telegraph&&r.Has("10"),"guard "+(f.Wave+1)+" attack tell");
          w.Snap(f,"guard-"+(f.Wave+1));f.Pause=true;r.Capture(f);
          OK(!r.Telegraph&&r.Compact&&r.Has("RESUME"),"pause suppresses guard "+(f.Wave+1));
          if(f.Wave==0)w.Snap(f,"pause");f.Pause=false;
       }
       if(!low&&!f.High&&f.Wind==6){low=true;w.Snap(f,"jump");}
       if(!hit&&f.Flash>0){hit=true;w.Snap(f,"impact");}
       if(!window&&f.FoeStun>0&&f.Wind==0){r.Capture(f);window=r.Has("COUNTER");}
     }
     r.Capture(f);w.Snap(f,"results");
     OK(f.Win&&f.Links==3&&f.Tick==755&&f.Health==100&&f.Hits==21&&f.Pressure==0,"R3 deterministic finish retained");
     Console.WriteLine("Win state retained Wind="+f.Wind+" High="+f.High);
     OK(!r.Telegraph&&r.Has("MISSION COMPLETE")&&r.Has("PLAY AGAIN")&&r.Compact,"results clear and compact");
     OK(low&&hit&&window,"jump impact and counter states");
     f.Wind=19;f.High=false;f.FoeStun=19;f.Dash=4;f.Shock=8;f.Flash=5;r.Capture(f);
     OK(!r.Telegraph&&!r.Has("19")&&!r.Has("DASH")&&!r.Has("JUMP"),"no residual JUMP 19 or combat text");
     f.Win=false;f.Pressure=100;f.Links=2;r.Capture(f);w.Snap(f,"failure");
     OK(!r.Telegraph&&r.Has("Pressure limit"),"pressure recap");
     f.Pressure=10;f.Tick=5400;r.Capture(f);OK(!r.Telegraph&&r.Has("Time expired"),"time recap");
     f.Tick=900;f.Health=0;r.Capture(f);OK(!r.Telegraph&&r.Has("health depleted"),"health recap");
     f=Duel();r.Capture(f);int idle=r.Shape;
     f.Next(new Pad{Dash=true});r.Capture(f);OK(r.Shape!=idle,"dash pose");
     f=Duel();f.Strike=16;r.Capture(f);OK(r.Shape!=idle,"extended punch pose");
     f=Duel();f.Low=true;r.Capture(f);OK(r.Shape!=idle,"duck pose");
     f=Duel();f.Z=75;r.Capture(f);OK(r.Shape!=idle,"air pose");
     var coverage=new Coverage();Art.Backdrop(coverage);
     OK(coverage.Clear(),"opaque continuous sky and mesa coverage");
   }
   void Snap(ControlRoom f,string id){Art.Draw(f,this);img.Save(id+".png",System.Drawing.Imaging.ImageFormat.Png);}
   class Trace:Screen2 {
      public bool Compact;public int Shape;public string Labels;
      public void Capture(ControlRoom f){Compact=true;Shape=0;Labels="";Art.Foreground(f,this,false,false);}
      public bool Has(string label){return Labels.Contains(label);}
      public bool Telegraph{get{return Has("HIGH   /")||Has("LOW   /")||Has("COUNTER");}}
      public void Box(int x,int y,int w,int h,int col){
         if(y>=90&&y<370&&(w>420||h>113))Compact=false;
         if(y>205&&y<402)unchecked{Shape=Shape*31+x+y*17+w*53+h*79+col;}
      }
      public void Text(int x,int y,int size,int col,string str){Labels+=str+"|";}
   }
   class Coverage:Screen2 {
      bool[,] covered=new bool[960,400];
      public void Text(int x,int y,int size,int col,string str){}
      public void Box(int x,int y,int w,int h,int col){
         if(w==960&&h==540)return;
         for(int j=Math.Max(0,y);j<Math.Min(400,y+h);j++)
            for(int i=Math.Max(0,x);i<Math.Min(960,x+w);i++)covered[i,j]=true;
      }
      public bool Clear(){
         for(int j=97;j<350;j++)for(int i=105;i<855;i++)if(!covered[i,j])return false;
         return true;
      }
   }

 [STAThread]static void Main(string[] args){
   using(var w=new Surface()){
     if(args.Length==0){w.timer.Start();Application.Run(w);return;}
     if(args[0]!="--proof")throw new Exception("unknown mode");
     var a=Duel();var none=new Pad();
     a.Next(new Pad{Punch=true});for(int i=0;i<5;i++)a.Next(none);
     OK(a.Shield==72,"startup");a.Next(none);OK(a.Shield==61,"contact");
     for(int i=0;i<12;i++)a.Next(none);OK(a.Hits==1,"no repeat");
     a=Duel();a.Wind=1;a.High=true;a.Next(new Pad{Low=true});OK(a.Health==100&&a.FoeStun>0,"high duck");
     a=Duel();a.Wind=1;a.Next(new Pad{Low=true});OK(a.Health==87,"low punishes duck");
     a=Duel();a.Wind=9;a.Next(new Pad{Jump=true});for(int i=0;i<8;i++)a.Next(none);OK(a.Health==100&&a.FoeStun>0,"low jump");
     a=Duel();a.Next(new Pad{Dash=true});a.Next(none);a.Next(new Pad{Dash=true});OK(a.Cool==76,"dash cooldown");
     a.Next(new Pad{Pause=true});int before=a.Tick;a.Next(none);OK(a.Pause&&a.Tick==before,"pause freeze");
     a=Duel();a.Pressure=99;a.Tick=44;a.Next(none);OK(a.Over&&!a.Win,"pressure failure");
     a=Duel();a.Tick=5399;a.Next(none);OK(a.Over&&!a.Win,"timeout failure");
     var latch=new PadBuffer();a=Duel();
     latch.Collect(new Pad{Punch=true});latch.Collect(none);latch.Step(a,none);
     OK(a.Strike==22,"brief punch survives high refresh");
     for(int i=0;i<30;i++)latch.Step(a,none);
     OK(a.Hits==1&&a.Strike==0,"catch-up does not repeat buffered strike");
     latch.Collect(new Pad{Pause=true});latch.Step(a,none);latch.Step(a,none);OK(a.Pause,"brief pause toggled once");
     latch.Collect(new Pad{Pause=true});latch.Clear();latch.Step(a,none);OK(a.Pause,"blur discards pending input");
     latch.Collect(new Pad{Pause=true});latch.Step(a,none);OK(!a.Pause,"brief resume");
     var g=w.g;Art.Draw(g,w);w.img.Save("intro.png",System.Drawing.Imaging.ImageFormat.Png);g.Next(new Pad{Enter=true});bool snap=false;
     while(!g.Over){g.Next(g.Demo());if(!snap&&g.Wind==10){Art.Draw(g,w);w.img.Save("run.png",System.Drawing.Imaging.ImageFormat.Png);snap=true;}}
     OK(snap,"telegraph captured");OK(g.Win&&g.Links==3,"all three relays");
     Console.WriteLine("ticks="+g.Tick+" health="+g.Health+" pressure="+g.Pressure+" hits="+g.Hits);
     g.Next(new Pad{Reset=true});OK(g.Health==100&&!g.Over&&g.Wave==0,"reset");
     Inspect(w);Console.WriteLine(total+" checks passed");
   }
 }
}