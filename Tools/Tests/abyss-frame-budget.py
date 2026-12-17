"""Exercise the actual study's frame policy with synthetic frame intervals."""
from pathlib import Path
from subprocess import run
from tempfile import TemporaryDirectory

source = (Path(__file__).resolve().parents[2] / "Studies/AbyssPlay/Assets/AbyssBudget.cs").read_text()
declarations = source[source.index("        public static bool Baseline"):source.index("        public static int PortraitPixels")]
observe = source[source.index("        public static void Observe"):source.index("\n    }\n\n    // An opt-in")]
runner = """
using System;
class Application { public static int targetFrameRate=60; public static bool isFocused=true; }
class TestBudget {
""" + declarations + observe + """
    static void Send(int count,float ms,bool rest=true) {
        for(int i=0;i<count;i++) Observe(ms*.001f,rest);
    }
    static void Check(bool low,int fps,string why) {
        if(Economy!=low||Application.targetFrameRate!=fps)throw new Exception(why);
        Console.WriteLine("PASS "+why);
    }
    static void Main(){
        Send(600,35);Check(false,60,"desktop unaffected");
        Mobile=true;
        Application.isFocused=false;Send(600,35);
        Application.isFocused=true;Send(600,300);Check(false,60,"background and pauses excluded");
        for(int i=0;i<3;i++){Send(6,24); Send(114,16);}
        Check(false,60,"exactly 5 percent does not downgrade");
        Send(120,28);Check(false,60,"one slow window is tolerated");
        Send(360,28,false);Check(false,60,"hold quality during drag or flight");
        Send(1,28);Check(true,60,"lower grid only after resting");
        Send(12*120,16);Check(false,60,"restore grid after 12 steady windows");
        Send(4*120,30);Check(true,60,"allow recovery before limiting fps");
        Send(120,30);Check(true,30,"sustained load limits presentation to 30");
        Send(20*120,16);Check(true,30,"no repeated toggles after limiting");
    }
}
"""
with TemporaryDirectory() as folder:
    cs = Path(folder) / "TestBudget.cs"
    cs.write_text(runner)
    run(["mcs", "-warn:0", cs], check=True)
    run(["mono", cs.with_suffix(".exe")], check=True)
