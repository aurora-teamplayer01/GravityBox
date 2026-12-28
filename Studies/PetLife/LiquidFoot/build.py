"""Build the optional macOS contact study in its own disposable Unity project."""
from pathlib import Path
import sys

here = Path(__file__).resolve().parent
root = here.parents[2]
builder = root / 'Tools/build-pet-life.py'

def replace(text, old, new):
    if text.count(old) != 1:
        raise RuntimeError("Review the staging hook for " + old)
    return text.replace(old, new)

def install(cache):
    game = cache / "Assets/PetLife"
    abyss = cache / "Assets/AbyssPlay"
    def patch(path, old, new):
        path.write_text(replace(path.read_text(), old, new))
    for script in here.glob("*.cs"):
        (game / script.name).write_bytes(script.read_bytes())
    patch(game/"Editor/LifeBuild.cs", '"house.suri.coghe.petlife"', '"house.suri.coghe.liquidstudy"')
    # The study opens on the portrait stage and never loads a Glass room.
    patch(game/"Editor/LifeBuild.cs", 'new string[LifeGame.Rooms.Length+1]', 'new string[1]')
    patch(game/"Editor/LifeBuild.cs", 'i<LifeGame.Rooms.Length;i++', 'i<scenes.Length-1;i++')
    patch(game/"LifeGame.cs", 'else if(Array.IndexOf(Environment.GetCommandLineArgs(),"-pet-evolution-preview")>=0){', 'else if(LaunchContactStudy()){')
    patch(game/"LifeAtlas.cs", 'ui.Text(a.Story,195,586,14,White,true);', 'SelectSole();')
    patch(game/"LifeAtlas.cs", 'time=2f;lifeTime=.8f;', 'if(!movingShot){time=2f;lifeTime=.8f;if(freezeSole)dt=0;}')
    patch(game/"LifeMotion.cs", 'pet.Paint(stage,lifeTime,dt,dna,true);',
          'if(probeField)TimeField(stage,dna);else pet.Paint(stage,lifeTime,dt,dna,true);')
    patch(abyss/"LiquidField.cs", 'internal sealed class LiquidField', 'internal sealed partial class LiquidField')
    patch(game/"LifeProof.cs", 'atlas!=null?AtlasProof():', 'atlas!=null?Footage():')

if __name__ == '__main__':
    if sys.argv[1:] not in ([], ['--stage'], ['--warm']):
        sys.exit("Only macOS, --stage or --warm is supported.")
    source = builder.read_text()
    source = replace(source, 'b.stage(opt.warm,opt.android or opt.ios)', '''
b.cache = root / 'Artifacts/LiquidFootUnity'
b.output = root / 'Builds/COgheLiquidFoot/COghe.app'
b.stage(opt.warm,False)''')
    source = replace(source, 'if opt.stage:print(b.cache)', '''if not opt.warm: install(b.cache)
if opt.stage:print(b.cache)''')
    source = source.split("        preview=b.output.parent/'COghe - Fresh Start.command'")[0]
    source += '        print(b.output)\n'
    exec(compile(source, str(builder), 'exec'), dict(__file__=str(builder), __name__='__main__', install=install))
