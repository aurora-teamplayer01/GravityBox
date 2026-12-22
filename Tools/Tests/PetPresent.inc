// Injected only in the instrumented iOS export. Use the drawable's actual
// display timestamp on the same clock as the Unity-side frame markers.
#include <atomic>
#include <mutex>
#include <cstdio>
#include <mach/mach.h>
static std::atomic<bool> petRecording(false);
static std::mutex petLock;
struct PetTick{int phase,stage,branch,verts,target,eco,gc;float clock;double t,cost;};
struct PetSpot{int stage,branch,thermal,power;double t,mb;};
static PetTick* petLoop;
static double* petShown;
static const int petMarkerLimit=256; // 12 families × 11 stages now require 132 markers.
static PetSpot petMarkers[petMarkerLimit];
static const int petLimit=40000;
static int petFrames,petPresents,petPoints,petW,petH,petTex,petMode,petDiscard;
static NSString* PetResultPath(){return [NSSearchPathForDirectoriesInDomains(NSDocumentDirectory,NSUserDomainMask,YES).firstObject stringByAppendingPathComponent:(petMode==4?@"PetMiniTiming.csv":petMode==2?@"PetAtlasTiming.csv":@"PetLifeTiming.csv")];}
extern "C" double PetNow(){return CACurrentMediaTime();}
extern "C" void PetStart(int w,int h,int texture,int mode){
    petW=w;petH=h;petTex=texture;petMode=mode;
    petLoop=new PetTick[petLimit];petShown=new double[petLimit];
    [@"# running\n" writeToFile:PetResultPath() atomically:YES encoding:NSUTF8StringEncoding error:nil];
    petRecording=true;
}
static void PetPresented(id<MTLDrawable> d){
    if(!petRecording.load())return;
    [d addPresentedHandler:^(id<MTLDrawable> done) {
        std::lock_guard<std::mutex> lock(petLock);
        if(!petRecording.load())return;
        double t=done.presentedTime;
        if(t>0 && petPresents<petLimit)petShown[petPresents++]=t;
        else petDiscard++;
    }];
}
extern "C" void PetFrame(int phase,int stage,int branch,float clock,double t,double cost,int verts,int target,int eco,int gc){
    if(petFrames<petLimit)petLoop[petFrames++]={phase,stage,branch,verts,target,eco,gc,clock,t,cost};
}
extern "C" void PetMark(int stage,int branch){
    task_vm_info_data_t info={};
    mach_msg_type_number_t count=TASK_VM_INFO_COUNT;
    double footprint=0;
    if(task_info(mach_task_self(),TASK_VM_INFO,(task_info_t)&info,&count)==KERN_SUCCESS)footprint=info.phys_footprint/1048576.;
    NSProcessInfo* pi=NSProcessInfo.processInfo;
    if(petPoints<petMarkerLimit)petMarkers[petPoints++]={stage,branch,(int)pi.thermalState,(int)pi.lowPowerModeEnabled,PetNow(),footprint};
}
extern "C" void PetFlush(int status){
    {std::lock_guard<std::mutex> lock(petLock);petRecording=false;}
    const char* phases[]={"settle","home","reveal","touch","repeat","end","orbit","feed","egg","menu","smash","candy","bridge","dive","mini"};
    NSString* path=PetResultPath();
    NSString* tmp=[path stringByAppendingString:@".tmp"];
    FILE* f=fopen(tmp.fileSystemRepresentation,"w");
    if(!f)return;
    fprintf(f,"# mode=%s screen=%dx%d texture=%d samples=%d presented=%d discarded=%d\n",petMode==4?"mini":petMode==3?"mobile":petMode==2?"atlas":petMode?"apex":"full",petW,petH,petTex,petFrames,petPresents,petDiscard);
    for(int i=0;i<petPoints;i++){
        const auto& m=petMarkers[i];
        fprintf(f,"T,%d,%d,%d\n# marker stage=%d branch=%d mono=%.7f footprintMiB=%.1f\n",m.stage,m.thermal,m.power,m.stage,m.branch,m.t,m.mb);
    }
    for(int i=0;i<petFrames;i++){
        const auto& a=petLoop[i];
        fprintf(f,"F,%s,%d,%d,%.4f,%.7f,%.2f,%d,%d,%d,%d\n",phases[a.phase],a.stage,a.branch,a.clock,a.t,a.cost,a.verts,a.target,a.eco,a.gc);
    }
    for(int i=0;i<petPresents;i++)fprintf(f,"P,%.7f\n",petShown[i]);
    fprintf(f,"# %s\n",status==1 && petFrames<petLimit && petPresents<petLimit?"complete":"interrupted");
    fclose(f);rename(tmp.fileSystemRepresentation,path.fileSystemRepresentation);
    delete[] petLoop;delete[] petShown;
}
