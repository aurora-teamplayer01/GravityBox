// Contact sheets for the actual 720 x 1440 Unity captures. Run from repo root.
// swift Tools/Tests/PetCareSheet.swift
import AppKit
import Foundation

let root = URL(fileURLWithPath: FileManager.default.currentDirectoryPath)
let captures = root.appendingPathComponent("Artifacts/PetLifeRuns/care-forms")
let report = root.appendingPathComponent("Docs/Verification/COghePetLife/CareEvolution")
let temporary = root.appendingPathComponent("Artifacts/PetCareImprint")
for dir in [report, temporary] { try FileManager.default.createDirectory(at:dir,withIntermediateDirectories:true) }

let last = FileManager.default.fileExists(atPath: captures.appendingPathComponent("species-3-type-4-e10.png").path) ? 10 : 9
let palette = [0xFFB65D,0x74E9FF,0xB5F465,0xFF95C4,0xC1B3FF,0xF5FAFF]
let names = ["Ăn no","Sạch sẽ","Năng lượng","Vui vẻ","Cân bằng","Cùng xuất phát"]
let actions = ["Phồng má rồi nuốt ực","Ngắm mình rồi rũ nước","Lấy đà, nhún bật hai lần","Nghiêng má, thả tim","Cúi chào, xoè mào","Một COghe dòng Kraken"]
let body = ["Sừng cuộn, má tròn","Mang rủ như giọt nước","Vây nhọn vươn cao","Đôi râu hình trái tim","Mào ngọc, đốm sao","Trước lần tiến hoá cuối"]
let family = ["Titan","Leviathan","Eclipse","Kraken","Mantis","Behemoth","Spectre","Stag","Watcher","Manta","Hydra","Swarm"]
func ink(_ hex:Int)->NSColor {
    NSColor(srgbRed:CGFloat(hex>>16)/255,green:CGFloat((hex>>8)&255)/255,blue:CGFloat(hex&255)/255,alpha:1)
}
let paper = 0x091824, soft = 0xABC4D1, white = 0xF3F9FF, mint = 0x74F2CF
func box(_ x:Int,_ y:Int,_ w:Int,_ h:Int,_ fill:Int,_ radius:Int=0){
    ink(fill).setFill()
    NSBezierPath(roundedRect:NSRect(x:x,y:y,width:w,height:h),xRadius:CGFloat(radius),yRadius:CGFloat(radius)).fill()
}
func label(_ s:String,_ x:Int,_ y:Int,_ pt:CGFloat,_ c:Int=white,_ weight:NSFont.Weight = .semibold, center:Bool=false){
    let font=NSFont.systemFont(ofSize:pt, weight:weight)
    let attrs:[NSAttributedString.Key:Any]=[.font:font,.foregroundColor:ink(c)]
    let str=s as NSString
    let off=center ? str.size(withAttributes:attrs).width/2 : 0
    str.draw(at:NSPoint(x:CGFloat(x)-off,y:CGFloat(y)),withAttributes:attrs)
}
func cell(_ id:Int,_ kind:Int,_ stage:Int,_ x:Int,_ y:Int,_ width:Int,_ height:Int,_ radius:CGFloat=17){
    let file=captures.appendingPathComponent("species-\(id)-type-\(kind)-e\(stage).png")
    let photo=NSImage(contentsOf:file)!
    photo.size=NSSize(width:720,height:1440)
    let dst=NSRect(x:x,y:y,width:width,height:height)
    let cropHeight:CGFloat=CGFloat(height)*660/CGFloat(width)
    let src=NSRect(x:30,y:1440-957,width:660,height:cropHeight)
    NSGraphicsContext.saveGraphicsState()
    NSBezierPath(roundedRect:dst,xRadius:radius,yRadius:radius).addClip()
    photo.draw(in:dst,from:src,operation:.copy,fraction:1,respectFlipped:true,hints:nil)
    NSGraphicsContext.restoreGraphicsState()
}
func sheet(_ name:String,_ w:Int,_ h:Int,_ render:()->Void) throws {
    let bm = NSBitmapImageRep(bitmapDataPlanes:nil,pixelsWide:w,pixelsHigh:h,bitsPerSample:8,samplesPerPixel:4,hasAlpha:true,isPlanar:false,colorSpaceName:.deviceRGB,bytesPerRow:0,bitsPerPixel:0)!
    let gc=NSGraphicsContext(bitmapImageRep:bm)!
    NSGraphicsContext.saveGraphicsState()
    NSGraphicsContext.current=NSGraphicsContext(cgContext:gc.cgContext,flipped:true)
    let flip=NSAffineTransform()
    flip.translateX(by:0,yBy:CGFloat(h));flip.scaleX(by:1,yBy:-1);flip.concat()
    NSGraphicsContext.current!.imageInterpolation = .high
    box(0,0,w,h,paper)
    render()
    NSGraphicsContext.restoreGraphicsState()
    let layer = name.hasSuffix("png")
    let url=(layer ? temporary : report).appendingPathComponent(name)
    try bm.representation(using:layer ? .png:.jpeg,properties:[.compressionFactor:0.94])!.write(to:url)
}
func header(_ title:String,_ detail:String){
    label("COghe    /    PET LIFE                                         UNITY    ·    macOS",48,29,19,mint,.bold)
    label(title,46,64,46,white,.heavy)
    label(detail,49,129,25,soft,.medium)
}
for movie in [false,true] {
    try sheet(movie ? "home.png":"kraken.jpg",1600,1344){
        header(movie ? "Năm cách COghe chào chủ":"Cùng một Kraken E\(last-1), năm hình thái E\(last)",
            movie ? "Cùng mức no, sạch, năng lượng và niềm vui khi về Home. Lượt sau phát chậm ½ tốc độ." :
            "Cùng gen, cùng lịch tập. Chỉ đổi cách chăm trong kỳ cuối. Khi tiến hoá, cả bốn thanh đều đạt 95/100.")
        for k in 0..<6 {
            let i=(k+5)%6, x=48+k%3*508, y=192+k/3*566
            box(x,y,488,544,0x132D3D,24)
            let before=i==5
            if !movie || before {cell(3,before ? 4:i,before ? last-1:last,x+10,y+10,468,436)}
            let c=palette[i]
            label("E\(before ? last-1:last)",x+23,y+458,22,c,.bold)
            label(names[i],x+78,y+453,28,white,.bold)
            label(movie ? actions[i]:body[i],x+78,y+496,22,soft,.medium)
            box(x+24,y+500,30,5,c,2)
        }
    }
}
func grid(_ name:String,_ rows:[(Int,Int)],_ title:String,_ subtitle:String) throws {
    try sheet(name,1892,272+rows.count*316){
        header(title,subtitle)
        for i in 0..<5{
            label(names[i],355+i*330,186,28,palette[i],.bold,center:true)
            box(196+i*330,232,318,4,palette[i],2)
        }
        for (j,row) in rows.enumerated(){
            let y=248+j*316
            let tag=name=="species.jpg" ? family[row.0] : "E\(row.1)"
            label(tag,40,y+128,tag.count>7 ? 24 : 31,white,.bold)
            for i in 0..<5 {cell(row.0,i,row.1,196+i*330,y,318,304)}
        }
    }
}
try grid("stag.jpg",(1...last).map{(7,$0)},"Từ mầm nhỏ đến Stag trưởng thành","Mỗi cột duy trì một cách chăm qua các kỳ. Cả năm cùng gen và cùng lịch tập.")
try grid("species.jpg",(0..<12).map{($0,last)},"12 dòng tiến hoá ở E\(last)","Trong mỗi hàng, năm COghe cùng gen và cùng lịch tập. Mỗi cột là một kiểu chăm sóc.")
