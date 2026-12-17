using System;
using UnityEngine;

namespace AlienPet.Abyss
{
    // A reversible preview of recorded histories. Only the lab selector persists.
    // Changing course deliberately replays the same birth with a different history.
    internal sealed class SpecimenSet
    {
        public static readonly string[] Names={"Ironjaw","Skyray","Inkbloom","Bastion","Stormhorn",
            "Inkclaw","Cragback","Silkwing","Tideguard","Spiralight","Eclipse"};
        public int Number, Course, Care, Stage, Mix;
        public bool CanMix => Stage > 0 && Course < 4;
        public Lineage Pet {get;private set;}
        public string Name=>Stage==0?"Hatchling":Names[Pet.Family];
        const string Key="EvolutionStudy.species.v1";
        readonly bool testing;
        string root;
        string practices="";
        public bool Modified=>practices.Length>0;
        public void ClearPractice()=>practices="";
        public void Practice(int skill){
            if(Stage==0||skill<0||skill>3)return;
            practices+=(char)('A'+(Stage-1)*4+skill);
            Apply();
        }
        public SpecimenSet(bool qa){
            testing=qa;
            root=qa?"000000000000000000000000":PlayerPrefs.GetString(Key+".root","");
            if(!qa){
                practices=PlayerPrefs.GetString(Key+".practice","");
                foreach(var c in practices)if(c<'A'||c>'A'+35){practices="";break;}
            }
            if(root.Length!=24 || !System.Text.RegularExpressions.Regex.IsMatch(root,"^[a-f0-9]+$"))root=Guid.NewGuid().ToString("N").Substring(0,24);
            int Read(string name,int initial,int high){
                if(qa)return int.TryParse(Environment.GetEnvironmentVariable("ABYSS_PLAY_"+name),out int n)?
                    Mathf.Clamp(n,0,high):initial;
                return Mathf.Clamp(PlayerPrefs.GetInt(Key+name,initial),0,high);
            }
            Number=Read("NUMBER",0,999999);
            Course=Read("COURSE",qa?7:0,11);
            Stage=Read("STAGE",9,9);
            Care=Read("CARE",0,3);
            Mix=Read("MIX",3,3);
            Apply();
        }
        public void Apply(){
            string seed=root+Number.ToString("x8");
            Pet=CanMix ? StudyHistory.FocusPreview(seed,Course,Mix,Care,Stage,practices)
                       : StudyHistory.Breed(seed,Course,Care,Stage,practices);
            if(testing)return;
            PlayerPrefs.SetString(Key+".root",root);
            PlayerPrefs.SetInt(Key+"NUMBER",Number);
            PlayerPrefs.SetInt(Key+"COURSE",Course);
            PlayerPrefs.SetInt(Key+"STAGE",Stage);
            PlayerPrefs.SetInt(Key+"CARE",Care);
            PlayerPrefs.SetInt(Key+"MIX",Mix);
            PlayerPrefs.SetString(Key+".practice",practices);
            PlayerPrefs.Save();
        }
    }
}
