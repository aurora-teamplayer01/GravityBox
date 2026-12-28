# COghe Pet Life · Quảng cáo và trợ lực Campaign

**Bản Android 2.0.0 (13)** · [Ảnh kiểm thử](../../../Docs/Verification/COghePetLife/Live/review.html) · [Cấu hình và kết quả](../../../Docs/Verification/COghePetLife/Live/README.md)

Phạm vi Google Play hiện tại gồm 50 phòng, AdMob và Firebase. Chỉ bật từng dịch vụ khi người từ 18 tuổi chọn đồng ý. IAP tạm hoãn theo quyết định của chủ game, nên gói phát hành ẩn toàn bộ nút mua, khôi phục và đề nghị Remove Ads. Mô phỏng cũ vẫn dành riêng cho Ad Lab.

**[Thiết kế Campaign C21–30 · Kho hình dạng](../../../Docs/LevelDesign/COghe/PetFoundry/README.md)** · [Duyệt từng phòng](../../../Docs/LevelDesign/COghe/PetFoundry/review.html) · [Booster miễn phí từ C03](../../../Docs/LevelDesign/COghe/PetFoundry/EARLY.md) · [XP tăng theo phòng, chơi lại nhận ⅓](../../../Docs/LevelDesign/COghe/PetFoundry/BALANCE.md). Đã có trong Pet Life. [Bản chơi và kiểm thử](../../../Docs/Verification/COghePetLife/Foundry/README.md) · [Cơ quan trong Unity](../../../Docs/LevelDesign/COghe/PetFoundry/MECHANISMS.md).

## Ad Lab hiện tại · 30 phòng

[Hướng dẫn thử, giới hạn và kiểm tra](../../../Docs/Verification/COghePetLife/AdLab/README.md) · [Giao diện](../../../Docs/Verification/COghePetLife/AdLab/review.html) · [Bố trí trợ lực](../../../Docs/LevelDesign/COghe/PetFoundry/EARLY.md). Ad Lab chạy tại máy, dùng video mô phỏng và mua thử. Chưa gắn SDK quảng cáo hoặc thanh toán thật. Video, banner, xen kẽ và đề nghị mua chỉ dành cho hồ sơ người lớn đủ điều kiện.

**Tám vị trí video tự chọn** gồm nâng trợ lực tại bệ, nhân đôi Drops sau Campaign từ C04, nhân đôi Drops và tinh thạch sau luyện tập, thêm 30 năng lượng khi còn dưới 6, kết thúc giấc ngủ, tăng quà ngày từ 10 lên 20 Drops, hồi sinh ở bệ an toàn và giảm 5 phút ủ từ E5. XP và chỉ số luyện tập giữ nguyên. Mỗi video chỉ cấp quà sau khi xem đủ. Mở video nhân đôi sẽ hủy xen kẽ dự kiến ở màn kết quả đó.

**Trợ lực** có ngay khi đáp bệ từ C03. Từ C04, đứng yên 3 giây trên đúng bệ an toàn để mở bảng lựa chọn. Từ C06, người chơi còn lượt nâng miễn phí có thể chọn dùng lượt, xem video để dành lượt hoặc tiếp tục với trợ lực cơ bản. Không đợi thêm 5 giây. Các nâng cấp là 5 lần báo điểm đáp, 3 lớp khiên bổ sung hoặc tiêu hao 1/4 oxy gốc. Checkpoint luôn miễn phí.

**Tần suất** tối đa 8 video thưởng trong 24 giờ, tính cả video đóng sớm. Riêng booster tối đa 1 đề nghị mỗi vé, 3 video mỗi phiên và 6 video trong 24 giờ. Video booster đầu tiên trong 24 giờ qua được miễn khoảng cách với quảng cáo toàn màn trước. Sau đó cần 90 giây chơi chủ động kể từ quảng cáo toàn màn gần nhất. Vẫn áp dụng giới hạn chung và riêng cho lần đầu.

## Bản duyệt 02 · Tài liệu lịch sử

Các mục 1–8 bên dưới lưu đề xuất ban đầu cho 20 phòng và các phương án từng được cân nhắc. Những mô tả như nạp 5 giây, ẩn video khi còn lượt miễn phí hay dừng thử video bỏ ngủ thuộc bản cũ. Để thử bản hiện tại, dùng hướng dẫn Ad Lab ở trên.

**Mốc của bản 02** · 22/12/2026 · GDD 1.8 · `codex/coghe-pet-life` · commit `22b69d59`. [Mở mô phỏng](index.html) · [Kế hoạch 01](../MONETIZATION.md) · [Tải bản duyệt HTML](COghe-Campaign-Ads.html). Có thể tạo lại tệp duyệt bằng `python3 PLANS/pet-life/campaign-ads/export.py PLANS/pet-life/campaign-ads/COghe-Campaign-Ads.html` từ thư mục gốc với Python Markdown 3.7.

## 1. Chốt thử nghiệm

| Mong muốn | Quy tắc thử đề nghị | Lý do |
|---|---|---|
| Banner thường trực ở đáy | Chung một vùng đáy cho người lớn đủ điều kiện từ C04. Giữ khi đổi các trang tương thích. Tự ẩn khi vùng chơi, chạm hoặc nội dung không còn an toàn | Game có thao tác kéo ra mép. Cần dành chỗ thật cho biển quảng cáo |
| Mỗi lượt Campaign từ C04 | Tạo một cơ hội xen kẽ khi hoàn tất một vé thắng C04–20, kể cả chơi lại. C01–03 miễn vĩnh viễn | Retry khi ngạt hoặc bị cắn giữ cùng vé, chưa kết thúc lượt |
| Sau hai bài Training | Sau lần hoàn thành bài số 2, 4, 6… tính trên cả bốn môn. Lưu số lẻ qua đổi phòng và mở lại app | Một lượt thưởng ×3 vẫn là một bài. Không đếm nhầm mini game Agility thành Campaign |
| Sau xen kẽ đầu tiên mời mua | Chỉ khi quảng cáo thực sự hiện và đã đóng, chờ trả focus và nhả tay rồi mở một lần. Giá thử $2.99 vĩnh viễn | Không chào mua khi chỉ có yêu cầu, lỗi tải, thoát trước khi hiện hoặc đóng video thưởng |
| Đợi tiến hoá | E1 chờ 15 giây, E10 chờ 1 giờ. Thời gian thật, chạy cả khi tắt app. Từ E5 có thể tự chọn xem để trừ 300 giây/lần | Mốc đầu đủ ngắn để xem bé biến đổi, không tiêu thời gian xem video dài hơn thời gian chờ |
| Nhặt booster và chờ 5 giây | Hưởng tác dụng cơ bản tức thì. Tự chọn nâng cấp ở bệ an toàn. A có 5 giây nạp năng lượng, B mở lựa chọn ngay. Cả hai cần bấm rõ ràng trước khi phát | Không đưa video vào giữa cú nhảy. Không tự mở quảng cáo khi đếm ngược xong |

**Phạm vi người dùng.** Thử trên người 18+ có điều kiện pháp lý, quyền riêng tư và cấu hình phù hợp với phiên bản phát hành. Người dưới 18, không rõ tuổi, từ chối hoặc lưu lỗi không khởi tạo SDK quảng cáo hay theo dõi. Không có popup mua trong luồng của trẻ. Cho người không nhận quảng cáo một tuyến lấy trợ lực bằng chơi, chi tiết ở mục 3. Mốc 18+ là giới hạn thận trọng của sản phẩm. Với bản phát hành riêng cho trẻ hoặc Apple Kids, đề xuất tắt ads toàn bộ và thẩm định riêng. Đối chiếu [Google Play Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en) và [Apple mục 1.3, 2.5.18, 3.1](https://developer.apple.com/app-store/review/guidelines/). Mã 4 của [Pet Life](../../../Studies/PetLife/Assets/LifeGame.cs) là từ chối khai tuổi, khác mã 4 người lớn trong [game cũ](../../../Assets/_Game/Venom/Runtime/Shop/COghePrivacy.cs).

## 2. Vì sao ưu tiên video trong Campaign

Game có 20 phòng. Một lịch mô phỏng tới E10 ghi nhận **183 lượt thắng Campaign và 182 lượt luyện**. Có thể gặp thử thách lặp lại trong hàng chục ngày. Tiến hoá chỉ có 10 lần và chủ yếu chờ ở 6 mốc cuối. [Dữ liệu lịch thử](../monetization/wallet.csv) cho thấy tiềm năng về số cơ hội. Chưa chứng minh người chơi sẵn lòng xem.

- [Refuel Games và AdMob](https://admob.google.com/home/resources/refuel-games-grows-ad-revenue-with-admob-rewarded-ads/) mô tả một trò đua xe cho nhận tài nguyên và booster qua video. Đây là tiền lệ cho việc thử phần thưởng có ích ngay trong lượt.
- [Deguci Games](https://admob.google.com/home/resources/deguci-games-boosts-arpdau-by-10-percentage-with-rewarded-video/) chọn các khoảng nghỉ tự nhiên khi thêm video tự nguyện. [Hướng dẫn thiết kế rewarded của AdMob](https://admob.google.com/home/resources/rewarded-ads-playbook/) khuyến nghị cân bằng lợi ích và doanh thu mua trong app. Không lấy tỷ lệ tăng doanh thu của các studio này gán cho COghe.
- Trong [tuyến QA Tide](../../../Docs/Verification/COghePetLife/Tide/README.md), quãng lặn liên tục dài nhất của C16–20 lần lượt là 1,24 / 1,47 / 1,47 / 2,54 / 2,54 giây. Oxy cơ bản là 5–7 giây. Cá có thể bắt đầu cắn khi tiếp xúc đủ lâu trong vùng sau khoảng 2,10 đến 1,44 giây. Người chơi mới có thể dừng lâu hơn. Cần phân biệt thua vì cá với thua vì thiếu khí trước khi bán cơ hội tăng oxy.
- [Vật lý bám](../../../Studies/PetLife/Assets/TankChamber.cs) chỉ cho 2,8–4,2 giây trên dải có hẹn giờ. [Ký sinh và cá](../../../Studies/PetLife/Assets/GlassWildlife.cs) gắn với vùng thật. [Khi mang 1/2/3 ký sinh](../../../Studies/PetLife/Assets/LifeReef.cs), tốc độ bật giảm 20/32/42%. Hệ quả thấy được ngay. Những vị trí này dễ giải thích giá trị của booster hơn một chỉ số bí ẩn.

**Thứ tự thử.** C17 thử bảo vệ khỏi cá, C12 thử tăng bám, C09 thử điểm chạm thùng. Ba trường hợp trả lời ba câu hỏi riêng về tránh mất công, có thêm thời gian thao tác và hiểu vật lý. Dùng các phòng đã có trước khi thêm sinh vật hay làm khó. Nếu không có nhu cầu thật, bỏ hoặc đổi trợ lực.

## 3. Luồng nhặt và dùng booster

### Ví dụ người chơi ở C17

1. Từ bệ P10 người chơi nhìn thấy vây cá và mép nước ở hướng tiếp theo. Trên gờ phụ gần bệ có một viên trong suốt chứa hình khiên và hạt sáng. Giữ trống đường nhảy bắt buộc tới P11. Chạm thân vào viên là nhặt, không thêm thao tác điều khiển COghe.
2. Bé nuốt viên và nháy mắt, sau lưng xuất hiện chấm sáng. Hiện ngắn *Glow lure · +0.6 s*. Miễn phí trì hoãn đợt đuổi đầu của đàn cá phía trước thêm 0,6 giây. Đã nhặt thì tiếp tục bật bình thường được ngay.
3. Chỉ khi bé đang đứng yên ở chỗ an toàn và chưa có thao tác kéo mới hiện thẻ nâng cấp nhỏ, không che quỹ đạo. Tự bỏ thẻ nếu người chơi bật đi. Chạm vào thẻ là mở bảng tuỳ chọn, chưa tính là đồng ý xem.
4. Ở bản A, lớp vỏ sáng dần trong 5 giây. Từ giây đầu có nút *Play with free boost*. Đủ 5 giây, nút *Watch 1 ad · Block 1 bite* sẵn sàng nếu có video. Luôn giữ lựa chọn tiếp tục miễn phí. Ở bản B bỏ khoảng nạp. Không bảo người chơi rằng video dài 5 giây.
5. Nếu xác nhận, chỉ mở video đã tải được. Khi có tín hiệu đủ thưởng thì phồng màng nước quanh bé. Bóng vỡ khi đỡ đúng một cú cắn, đẩy đàn cá tách ra và cho 1,2 giây rời vùng. Không làm bé tự phóng tới đích. Oxy vẫn giảm theo luật thường trong thời gian chơi. Nếu thoát video trước earned, vẫn giữ mồi sáng.
6. Trở về đúng tư thế, camera và vận tốc đã lưu, nhả chạm cũ, chờ người chơi chủ động tiếp tục. Nếu đã hiện video thì khi thắng **không có xen kẽ ở cuối vé này**, kể cả bỏ video giữa chừng. Không chào Remove Ads sau video thưởng.

**Khoảng chờ và đồng ý.** Video thưởng AdMob thông thường yêu cầu người chơi chủ động chấp nhận và biết rõ hành động, phần quà trước mỗi lần xem. Nhặt bằng va chạm có thể xảy ra ngoài ý muốn. Không dùng va chạm hay hết 5 giây làm tín hiệu đồng ý. Định dạng rewarded interstitial có quy tắc khác về màn giới thiệu và cơ hội từ chối, không chọn cho luồng đang chơi này. Xem [chính sách phần thưởng](https://support.google.com/admob/answer/7313578?hl=en). Mốc 5 giây do thiết kế đề xuất cũng khác điều kiện thoát quảng cáo dành cho trẻ trong [Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en).

### Trợ lực có giá trị ngay

| Trợ lực | Nhặt miễn phí | Sau 1 video đủ thưởng hoặc tích qua chơi | Phạm vi và đối trọng |
|---|---|---|---|
| Màng lọc | Chặn 1 ký sinh mới | Chặn tổng cộng 2 | Chỉ đề nghị nếu thực sự còn 2 con có thể gặp. Không thay viên thuốc, không chữa lượng đã bám. Không hồi sinh ký sinh để tiêu khiên |
| Thước ngắm | Dự báo hướng cú bật, điểm tiếp xúc đầu tiên trong 1 cú | Tổng cộng 3 cú | Chỉ hiện trong lúc kéo. Thùng hiển thị bên nhận lực, không kéo hộ. Không tiên đoán hoàn hảo cả tuyến, không mất lượt khi huỷ ngắm |
| Gel bám | Thêm 0,75 giây | Thêm tổng cộng 1,50 giây | Dải hẹn giờ tiếp theo, tính từ lần bám hợp lệ. Hết khi rời dải, không có tác dụng trên bề mặt trơn. Kính thường giữ nguyên |
| Mồi sáng và bọt khiên | Đàn cá mục tiêu chậm đuổi thêm 0,6 giây trong lần chạm vùng đầu | Giữ mồi sáng, đỡ thêm 1 cú cắn, có 1,2 giây rời vùng | Chỉ đàn cá tiếp theo được đánh dấu. Không chữa ngạt, không vô địch cả phòng |
| Bình khí dự phòng | Thêm 1 giây | Thêm tổng cộng 3 giây | Chỉ một lần lặn sau khi rời bệ. Chưa thử cùng khiên cá. Chỉ dựng nếu log chỉ ra rõ vấn đề ngạt |

**Tuyến nâng miễn phí** đề xuất một lần nâng toàn phần sau ba phòng khác nhau đã thắng, tối đa giữ một lần, áp dụng mọi nhóm kể cả offline. Tặng một lượt làm quen đầu tiên. Nếu còn lượt thì ưu tiên *Use free charge* và ẩn đề nghị xem. Nút dùng miễn phí cần người chơi chủ động bấm. Không bán lượt này và không gắn với lượt xem hay thao tác bên ngoài. Hồ sơ trẻ chỉ thấy đồ chơi và trợ lực trong game. Không dùng lời nhắc nhờ người lớn xem hoặc mua.

**Tần suất đề xuất ban đầu.** Mỗi vé tối đa một điểm mời video, chỉ hiện nếu tác dụng còn dùng được. Mỗi lượt chơi có thể nhận quà cơ bản. Tối đa 3 video booster/phiên, 6/24 giờ, cách nhau 90 giây chơi chủ động. Thử riêng giới hạn chung 8 video tự nguyện/24 giờ, tính cả tiến hoá, theo thời gian thực. Không có quảng cáo sẵn thì không bắt chờ, không tiêu lượt. Đã bấm từ chối thì không rủ lại khi Retry cùng vé. Đã nhận nâng cấp mà chưa dùng thì giữ qua Retry cùng vé. Đã tiêu thì không phục hồi bằng Retry. Kết thúc vé thì xoá quyền tạm thời. Báo phạm vi *This run* trước khi nhận.

**Nguyên tắc độ khó.** Người chơi ở chỉ số tối thiểu phải có đường qua và lấy trọn 3 sao kể cả không nhặt. Không hạ lực bật cơ bản, rút oxy, thu hẹp cửa hay tăng thù địch riêng đối với người từ chối ads. Không tự cộng sao, không nhân XP, không đổi thưởng 3 Drops. Thử thách mới phải cho cảm giác thắng nhờ thao tác tốt hơn.

## 4. Bố trí cơ quan, sinh vật và đường an toàn

Phạm vi là [20 phòng Pet Life](../../../Studies/PetLife/Assets/Training/README.md) với kéo ngược rồi thả, camera theo thân và khóa khi ngắm. Không sửa campaign Spatial 65 màn. Giữ nút, chốt, sao và vị trí cửa có sẵn. Kích thước dưới đây lấy từ [hồ sơ PetFlood](../../../Docs/LevelDesign/COghe/PetFlood) và [bảng bố trí bể](../../../Studies/PetLife/Assets/Editor/TankLayout.cs). P là chốt đếm từ 1, tọa độ mm từ đáy trái sau khi áp dụng hướng thực. Đây là mốc tham chiếu cho một hốc nhặt ở cạnh tuyến bay, chưa phải tọa độ đặt collider đã kiểm chứng.

| Phòng | Các bước và thay đổi đề nghị | Hỗ trợ hoặc giới hạn |
|---|---|---|
| C01 Glass House | Bật lên, nhận biết mặt kính và lỗ | Giữ sạch hoàn toàn |
| C02 Narrow Passage | Kéo ngược để chui khe thấp | Giữ sạch |
| C03 Spring Room | Nối các chốt trước khi bé đói | Giữ sạch |
| C04 Bank & Slide | Thử thước ở bệ trước cú trượt thấp, biểu diễn đường đi một lần | Miễn phí, không video. Chỉ xét xen kẽ sau khi thắng |
| C05 Glass Well | Cho thấy một ký sinh trên sàn và đường vòng | Tặng màng cơ bản. Giữ thuốc miễn phí |
| C06 Tailwind | Thử quạt thay đổi nhịp sau khi người chơi đã hiểu gió | Bệ nghỉ trước quạt. Cho xem hướng gió miễn phí |
| C07 Updraft | Hai ký sinh, người chơi tự chọn đường lên nhờ gió | Đặt màng ở bệ trước nguy cơ đầu. Chỉ nâng nếu còn hai mục tiêu |
| C08 Twin Spires | Lên tháp, xuống đáy đổi bên, né ký sinh trên vách | Màng cơ bản ở gờ trước vách phải. Không chặn đường đáy |
| C09 Cargo Climb | Gờ phải trước khi đẩy thùng sang trái | Thước 1 → 3 cú. Không tính nhát kéo huỷ, không có collider cạnh ray |
| C10 Reactor Run | Ghép thùng, đệm nảy và gió. Đặt cua máy ở nhánh phụ sau chốt, không vào khe thùng | Thước 1 → 3 cú. Không bật mí chốt tiếp theo |
| C11 Last Grip | Bệ P13 (3033,672) → vách phải P14 | Dạy gel miễn phí 0,75 giây |
| C12 Switch Sides | Bệ P14 (472,998) → vách P15 → P16 mở cửa | Gel 0,75 → 1,50 giây. Đặt lệch khỏi mặt P14 |
| C13 Crane Lift | Bệ P12 (3112,268) → thang P13 | Thước 1 → 3 cú. Không kích khi bệ di chuyển |
| C14 Rail Hop | Tay đòn P10 đi hết 2,15 giây → bệ P11 (390,592) → vách P12 | Thử cửa chớp ở lối phụ, gel cho vách kế tiếp |
| C15 Reverse Rail | Bệ P16 (2467,1458) → toa P17 sang phải | Thước 1 → 3 cú. Thấy vị trí đỗ, tự chọn lực |
| C16 Air Pocket | P3 (3129,634) ở bờ → P4 dưới nước | Mồi sáng miễn phí. Dạy dấu cảnh báo, không chặn lặn |
| C17 Deep Dive | P10 (2997,787) trước P11 có sao → P12 gần đàn cá thứ hai | Khiên một lần. Đề nghị khi còn trên bờ, không ở đáy |
| C18 Float Ferry | Hốc khí P7 (2394,116) trước lần lặn qua vách | Khiên cá. Sứa ở khoảng bên cạnh, không chắn trạm khí |
| C19 Siphon | P5 (2026,247) → đáy P6 dưới dòng hút | Ưu tiên khiên. Nếu ngạt phổ biến mới đổi thử bình khí |
| C20 High Tide | P6 (2909,122) → P7 trong bể ngược dòng → chốt cuối → cửa mái | Chỉ một khiên, không nhắc lần hai ở đàn cuối, giữ nguyên chuỗi van |

**Kiểm tra vị trí.** C12, C14, C16, C18 đã đảo chiều. Không lật lần nữa. Đối chiếu [sao](../../../Studies/PetLife/Assets/Training/StarTrail.cs) ở P2, P(floor(N/2)+1), P(N−1), với N là số chốt C11–20. Kiểm tra cả hai độ lệch 14 mm, toàn hành trình ray, đường thoát, từng viên thuốc và ký sinh. Dùng tâm thân quét đoạn liên tục thay vì đếm từng hạt. Tách giữa quà và cảm biến chốt ít nhất tổng hai bán kính nhận cộng biên sai số. Nếu không đủ chỗ hoặc không có bệ ổn định, đổi điểm hoặc bỏ đề nghị ở phòng đó.

### Bốn thử thách mới

| Cơ quan hoặc sinh vật | Cách nhận ra và điều khiển | Giải tay, sai lầm và cách phục hồi |
|---|---|---|
| Quạt thở · C06 | Lá quạt thu lại 0,7 giây trước mỗi đợt gió. Thử 1,4 giây gió và 2 giây lặng | Nhìn dải bụi, căn cú khi có gió. Lỡ nhịp rơi về bệ dưới. Không thay gió giữa cú đã khóa ngắm |
| Cua máy · C10 | Giơ càng, đèn hai bên co lại, khép lối phụ 0,9 giây rồi mở 2,4 giây | Canh nhảy qua hoặc vòng theo đường cũ. Không kẹp pet. Nếu thân còn trong vùng thì đợi tới khi trống mới đóng. Không tác động thùng |
| Cửa chớp · C14 | Sau khi tay đòn đỗ, đèn đếm nhịp mở lối nhặt sao phụ. Cửa có 2,5 giây mở, 1 giây nghỉ | P11 luôn an toàn. Đợi mở hoặc bám vách theo đường cũ. Không chặn mặt cảm biến P12. Không áp lực mua để tránh rơi |
| Sứa đèn · C18 | Viền sáng thu lại trước lúc phồng 0,8 giây. Dòng nước đẩy ngang một nhịp, không gây chết | Đi vòng, chọn lúc xẹp hoặc mượn dòng đẩy tới gờ. Giữ tuyến hồi khí. Không đẩy vào ổ cá và không kết hợp hai vùng nguy hiểm trên cùng đường bắt buộc |

Thông số nhịp là giá khởi điểm cho bản thử. Mỗi phòng chỉ thêm một luật mới. Phòng sau mới ghép lại luật đã hiểu. Kiểm thử ở 30 và 60 Hz, tuyến không dùng hỗ trợ trước. Sau khi đạt thử nghiệm chơi tay mới quyết định tăng độ khó. Chưa đổi hồ sơ đã duyệt hay xác nhận các cơ quan mới giải được.

## 5. Banner đáy và xen kẽ

### Layout đáy

**Có thể đặt một banner cố định phía dưới nhiều màn hình.** [Google đề xuất dành khoảng trống riêng](https://support.google.com/admob/answer/6275335?hl=en) và [cảnh báo về nút sát quảng cáo, chồng nội dung hoặc vuốt ngang quảng cáo](https://support.google.com/admob/answer/6275345?hl=en). [Anchored adaptive banner của Unity](https://developers.google.com/admob/unity/banner/anchored-adaptive) là lựa chọn để thử. Đây là quảng cáo ngoài khung tương tác của game.

- [PetUI](../../../Studies/PetLife/Assets/PetUI.cs) đang dựng giao diện 390 × 844 theo safe area. Nút Campaign ở [Home](../../../Studies/PetLife/Assets/LifeLab.cs) xuống tới y807, chỉ còn 37 đơn vị. [Records](../../../Studies/PetLife/Assets/LifeRecords.cs) xuống y819. [Training](../../../Studies/PetLife/Assets/LifeTrain.cs) bắt kéo gần đáy và có thể thả ngoài vùng. [Nút sau khi thắng](../../../Studies/PetLife/Assets/LifeContinue.cs) xuống y810. Gắn đè sẽ mất nút hoặc chạm nhầm.
- Dưới cùng là vùng hệ thống. Phía trên là banner tính bằng kích thước thật sau quy đổi đơn vị nền tảng, vùng đệm thụ động thử từ 16 dp/pt, rồi mới tới HUD. 16 là thông số thử, không phải bảo đảm tuân thủ. Dùng chung một khung nội dung cho camera, UI, hit-test, nhãn thế giới và vuốt. Giữ độ dài cú nhảy theo không gian điều khiển cũ.
- Dành sẵn chỗ khi vào màn. Quảng cáo tải trễ không được đẩy màn hình lên. Không dịch camera hoặc đổi tỷ lệ giữa nhát kéo. Popup mua hay video toàn màn phải ẩn banner thật. Khôi phục ở lần chuyển an toàn. Không tự làm mới bằng chuyển tab.
- **Được thử** ở Home, Album duyệt, trang danh sách, bản đồ, thành tích, màn thắng và phòng chăm có khu vực chạm tách rời. **Chỉ thử sau kiểm tra** ở màn đang chơi nếu mọi thao tác hợp lệ kể cả thả ra ngoài vẫn không chạm quảng cáo hoặc bị mất lệnh. Nếu chưa chứng minh được trên một tổ hợp thiết bị và màn thì tự ẩn. Mục tiêu mở rộng độ phủ theo thiết bị.
- **Ẩn** ở chọn tuổi, intro, C01–03, luồng hướng dẫn bắt buộc, thanh toán, consent, camera xuất ảnh, lúc nhập vai tiến hoá, đề nghị video, quảng cáo toàn màn, các trang thiếu chiều cao và mọi hồ sơ không đủ điều kiện. Không hiện cùng màn mời mua Remove Ads.

### Bộ đếm chung

Phân biệt **đến lượt xét** và **được phép hiện**. Google khuyến cáo tối đa một xen kẽ sau mỗi hai hành động, tránh hiện ngay sau lần vừa đóng và chỉ dùng lúc chuyển nội dung hợp lý. Không tính cử chỉ ngón tay thành nhiều hành động để lách tần suất. [AdMob về xen kẽ](https://support.google.com/admob/answer/6201362?hl=en) và [Google Play về quảng cáo gián đoạn](https://support.google.com/googleplay/android-developer/answer/9857753?hl=en).

1. Khi [Reward](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs) đã lưu thành công, tạo duy nhất một kết quả cho mã vé. Chụp loại vé trước khi xoá Run. Dùng `run.Campaign && run.Lesson >= 3` với chỉ số từ 0. Dùng mã hiển thị thay vì số scene S. Không đếm màn dạy, đoạn xem lại, thử lab, thua, bỏ lượt, Restart hoặc Retry.
2. Training tính 1 khi đã nhận đủ phần thưởng sau thao tác ở trang Bonus kể cả ×2, ×3. Kiểm tra `!run.Campaign` và loại legacy, QA, practice. Không dùng riêng `Skill == 1` vì bài Linh hoạt cũng có số 1. Lưu số lẻ qua phiên, đủ hai thì đặt về 0 ngay cả khi cơ hội bị bỏ qua.
3. Người chơi xem trọn thành tích trước. Khi rời màn kết quả, chỉ hiện ở khoảng chuyển được báo rõ, trước khi dựng phòng mới, không chèn khi đang bấm thưởng, thao tác với pet, mở cửa hàng hoặc giữa hướng dẫn. Lưu đích tiếp theo. Nếu không sẵn sàng thì đi tiếp ngay. Không bù ở lần sau.
4. Dùng chung ngưỡng thử **90 giây chơi chủ động kể từ lần quảng cáo toàn màn trước, ít nhất 2 hành động thực, tối đa 4 xen kẽ/phiên và 10/24 giờ**. Phiên mới khi vắng 30 phút. Không tính thời gian tắt màn hoặc đang xem quảng cáo. Vé đã hiển thị rewarded được bỏ xen kẽ. Cửa sổ 90 giây và số lần là giới hạn thử của sản phẩm, độc lập với điều kiện chính sách.
5. Tại lần xen kẽ đầu có impression và đã đóng, khi app ở foreground, nhả toàn bộ ngón và lớp quảng cáo biến mất, mở duy nhất một bảng **Remove Ads**. Nội dung *Remove banners and interstitials permanently. Rewarded videos stay optional.* Hai lựa chọn *Remove Ads · [giá store]* và *Not now*. Có dấu đóng. Chạm mới vào nút mua mới gọi xác nhận hệ thống. Từ chối đi thẳng tới nội dung đã chọn. Lưu dấu đã mời qua các phiên, dẫn tới Settings sau này. Khôi phục được, không bán nếu đã sở hữu hoặc Club còn hiệu lực. Nếu giá chưa sẵn sàng, không trì hoãn luồng để bật popup muộn.
6. Mô phỏng minh hoạ một phiên. Ví dụ C01–03 không hiện → C04 thắng hiện xen kẽ → đóng → mời mua một lần → luyện 1 bài, đổi môn và thắng bài thứ hai trong 60 giây thì bỏ cơ hội → đã qua 90 giây và đủ thao tác → thắng C05 xét tiếp. Người đã mua không hiện banner hoặc xen kẽ. Video tự chọn vẫn có nếu đủ điều kiện và không tắt gợi ý.

## 6. Chờ tiến hoá và giảm 5 phút

Thời gian chờ chỉ bắt đầu **sau khi người chơi đã đạt đủ điều kiện và xác nhận tiến hoá**. Mỗi video đủ thưởng trừ 300 giây. Không quảng cáo tự phát, không nối chuỗi tự động, không tăng ngày nuôi. Luôn có thể đóng app và chờ miễn phí.

| Đích | Thời gian | Lượt giảm tối đa ở mốc | Thời gian còn lại nếu dùng hết ngay, chưa tính thời gian thực trôi |
|---|---:|---:|---:|
| E1 | 15 giây | 0 | 15 giây |
| E2 | 30 giây | 0 | 30 giây |
| E3 | 1 phút 30 giây | 0 | 1 phút 30 giây |
| E4 | 3 phút | 0 | 3 phút |
| E5 | 6 phút | 1 | 1 phút |
| E6 | 10 phút | 2 | 0 |
| E7 | 15 phút | 3 | 0 |
| E8 | 25 phút | 3 | 10 phút |
| E9 | 40 phút | 3 | 25 phút |
| E10 | 60 phút | 3 | 45 phút |

- Có thể tích luỹ tối đa 15 lượt giảm trong hành trình của một cá thể theo bảng. Số lượt thực sẽ thấp hơn do thời gian tự trôi. Ở E6 và E7, sau mỗi video có thể chỉ còn dưới 5 phút cho lượt cuối. **Cho phép lựa chọn hoàn tất phần còn lại** nếu mốc có hạn mức, còn ít nhất 60 giây nhưng dưới 300 giây thì phải đổi chữ thành *Watch 1 ad · Finish now*, không hứa trừ đủ 5 phút. Đây là biến thể để thử riêng. Bản mô phỏng đang dùng quy tắc bảo thủ chỉ hiện nút khi còn ít nhất 300 giây.
- Đợt đầu sử dụng nút *Watch 1 ad · −5 min* khi còn đủ 300 giây và hạn mức. Với các mốc E6, E7, bảng là mức lý thuyết, không bảo đảm hoàn tất ngay. E1–E2 dành cho nhịp thở, trứng rung nhẹ và phản ứng khi vuốt. Tính 15 giây vào đoạn chuẩn bị rồi xem nghi thức, không cộng hai màn đếm chờ liên tiếp.
- Không chiếm cả buổi chơi. Trong lúc ủ có thể xem Album, sắp xếp phòng và chơi thử vô thưởng. Khi bộ đếm xong thì xuất hiện *Ready to hatch*. Chờ người chơi quay lại và chạm mới chạy đoạn vỡ trứng, mọc chi và lộ dáng. Không chen quảng cáo hoặc mời mua khi đang xem.
- Trong ủ, dừng hao nhu cầu và khóa phát sinh XP, biến thiên gene, cộng mốc ngày và tiêu năng lượng của lượt thật. Không gộp với ngủ. Chỉ miễn hao cho thời gian ủ thật sự, hết giờ thì tính phần thời gian vắng sau đó riêng, vẫn tôn trọng tiến hoá đã xác nhận. Nếu người chơi ghét ngừng hoạt động lâu, thử thời gian E8–10 ngắn hơn trước khi thêm quảng cáo.

### Bảo toàn cá thể

Hàm [Evolve](../../../Studies/PetLife/Assets/Model/PetLifeModel.cs) hiện tạo ký ức, trừ tài nguyên và mở cấp ngay. [Stage](../../../Studies/PetLife/Assets/Model/PetState.cs) bằng số ký ức trong Album trừ 1. Thêm một đồng hồ sau khi gọi hàm này sẽ lộ hình thái và mở khoá sớm.

Đề xuất tách giao dịch chuẩn bị và hoàn tất. Khi xác nhận, chụp kết quả gene, lịch sử chăm, màu mực, trạng thái cũ và chi phí vào hồ sơ đang ủ có ID riêng. Trừ tài nguyên và ghi cùng một lần lưu. Chưa ghi thêm ký ức công khai. Khi đủ giờ, chỉ thêm ký ức, mở quà và xoá dữ liệu kỳ cũ một lần. Không xét lại sức khoẻ và không thu tiền lần hai. Có cờ chờ xem nghi thức riêng để chơi lại sau sự cố. Khi rút ngắn, chỉ giảm ngày giờ kết thúc trên ID hiện còn hợp lệ. Không chuyển quyền đã đến muộn sang E tiếp theo. Mỗi giao dịch earned chỉ dùng một lần. Giữ nguyên hai thế hệ tệp lưu, kiểm tra di trú và giới hạn 16 KiB [PetArchive](../../../Studies/PetLife/Assets/Model/PetArchive.cs).

## 7. Doanh thu giả định và cách thử

[Bảng tính](index.html#cash) cho đổi số người chơi, tỷ lệ có video, quyết định xem, mức phí và số lượt. Không có dữ liệu trực tiếp từ AdMob của Pet Life. Không đồng nhất người cài với người chơi hàng ngày. Kịch bản so với kế hoạch 01 đã thay đổi tần suất và vị trí.

### Trường hợp cơ sở trong 30 ngày

- 10.000 người chơi mỗi ngày, 25% đủ điều kiện quảng cáo → 2.500 người/ngày. Mỗi người trung bình mở 2,4 vé C04+ mỗi ngày. Không đếm phòng hướng dẫn và Retry. Tổng 180.000 vé.
- Giả định 50% vé có nhặt và đề nghị hợp lệ sau lọc, 80% có video sẵn → 72.000 đề nghị. Giả định 30% đồng ý, 95% trong số đó hiện được và 85% số đã hiện đủ thưởng → 21.600 đồng ý, 20.520 lượt hiện, 17.442 lượt cấp. Doanh thu tính trên lượt hiện và eCPM thực nhận. Quà tính theo earned.
- Xen kẽ Campaign tính trên vé chưa hiện video, 75% thắng, 98% chưa có quyền miễn và 40% qua hạn mức, thời gian, đủ hành động, tải và hiển thị. Luyện tập giả định 2 bài xong/người đủ điều kiện/ngày, chia 2, rồi áp tỷ lệ chưa miễn và tỷ lệ hiển thị. Banner bình quân 3 lượt hiện thực tế/người chưa miễn/ngày. Tiến hoá 0,04 cơ hội/người đủ điều kiện/ngày, 60% chọn rút ngắn, cùng xác suất có sẵn và hiện. Không cộng quyền lợi IAP vào bảng này.

| Vị trí | eCPM giả định | Thu 30 ngày |
|---|---:|---:|
| Video nâng booster | $7 | $143.64 |
| Video giảm thời gian tiến hoá | $7 | $9.58 |
| Xen kẽ Campaign | $4 | $187.55 |
| Xen kẽ Training | $4 | $117.60 |
| Banner | $0.40 | $88.20 |
| **Tổng trước chi phí** | | **$546.56** |

Tổng tính từ số chưa làm tròn. Theo bộ số này booster tạo khoảng 94% thu video tự chọn. Nếu không có booster, mô hình ước tính $427.06. Phần tăng thêm thực tính là **$119.51**, do thay thế khoảng $24.13 xen kẽ cùng vé. Giữ nguyên tỷ lệ thắng giữa nhóm đã xem và chưa xem chỉ là giả định. Chưa tính nghỉ 90 giây lan sang vé sau, tỷ lệ bỏ game, thuế, vận hành và ảnh hưởng tới mua Remove Ads.

| Tỷ lệ đồng ý khi có đề nghị | Lượt video booster hiện | Thu booster | Tăng sau trừ xen kẽ bị thay thế | Tổng quảng cáo |
|---|---:|---:|---:|---:|
| 10% | 6.840 | $47.88 | $39.84 | $466.89 |
| 30% | 20.520 | $143.64 | $119.51 | $546.56 |
| 50% | 34.200 | $239.40 | $199.18 | $626.24 |

Tại giả định cơ sở cần khoảng 58,9% đồng ý thì thu booster bằng hai vị trí xen kẽ cộng lại. Đây là điểm so sánh toán học, không phải chỉ tiêu ép người chơi đồng ý. Một lượt xem có giá trị khi người chơi thật sự dùng được tác dụng và muốn quay lại chơi tiếp.

### Thử nghiệm theo thứ tự

1. **Đo phòng hiện có.** Tách lần thử, số lần rơi ở từng chốt, nguyên nhân chết, thời gian từ ngắm đến thả, phần oxy còn lại và tỷ lệ lấy 3 sao. Chỉ từ người lớn đồng ý đo. Có chơi tay với người mới và người chơi quen. Không suy từ tuyến máy sang người thật.
2. **Thử đồ nhặt trước.** Dùng C09, C12, C17. So không booster với nhặt miễn phí, rồi tặng một lần nâng. Kiểm tra người chơi có hiểu vì sao đạt và có dùng được trước khi thắng. Không thêm cơ quan mới trong lượt thử này.
3. **Thử video theo nhóm riêng.** Giữ cơ quan và trợ lực nền như nhau. Nhóm đối chứng chỉ có tuyến nâng miễn phí, A đợi 5 giây, B không đợi. Chia ngẫu nhiên theo hồ sơ đủ điều kiện, không theo kết quả thua hay hành vi mua. Theo dõi tối thiểu một vòng D7 và đủ mẫu. Nếu nhóm chờ nhiều bỏ cuộc hơn mà thu ròng không vượt thì bỏ chờ.
4. **Thử cường độ xen kẽ.** So C04+ mỗi lượt thắng và mỗi hai bài Training với nhịp nhẹ hơn mỗi hai lượt thắng và mỗi bốn bài. Giữ chung giới hạn an toàn, nhóm người dùng và mức giá. Không thay độ khó trong lúc thử. Tách kiểm chứng thời điểm chào Remove Ads với chính sách giá.
5. **Thử banner theo bề mặt.** Từ danh sách tới Home rồi mới tới gameplay đã sửa bố cục. So tỷ lệ huỷ nhát kéo, bị đưa ra ngoài ứng dụng, người chơi tiếp tục và thời gian khung hình. Tắt riêng màn có rủi ro chạm nhầm. Không coi tỷ lệ click tăng đột ngột là thành công.
6. **Thử chờ tiến hoá.** Đo tỷ lệ đã đủ điều kiện → bắt đầu → quay lại nở → tiếp tục phòng kế. So thời gian chờ với bản không chờ. E1 và E2 giữ nhịp làm quen. Nếu giảm số người xem bé tiến hoá hoặc quay lại, rút thời gian trước khi mở rộng.

**Chỉ số chính** là thu ròng D7 rồi D30 trên toàn bộ hồ sơ được chia nhóm. Đối chiếu số vé hoàn tất, D1/D7, số người chơi phòng tiếp, tỷ lệ nhận đúng quà, số người dùng hiệu ứng, số lần mất thao tác, chi phí đổi popup và phản hồi bấm nhầm. Dừng nếu có lỗi sai tuổi, trừ nhầm tiền, mất tiến độ, thiếu quà earned, rơi do hết đồng hồ trong ad hoặc xuất hiện lượt xem ngoài ý muốn. Điều tra ngay nếu D7 giảm 1 điểm phần trăm hoặc tỷ lệ chơi tiếp giảm tương đối 3%. Đây là ngưỡng nội bộ để phát hiện rủi ro, không thay thế phân tích độ tin cậy.

**Dữ liệu cần thiết.** Ghi nhận từng bước thấy viên → nhặt → có bệ an toàn → có sẵn video → đồng ý → hiển thị → earned → đã cấp → dùng hiệu ứng → qua chốt → thắng → tiếp tục. Phân loại theo phòng, chốt, loại hỗ trợ, cách mở khoá, lý do bị chặn và nhánh thử. Không gửi hình pet, ngày sinh, tọa độ chạm hay ID thiết bị. Dùng đúng một nguồn số tiền cho mỗi impression và xác minh giao dịch store. Dữ liệu phân tích kiểm soát theo lựa chọn độc lập với quyền xem quảng cáo.

## 8. Điều kiện triển khai và kiểm thử

- Dùng vùng chạm thật, quét điểm theo quãng dịch chuyển liên tục như [LifeReef](../../../Studies/PetLife/Assets/LifeReef.cs). Loại lần dịch chuyển do Retry, spawn hoặc cứu hộ. Định danh một điểm bằng vé + vị trí. Tách mã lượt quảng cáo để chống nhận hai lần. Không lấy số lần hạt đi qua làm số lượt.
- Tách rõ trạng thái an toàn, đang mời, đang xem và chờ trả điều khiển. [LifeGlassLesson](../../../Studies/PetLife/Assets/LifeGlassLesson.cs) và [LifeGame](../../../Studies/PetLife/Assets/LifeGame.cs) có xử lý lấy lại focus. Không cho lớp này tiếp tục vật lý khi quảng cáo chưa đóng. Tạm dừng cả đồng hồ bám, oxy, cá, ray, camera, vật lý 32 hạt và input kể cả các bước dùng unscaled time. Khi đóng, khôi phục đúng trạng thái pause trước đó. Không nhân đôi nút hoặc nhát kéo.
- Kiểm nghiệm callback trước/sau close, mất focus, ứng dụng quay lại từ trang store, mất mạng, no fill, hai lần earned và ứng dụng bị hệ điều hành đóng. Xác nhận kết quả với mã phiên và lưu trước khi dùng. Nếu phải tải lại sau sự cố, khôi phục trợ lực chưa tiêu trong đúng vé, không mất quyền. Không hứa cấp quà khi chỉ nhận closed. Đọc [rewarded Unity](https://developers.google.com/admob/unity/rewarded). Dùng ad unit test trên máy thử.
- Chạy tuyến đủ 32 hạt, bộ sao ở các lần chơi lại, thùng kẹt, ngạt, cá cắn, vật lý 30/60 Hz và thử ngẫu nhiên trước và sau. So E0, E1, E10, màn dọc hẹp, tablet, iOS và Android. Chơi không trợ lực, trợ lực miễn phí, nâng đủ, bỏ dở. Xác minh C01–03, xác nhận thanh toán thử và khôi phục quyền. Không lấy kiểm thử tài liệu thay cho bản dựng.
- Khi bắt đầu sửa từng phòng, cập nhật hồ sơ hiện có theo [mẫu cấp độ](../../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md), lưu hình trước/sau, đường giải chuẩn, đường sai và phục hồi. Kế hoạch này chỉ đề xuất thay đổi ở phòng đã tồn tại.

**Gói thử đề nghị duyệt.** Bắt đầu C09, C12 và C17 với trợ lực có thể dùng miễn phí, hai biến thể A/B và quảng cáo thử. Tiếp theo mới kết nối đếm lượt, banner có vùng riêng, popup một lần và lịch ủ. Giữ cờ tắt độc lập. Chưa nạp ngân sách, bật chiến dịch, đổi SDK hay phát hành.
