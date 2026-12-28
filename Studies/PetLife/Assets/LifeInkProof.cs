#if UNITY_STANDALONE
using System.Collections;
using UnityEngine;

namespace AlienPet.Abyss
{
    public sealed partial class LifeGame
    {
        IEnumerator InkSampleProof(){
            d.Age=4;d.Intro=true;m.Save();Go(Page.Home);
            for(int i=0;i<25;i++)yield return null;
            var original=ViewedForm();
            yield return Press(229,56);yield return Release(229,56);
            for(int j=0;j<15;j++)yield return null;
            Check(page==Page.Dye && inkSpecimen==null,"open new ink lab");
            Shot("try-e10");yield return null;
            yield return Press(321,48);yield return Release(321,48);
            for(int i=0;i<12;i++){
                int species=(i+4)%12;
                for(int j=0;j<25;j++)yield return null;
                Check(inkSpecimen!=null && ViewedForm().Species==species && pet.Wet.Active,"C preview "+species);
                Shot("sample-"+species);yield return null;
                yield return Press(347,144);yield return Release(347,144);
            }
            Check(ViewedForm().Species==4,"cycle right");
            yield return Press(43,144);yield return Release(43,144);
            for(int j=0;j<20;j++)yield return null;
            Check(ViewedForm().Species==3,"cycle left");
            yield return Press(108,614);
            for(int j=0;j<58;j++)yield return Press(195,414,false);
            yield return Release(195,414);
            for(int j=0;j<72;j++)yield return null;
            Check(!inkDraft.Empty && d.Ink.Empty && pet.OpaqueInk,"preview ink");
            Shot("preview-ocean");yield return null;
            yield return Press(295,760);yield return Release(295,760);
            for(int j=0;j<16;j++)yield return null;
            Check(page==Page.Dye && ViewedForm()==original && !pet.Wet.Enabled && d.Ink.Empty && !inkDraft.Empty,"return to own pet without saving");
            Shot("return");yield return null;
            yield return Press(321,48);yield return Release(321,48);
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Home && d.Album.Count==1 && d.Ink.Empty && ViewedForm()==original,"cancel sample");
            Debug.Log("PET_SAMPLE_INK_PASS 12 E10 bodies, both directions, opaque ink, return, cancel, original save");
        }

        IEnumerator InkProof(){
            d.Age=4;d.Intro=true;m.Save();Go(Page.Home);
            for(int i=0;i<25;i++)yield return null;
            Check(ViewedForm().Classic && d.Stage==0,"Google Play newborn");
            Shot("home");yield return null;
            yield return Press(229,56);yield return Release(229,56);
            Check(page==Page.Dye,"home shortcut");
            for(int i=0;i<12;i++)yield return null;
            Shot("natural");yield return null;
            yield return Press(50,614);yield return Press(32,230,false);yield return Release(32,230);
            Check(inkDraft.Empty,"off-body drag");
            // Every saved and previewed finish must keep the same opaque pass.
            for(int vial=0;vial<PetInkMix.Bottles;vial++){
                yield return Press(50+58*(vial%6),614+67*(vial/6));
                for(int j=0;j<53;j++)yield return Press(195,417,false);
                Check(inkDraft.Inks[0]==vial+1 && inkDraft.Valid,"vial "+vial);
                Check(pet.OpaqueInk,"surface "+vial);
                yield return Release(195,417);
                for(int j=0;j<84;j++)yield return null;
                for(int j=0;j<21 && pet.ClosedEyes>.1f;j++)yield return null;
                Shot("vial-"+vial);yield return null;
                yield return Press(164,772);yield return Release(164,772);
                Check(pet.OpaqueInk && inkDraft.Empty,"opaque reset "+vial);
            }
            for(int i=0;i<4;i++){
                int ink=new[]{0,2,6,4}[i];
                float x=195+(i%2==0?-38:38);
                yield return Press(50+58*(ink%6),614+67*(ink/6));
                for(int j=0;j<78;j++){
                    if(i==0 && j==56)Shot("inject");
                    yield return Press(x,418,false);
                }
                yield return Release(x,418);
                Check(pet.OpaqueInk && inkDraft.Inks[i]==ink+1 && inkDraft.Valid && d.Ink.Empty,"stroke "+i);
                for(int j=0;j<24;j++)yield return null;
                Shot("mix-"+(i+1));yield return null;
            }
            yield return Press(108,614);yield return Release(108,614);
            yield return Press(195,415);yield return Release(195,415);
            Check(inkDraft.Inks[0]==1 && InkSlot()==-1,"no silent replacement");
            yield return Press(158,542);yield return Release(158,542);
            yield return Press(195,415);yield return Release(195,415);
            Check(inkDraft.Inks[0]==2,"explicit replacement");
            yield return Press(63,772);yield return Release(63,772);
            Check(inkDraft.Inks[0]==1,"undo replacement");
            var painted=inkDraft.Copy();
            yield return Press(164,772);yield return Release(164,772);
            Check(inkDraft.Empty,"reset");
            yield return Press(63,772);yield return Release(63,772);
            Check(inkDraft.SameAs(painted),"undo reset");
            yield return Press(293,772);yield return Release(293,772);
            Check(page==Page.Home && d.Ink.SameAs(painted) && d.Album[0].Ink.Empty,"save independent skin");
            for(int j=0;j<24;j++)yield return null;
            Shot("home-ink");yield return null;
            yield return Press(229,56);yield return Release(229,56);
            yield return Press(164,772);yield return Release(164,772);
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Home && d.Ink.SameAs(painted),"cancel");
            for(int i=1;i<=PetLifeModel.MaxStage;i++){
                PrepareMolt();Check(m.Evolve() && d.Stage==i,"evolve "+i);
                Check(!ViewedForm().Classic && ViewedForm().Stage==i-1,"growth grade "+i);
                Check(pet.OpaqueInk && d.Ink.SameAs(painted) && d.Album[i].Ink.SameAs(painted),"keep ink "+i);
                Go(Page.Album);
                for(int j=0;j<18;j++)yield return null;
                Shot("E"+i+"-mix");yield return null;
                Go(Page.Dye);yield return null;
                yield return Press(164,772);yield return Release(164,772);
                for(int j=0;j<22;j++)yield return null;
                Shot("E"+i+"-natural");yield return null;
                Go(Page.Home);yield return null;
            }
            Check(!m.Ready && !m.Evolve(),"apex limit");
            Go(Page.Evolve);yield return null;
            Shot("apex");yield return null;
            yield return Press(195,604);yield return Release(195,604);
            Check(pairedPhoto && album==10 && earlier==0,"then and now");
            for(int j=0;j<16;j++)yield return null;
            Shot("then");yield return null;
            Go(Page.Dye);
            yield return Press(164,772);yield return Release(164,772);
            yield return Press(293,772);yield return Release(293,772);
            Check(d.Ink.Empty && d.Album[10].Ink.SameAs(painted),"reset only live");
            Go(Page.Album);yield return null;
            yield return Press(283,751);yield return Release(283,751);
            Check(page==Page.Dye,"album access at E10");
            for(int j=0;j<14;j++)yield return null;
            yield return Press(282,681);
            for(int j=0;j<68;j++)yield return Press(195,406,false);
            yield return Release(195,406);
            for(int j=0;j<92;j++)yield return null;
            Check(inkDraft.Inks[0]==11 && pet.OpaqueInk,"E10 galaxy hit");
            Shot("E10-galaxy");yield return null;
            yield return Press(39,48);yield return Release(39,48);
            Check(page==Page.Album && d.Ink.Empty,"album back");
            Debug.Log("PET_INK_PASS E0-E10, direct hits, four slots, fifth replacement, undo, reset, cancel, commit, album, portrait");
        }
    }
}
#endif
