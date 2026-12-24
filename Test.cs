using System;

class Test
{
    static void Check(bool pass) { if (!pass) throw new Exception("Check failed"); }
    static void Main()
    {
        foreach (var hz in new[]{ 60, 72, 90, 120, 144 })
        {
            float hp = 25;
            for(int t=0;t<10*hz;t++) hp = Vitals.Recover(hp,100,1f/hz,1);
            Check(Math.Abs(hp-35)<.01f);
        }
        Check(Vitals.Recover(100,200,1,1)==102);
        Check(Vitals.Recover(99.8f,100,1,1)==100);
        Check(Vitals.Recover(0,100,1,1)==0);
        Check(Vitals.Recover(50,100,0,1)==50);
        Check(Vitals.Recover(100,100,1,1)==100);
        Check(Vitals.Recover(50,100,1,0)==50 && Vitals.Recover(50,200,1,5)==60);
        Check(Vitals.Recover(49.5f,100,1,1,50)==50 && Vitals.Recover(50,100,1,1,50)==50 && Vitals.Recover(80,100,1,1,50)==80);
        Check(Vitals.Recover(10,200,1,1,50)==12 && Vitals.Recover(99.5f,200,1,1,50)==100 && Vitals.Recover(5,100,1,1,0)==5);
        Check(Vitals.Severity(1000,100)==1);
        Check(Vitals.Severity(0,100)==0);
        Check(Vitals.Severity(10,100)==Vitals.Severity(20,200));
        float volume=0, pitch=2;
        for(int loss=0;loss<=100;loss++)
        {
            float s = Vitals.Severity(loss,100);
            Check(Vitals.Gain(s)>volume && Vitals.Pitch(s)<pitch);
            volume = Vitals.Gain(s);
            pitch = Vitals.Pitch(s);
            if(loss==1 || loss==10 || loss==30 || loss==100)
                Console.WriteLine($"{loss}% loss: {volume:F2} gain, {pitch:F2} pitch");
        }
        Console.WriteLine("Regen and audio checks passed");
    }
}
