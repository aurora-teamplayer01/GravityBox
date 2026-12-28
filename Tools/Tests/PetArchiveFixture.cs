// Build an authentic pre-v15 prefix from an isolated test profile. Callers
// remove their version-specific trailers, then sign the resulting byte array.
using System;
using System.IO;
using AlienPet.Abyss;

static class PetArchiveFixture {
    internal const int LegacyRooms=30;
    // The v1–20 archive, migration, XP and rotation regression matrices below
    // exercise returning households. The current onboarding + full 10-molt
    // path is exercised independently by PetGlassIntro and PetGrowth.
    internal static bool StartPriorHousehold(PetLifeModel m){
        if(!m.StartGlassStory())return false;
        m.Data.Paced=false;
        return m.Save();
    }
    // A synthetic v1–11 fixture predates the room roster entirely.
    internal static void KeepOriginalRooms(PetState p){
        const int count=PetLifeModel.FirstCampaignLength;
        p.Rotation%=count;
        p.LastRevisit%=count;
        p.CampaignAccess&=(1L<<count)-1;
        for(int i=count;i<PetLifeModel.CampaignLength;i++){
            p.SetCampaignClears(i,0);
            p.BestStars[i]=0;
        }
    }
    internal static byte[] OldXP(byte[] save,PetState p,int version,int? overrideXP=null){
        int offset;
        using(var reader=new BinaryReader(new MemoryStream(save))){
            reader.ReadInt32();
            if(reader.ReadInt32()!=16)throw new InvalidDataException("Unexpected fixture version");
            reader.ReadInt64();
            reader.ReadString();
            offset=(int)reader.BaseStream.Position+3*sizeof(int)+3*sizeof(bool)
                +8*sizeof(double)+(4+8+8)*sizeof(long);
        }
        if(BitConverter.ToInt64(save,offset)!=p.XP)throw new InvalidDataException("XP offset");
        long start=PetLifeModel.FloorXP(p.Level);
        int width=version<6?10:2;
        long value=p.Level<3?p.XP:
            30L+40L*(p.Level-3)+40L*(p.XP-start)/(PetLifeModel.FloorXP(p.Level+1)-start);
        int xp=overrideXP??checked((int)(value-value%width));
        int booster=save.Length-32-(p.Run?.AirStop>0?1:0)-5*LegacyRooms-2;
        if(save[booster+1]!=LegacyRooms)throw new InvalidDataException("Room roster");
        var result=new byte[save.Length-sizeof(int)-1];
        Array.Copy(save,result,offset);
        BitConverter.GetBytes(xp).CopyTo(result,offset);
        Array.Copy(save,offset+sizeof(long),result,offset+sizeof(int),booster-offset-sizeof(long));
        Array.Copy(save,booster+1,result,booster-sizeof(int),save.Length-booster-1);
        return result;
    }
}
