# COghe · Chứng cứ, rủi ro và thứ tự làm

[Thiết kế game](../COGHE_PET_LIFE_GDD.md) · [Cơ thể và ký ức](EVOLUTION.md)

**Ngày 16/12/2026.** Kết quả trong mục 1–2 là phép thử quy tắc bằng Node, không phải thời lượng đo từ người chơi. Các mục sau là kế hoạch. Chưa thay đổi scene, mã Unity, app đang phát hành hay dữ liệu game trên máy.

## 1. Bảng cân bằng chạy lại được

Từ gốc repository, dùng Node 18 trở lên. Hai tệp không yêu cầu npm hay kết nối mạng.

```sh
node PLANS/pet-life/balance.cjs
node PLANS/pet-life/genome.cjs
```

[Mô hình tiến trình](balance.cjs) giả định chăm trước mỗi cụm tối đa hai lượt, phân bố cụm đều trong ngày. Nếu có thanh dưới 75 thì dùng táo, tắm, nắng và bóng đến ít nhất 75. Khi đủ số lượt mới mà sức khoẻ dưới 60, chăm lại. Không dùng quảng cáo, không mua thức ăn, không dùng giấc thường trong các lịch cơ sở. Bốn môn luân phiên, +1 cho môn phụ yếu nhất. Tiến hoá ngay khi đủ. Mỗi lần thất bại trong mô hình là **bỏ cả lượt tính phí**. Hụt rồi Retry và thắng vẫn là một lượt thành công. Giờ tiêu trong phòng và bài tập coi là nhỏ so với khoảng giữa hai phiên. Lịch 1 lượt/ngày vẫn làm 2 lượt trong ngày đầu.

| Lịch | E1 | E2 | E3 | E4 | E5 | E6 | E7 | E8 | E9 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 lượt/ngày sau buổi đầu | 1 | 9 | 24 | 44 | 69 | 99 | 139 | 185 | 239 |
| 2 lượt/ngày | 1 | 5 | 13 | 23 | 35 | 50 | 70 | 93 | 120 |
| 3 lượt/ngày | 1 | 4 | 9 | 15 | 24 | 34 | 47 | 62 | 80 |
| 4 lượt/ngày | 1 | 3 | 7 | 12 | 18 | 25 | 35 | 47 | 60 |
| 6 lượt/ngày | 1 | 3 | 5 | 9 | 13 | 19 | 24 | 31 | 40 |
| 8 lượt/ngày | 1 | 2 | 5 | 8 | 13 | 18 | 23 | 30 | 38 |
| 4 lượt/ngày, mỗi lượt thứ tư bỏ dở | 1 | 4 | 9 | 15 | 24 | 34 | 47 | 62 | 80 |
| 4 lượt/ngày, chỉ chọn Linh hoạt và bù yếu | 1 | 3 | 7 | 12 | 18 | 25 | 35 | 47 | 60 |
| 4 lượt/ngày, chi ngay 2/5 Drops | 1 | 3 | 7 | 12 | 18 | 25 | 35 | 47 | 60 |
| 4 lượt/ngày, chi 3/5 Drops, lấy cả quỹ | 1 | 4 | 10 | 17 | 27 | 38 | 53 | 70 | 90 |

**Kết luận.** Mục tiêu 2–3 tháng cần khoảng ba hoặc bốn lượt thắng mỗi ngày. Nếu thực tế chỉ có hai, giả định hiện tại chậm hơn mong muốn một tháng. Khi đó thử phương án một lượt chăm và tập đôi mỗi ngày có thưởng thêm một suất luyện đầy đủ, gồm cả điểm, tiền và tinh thạch. Đo trước khi áp dụng. Không chỉ giảm giá tinh thạch vì còn sàn, tổng điểm và XP. Với người tập nhiều, trần XP/ngày ngăn việc lớn vượt quá nhanh. Không có hạn chót hoặc đặt lại chuỗi ngày.

**Ca cố tình làm hỏng.** Cố định mọi điểm phụ của Linh hoạt vào Sáng tạo thì hai môn còn lại mãi bằng 0, sau 365 ngày vẫn E1. Thay bằng bù môn thấp nhất, cùng lịch qua E9 ngày 60. Để người chơi chọn lại môn phụ nếu thích, ghi rõ môn nào còn thiếu điểm. Theo đường 4 lượt/ngày, 3 Drops trong quỹ mỗi lượt đủ đúng giá cả chín kỳ.

**Kiểm tra biên có trong script.** Mốc No 24/25, Năng lượng 11/12, thua không thưởng, giới hạn 80 XP trong 24 giờ, không nhảy hai kỳ liền, không cấp tinh thạch sau E9. Đánh thức trước hạn, hoàn tất khi đã đóng app, callback lặp và callback của giấc trước tới giấc sau. Vắng 71 giờ và 72 giờ, đủ thời gian nhưng thanh chưa cạn, quay lại phút 59 hoặc 60, quay lại trễ bảy ngày, chặn quảng cáo trong phục hồi. Tình huống thực tế của mô hình ở phiên hai còn Vui 18, chơi xong mới đạt 58 nên phải cho vuốt miễn phí lên 78. Script gộp các cử chỉ vào một thao tác giả lập. Chưa xác thực chạm, SDK quảng cáo, đồng hồ hệ điều hành hoặc phục hồi file thật.

## 2. Độ đa dạng có thể và chưa thể chứng minh

[Thử quy tắc sinh dáng](genome.cjs) kiểm tra bốn hệ thuần, sáu cặp lai, cân bằng, các biên 1.000 / 1.400 / 2.800, đổi nắng và kiểu đón bóng mà vẫn giữ cùng trọng số. Với hai lượt đầu, bốn môn cho 16 thứ tự. Bốn thứ tự trùng môn thành bốn hệ thuần, 12 thứ tự khác môn ra cả sáu cặp lai. Chơi thêm đủ bốn môn trước khi chốt E1 có thể ra cân bằng.

Giữ nguyên hồ sơ E4 Dơi lụa trong phụ lục và thay 10.000 khoá nở từ 0 đến 9.999 dạng hex đủ 128 bit. Khi chỉ đếm khung, râu, đuôi và mép chi, có 400 tổ hợp, nhóm đông nhất 38. Khi thêm góc xoè, lệch bên và độ cong đuôi, có **9.995 bộ thông số**. Không đếm khoá nở, đốm má, màu hay tên. Năm trường hợp vượt số bộ khác nhau đã đủ bác bỏ cam kết duy nhất tuyệt đối, kể cả trước khi chặn hình lỗi.

Đây là đo sự khác biệt của **dữ liệu**. Script chưa dựng da 3D, xử lý xuyên chi, điều khiển, chuyển động, đồ đội, chọn mẫu dự phòng hay kết quả khác nhau bằng mắt. Nhãn trưởng thành và ký ức cần được dựng thật. Ba góc gần nhau có thể nhìn như một. Khi cả bốn môn luôn đều, phải thử riêng nhánh cân bằng E2–E9. Khi luôn Linh hoạt, thử riêng cùng họ qua chín lần. Cả hai cần đổi đường viền và công năng chứ không chỉ tăng kích thước.

## 3. Bản nền có gì, dùng ra sao

| Nguồn | Có sẵn | Cách khai thác trong Pet |
|---|---|---|
| [HomeItems](../../Assets/_Game/Venom/Runtime/Home/COgheHomeItems.cs), [Toys](../../Assets/_Game/Venom/Runtime/Home/COgheToys.cs), [Snacks](../../Assets/_Game/Venom/Runtime/Home/COgheSnacks.cs) | 14 đồ vật, 5 đồ chơi từ bài Hiểu COghe, 5 món tính Drops | Dùng lại hình, tiếng và phản ứng. Tạo bảng mở riêng theo Lv chăm. Giường và bóng dùng từ đầu. Đồ ăn tăng No. Tách táo mới khỏi bi thép cũ |
| [HomeRoom](../../Assets/_Game/Venom/Runtime/Home/COgheHomeRoom.cs), [tính cách](../../Docs/Personality/COghe/README.md) | Một phòng, nhìn theo, mắt, nặn hình, tương tác | Làm năm bối cảnh 3D có điểm neo dụng cụ. Một thân sống xuyên phòng. Ngắt hoạt ảnh chờ khi chạm. Dùng [Hiểu COghe](../../Assets/_Game/Venom/Runtime/Home/COgheBonus.cs) như lời mời |
| [Energy](../../Assets/_Game/Venom/Runtime/Home/COgheEnergy.cs), [UI](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.cs), [chi phí lúc thắng](../../Assets/_Game/Venom/Runtime/Product/COgheProductUI.Shop.cs) | Bản cũ dùng chung no và năng lượng, trừ sau khi thắng, Home có khóa | Tạo điểm vào Pet riêng, không phụ thuộc Boss. Chặn việc trừ hai lần, khóa đồ chơi khi đói và dừng đi bộ theo cơ chế cũ. Không dùng catalog Spatial cho Pet |
| [Shop](../../Assets/_Game/Venom/Runtime/Shop/COgheShop.cs) và [save](../../Assets/_Game/Venom/Runtime/VenomCampaignSave.cs) | Tiến độ và đồ cũ lưu theo ID, ba thẻ cũ | Mô hình mới dùng khoá riêng, không tái sử dụng ba điểm thẻ làm bốn môn. Không ghi đè save game cũ |
| [Quyền riêng tư](../../Assets/_Game/Venom/Runtime/Shop/COghePrivacy.cs), [Ads](../../Assets/_Game/Venom/Runtime/Shop/COgheAds.cs), [quyền lợi](../../Assets/_Game/Venom/Runtime/Shop/COgheEntitlements.cs) | Kiểm tra quyền theo nhóm tuổi, consent, quảng cáo có sẵn và Plus | Không bật SDK mới. Giữ giới hạn cũ, gồm 9–12 không xem quảng cáo toàn màn hình, tuổi chưa rõ không quảng cáo. Nếu dùng Plus thì nhận thưởng tức thì theo quyền đã có. Không chuyển SKU hay xác nhận quyền mua chéo giữa hai app |
| [Lõi 32 hạt](../../Assets/_Game/Venom/Runtime/CohesiveOrganism.cs) | Có ở nền phát hành, trùng bản main đã kiểm tra | Giữ nguyên hợp đồng lực, số hạt và bộ giải của sân tập. Thử lớp chi phụ riêng ở nhà |
| [Comic Particle Lab](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/Verification/ComicParticleLab), [Slime](https://github.com/aurora-teamplayer01/GravityBox/tree/8223e30e9354100915e439121fa9e1d95ab98720/Docs/Verification/COgheSlimeProduct) | Nguyên mẫu riêng trên main, chưa nằm trong nền phát hành | Nhập có chọn lọc kèm dependency và test. Không kéo cả main hay đổi luồng phát hành. Viết bộ chọn riêng theo ID ổn định thay vì yêu cầu cả 20 scene |

**Ranh giới sản phẩm.** Khi dựng bản thử cài song song, dùng định danh thử riêng, lưu riêng, quảng cáo giả và chỉ tài sản dùng được. Chưa đổi bundle, SKU hay tên chính thức. Không suy ra rằng cần chuyển dữ liệu giữa hai app. Nếu sau này chọn cập nhật app cũ, phải lập kế hoạch chuyển đổi có bản sao và kiểm chứng giữ đồ cùng quyền mua.

### Cơ thể hạt trên điện thoại

Lõi 32 hạt quan hệ đàn hồi ở 120 Hz quyết định khối lượng và hình dạng. Lớp da render dựng lại từ hạt, có thể dùng lưới động để GPU vẽ. Không yêu cầu làm một mẫu 3D cố định cho mỗi biến thể. Hạt phụ tạo độ quán tính cho chi, không tăng số hạt phải lọt qua cửa. Vật liệu hai đến ba bậc sáng, viền rõ, giữ bóng tiếp xúc, một đèn chính đổ bóng. Hậu cảnh lùi độ tương phản. Đọc [quy tắc hình ảnh](../../Docs/ArtDirection/COghe/STYLE_RULES.md) và [quy tắc level](../../Docs/COGHE_LEVEL_DESIGN_RULES.md) trước khi sửa gameplay.

| Khu vực | Hạt lõi | Hạt phụ thử nghiệm tối đa | Khi ngân sách khung hình thiếu |
|---|---:|---:|---|
| Sân tập mọi kỳ | 32 | 0 hạt va chạm bổ sung | Giữ dấu mặt, thân, gân và chuyển động ngắn. Thu gọn chi khi chui khe. Không thay tick hay lực |
| Home E0–E1 | 32 | 0 | Dùng nếp gấp trên lớp da dựng từ hạt lõi |
| Home E2–E5 | 32 | 16, bốn chuỗi bốn hạt | Giữ đường viền, gộp các ngọn theo chuyển động gốc |
| Home E6–E9 | 32 | 32, tám chuỗi bốn hạt | Giảm chi tiết chuyển động ở ngọn, giữ khung, màu và cử chỉ. Cố định mức đã chọn khi đang kéo |

64 tổng là **trần thử**, không phải 64 vật thể va chạm toàn phần. Ngoại hình đã lưu không phụ thuộc máy. Không để chi tiết chỉ có ở máy mạnh trở thành điều kiện điều khiển. Tránh giải tương tác mọi cặp hạt phụ. Ánh xạ mực theo miền chuẩn của thân, phân tách nguồn hạt phụ khỏi 32 ID. Không để skin gốc của bản thử Home vốn chưa xử lý được hõm sâu hoặc tách khối thay thế bộ hiển thị trong khe trước khi có bằng chứng.

Bản thử cũ trên Mac M5 ở 450 × 800 đạt khoảng 59,6–59,8 FPS cho 32/48/64 hạt trong các đoạn đo ngắn. Chưa có kết quả điện thoại cho Pet. Đo OPPO, iPhone và tablet thật 20 phút mỗi cấu hình, cùng seed và động tác, ghi độ phân giải, nhiệt, FPS, p50/p95/p99, GC, bộ nhớ, chi phí khung khi bắt đầu kéo, đổi phòng và E9. Mục tiêu đầu p95 ≤20 ms cho cấu hình 60 FPS, ≤35 ms cho cấu hình 30 FPS. Nếu không đạt thì bớt chi phụ và chi tiết nền, đo lại. Mọi bài tập phải giải giống nhau ở cả hai.

### Dữ liệu và giao dịch

- Một bản ghi phiên bản mới gồm khoá nở, Lv/XP, bốn thanh và số dư XP, dấu thời gian nhận XP, lần chăm cuối, mã giấc, phiên phục hồi, mốc hẹn, tiến độ tắm, điểm bốn môn, điểm lần chốt trước, lượt có thưởng, món sở hữu, ví, quỹ, album và mực phủ.
- Lưu cả công thức đã giải cùng ID chi, điểm neo, màu gốc, kiểu phản xạ, phiên bản bộ sinh và tóm tắt ký ức. Hành vi có thể dựng lại từ vài tham số. Không quay video liên tục trong nền.
- ID duy nhất cho lần chăm, lượt tập, giấc ngủ và lần lột xác. Tạo bản ghi mới, kiểm tính hợp lệ, ghi tạm, thay nguyên tử và giữ bản gần nhất còn đọc được. Không ghi dở giữa trừ phí và thêm dáng. Nếu app tắt sau ghi, mở lại ở bước diễn hoặc bỏ qua. Không phát lại phần thưởng từ album.
- Đồng hồ UTC cho thời gian rời game, đồng hồ liên tục khi đang mở. Không cộng hai lần khi ứng dụng trở lại. Lùi giờ không hồi hay trừ ngược. Cú nhảy giờ bất thường cần thử riêng, ưu tiên giữ cá thể và tránh phạt nhầm. Không dùng mã quảng cáo, tuổi hoặc IP để tạo thú. Bảo vệ file cục bộ và thử khôi phục trước khi hứa chuyển máy. Xóa app vẫn là rủi ro nếu chỉ có save trên thiết bị.

## 4. Thứ tự thực hiện và các câu hỏi nghiệm thu

| Bước | Bàn giao | Điều phải chứng minh để đi tiếp |
|---|---|---|
| A · Một bé có trí nhớ | Home, thân 32, táo, kéo và bóng. Lưu hướng, độ cao và nhịp | Đóng/mở vẫn nhận ra đúng cá thể. Râu, mắt, da theo thân, không xuyên hoặc rung |
| B · Một buổi đầu | Bốn thanh, các phòng, bốn trò gốc, E1 và album | Người mới tự chăm và lột xác trong 10 phút. Không cần quảng cáo, tiền thật hay kết nối mạng. Thu đủ 10 đường đơn/lai và ca cân bằng |
| C · Nuôi thử một tuần | E2–E3, trống, kèn, S5/S6/S13, hai phiên hồi sức. Có hồ sơ thử riêng cho các ngày xa | Về muộn vẫn cứu được, không mất XP. Môn chuyên không kẹt, thử được cả chăm chủ động và ngủ qua đêm |
| D · Thử sức tạo hình | Một tuyến E0–E9 mẫu, bộ so bóng, toàn bộ cấu hình hạt, kiểm tra bốn bài Slime với mọi dáng | Cùng một họ vẫn phải trưởng thành rõ qua từng kỳ. Chi gập khi vào khe. Không thay kết quả bài tập hoặc chi phí theo loại máy |
| E · Mở rộng có kiểm soát | Các tuyến còn lại, 3 bài Slime bổ sung, trò mới, kho đồ và album hoàn chỉnh | Có dữ liệu dùng thử, không còn lỗi mất save, chi trùng, đường cụt hoặc yêu cầu xem ads để chơi. Chốt các quyết định thương mại riêng |

**Buổi thử nhỏ đề nghị.** 12 người mới, chia 6 cặp. Một nửa cùng môn nhưng khác cách chăm, nửa còn lại cùng giống và khác môn. Không gợi ý mục tiêu hình thể. Ghi nhận có thể tự chạm đúng hoạt động trong 30 giây, thời gian tới E1, số người tự quay về thử món đồ cũ. Mục tiêu ban đầu ≥9/12 đạt E1 trong 10 phút và ≥8/12 tự thử đồ cũ. Sau một ngày, cho chọn bé của mình trong bốn bóng cùng họ, không mũ hay màu. Mục tiêu ≥9/12 nhận đúng. Mẫu nhỏ chỉ để tìm chỗ hỏng. Khi có trẻ tham gia, dùng buổi thử có người giám hộ và quan sát chủ động, không bật thêm theo dõi.

**Kiểm thử trước khi mở rộng.** Với mỗi kỳ và họ, dựng cả góc trước và 3/4 ở 96 px trên tối thiểu 10.000 mẫu phân tầng. Bỏ màu, đạo cụ và FX. Đánh dấu cặp có giao trên hợp của hai bóng >0,93 ở cả hai góc để xem lại. Test kéo hết biên, chui, bẹt, ăn, đội mũ, giũ sau tắm, hai kiểu ngủ và phục hồi giữa tương tác. Khi tạo màn thật dùng [mẫu hồ sơ](../../Docs/LevelDesign/COghe/LEVEL_TEMPLATE.md), đường giải từ input, kiểm tra đi lạc, thử lại và chạy 30/60 FPS. Tài liệu này chưa tạo thêm màn Unity.

**Các ca phải phá thử.** Mất điện lúc ăn món trả phí, khi nhận thưởng cùng lúc nền app, ở khung cuối lột xác và lúc xem lại album. Giấc A nhận callback khi giấc B đang chạy. No 89 so với 90. Mở lại sau hàng tuần lúc còn ở bước lau khăn. Vui 0 và không sở hữu đồ chơi trả phí. Người chơi từ chối mọi quyền tùy chọn, không có quảng cáo hoặc bị giới hạn tuổi. Đổi giờ máy lúc ngủ, đổi múi giờ và cập nhật danh mục thân. Đo lại sau mỗi thay đổi ảnh hưởng vật lý.

**Điều kiện dừng.** Nếu bé chỉ khác màu, tăng khác biệt hình khối và phản xạ trước khi thêm kỳ. Nếu người chơi thấy cảm xúc làm hỏng lệnh, bỏ phần giảm hỗ trợ và thử lại với diễn xuất ở sảnh. Nếu S1 lặp để lấy thưởng lấn át mọi môn, ưu tiên biến thể ngắn và mục tiêu đồ chơi tự chọn trước khi tính tới giảm thưởng. Nếu người chơi nhanh chóng thoát sau lột xác, thử lại đoạn bé chủ động cầm món đồ lên. Không tăng thêm thông báo để che vấn đề.
