# COghe · Campaign và Linh hoạt

**18/12/2026 · Pet Life** · [21 ảnh Unity](review.html) · [Kiểm thử](checks.txt) · [Mô phỏng ngày](progression.csv) · [Mô phỏng một phiên](session.csv) · [C11–C30](../../../../PLANS/pet-life/CAMPAIGN_EXPANSION.md)

## Thử nhanh

- iOS dùng `python3 Tools/build-pet-life.py --ios --campaign-lab` trước khi ký bản thử. macOS dùng `python3 Tools/build-pet-life.py`, sau đó mở `Builds/COghePetLife/COghe - Campaign Lab.command`.
- Bé E4 gắn nhãn **Trial** chỉ tồn tại trong RAM, mở 10 phòng và hạng đầu của cả 5 trò. Điểm, năng lượng và thưởng của bé này vẫn theo đúng luật. Chọn **Settings → Return to my pet** để về hồ sơ thật. Từ cài đặt có thể quay lại bằng **Try all 10 rooms**. Đóng hẳn bản thử để tạo lại bé mẫu. Bản build thường không mở vào chế độ này.
- **Campaign** nằm giữa Train và Evolve. Mọi phòng đều dùng một ngón kéo ngược hướng muốn bật rồi thả. Nhắm khi COghe đang bám, nhìn hướng mũi tên và thanh lực. Nút vàng nhận va chạm, thùng di chuyển khi COghe bật vào. Không phải giữ tay canh bệ ngang.
- Thử liên tục C07 → [C08](../../../LevelDesign/COghe/PetCampaign/C08.md) → [C09](../../../LevelDesign/COghe/PetCampaign/C09.md) → [C10](../../../LevelDesign/COghe/PetCampaign/C10.md). Có thể vào thẳng từng phòng bằng hồ sơ Trial. Thử lại sau khi kích hoạt nút đầu tiên, quan sát cửa khoá lại và mức năng lượng không bị trừ thêm.
- **Train → Agility** có 5 trò mới. Thử nén và nhả, chạm món bay, vuốt theo nhịp, trượt đỡ bóng và tạo dáng trước máy ảnh. Hoàn thành mỗi hạng để thấy thêm thử thách. Candy Vault vẫn có lối vào riêng.

## Kết quả

Lượt này chạy lại Campaign, bài thao tác và chơi lại, Linh hoạt, 21 bài tập và các bộ kiểm thử mô hình. Các hàng về UI, đoạn phim mở đầu, kinh tế và album giữ kết quả lần trước cho những phần không thay đổi.

| Phép thử | Bằng chứng |
|---|---|
| `PetPlayer.sh campaign` | Chơi từ bản đồ qua đủ 10 phòng kính. Từng lần thoát kiểm tra đủ 32 hạt, camera bám khi di chuyển, giữ khung khi kéo, chỉ cộng XP một lần. Tổng 164 XP. Hồ sơ thử nạp đủ điều kiện chăm sóc và luyện tập giữa các màn. |
| `PetPlayer.sh campaign-controls` | C08–10 được chạy riêng ở 60 Hz (430 × 932) và 30 Hz (768 × 1024). Chạm một nút vàng, thử lại từ HUD rồi giải trọn phòng. Cùng ID lượt, mạch đặt lại, không tốn thêm năng lượng. Đây là nhịp mô phỏng Unity, không phải số FPS đo trên điện thoại. |
| 3 kịch bản chạy lại | Hai tuyến hạng cao với sao và một tuyến E9. Số lần kéo và số đệm từng phòng ở [nhật ký](checks.txt) là kết quả chạy thử, không phải số thao tác tối thiểu. |
| `intro`, `intro-tablet` | Xem hoặc bỏ qua intro. Ba lần thoát kính → đói → chăm → E1 → C04 → Smash Lab → nắng → E2. Trước khi chăm có 24 XP, 0 Drops. Sau C04 có 50 XP, 2 Drops. Sau lượt tập có 12 Drops. E2 còn 6 Drops. |
| `agility`, `agility-tablet` | Cả hai bố cục hoàn thành 20 hạng. Mỗi lượt chạy kiểm tra cùng 3.840 tình huống với nhiều tốc độ khung hình, chạm, thử lại, âm thanh và trả thưởng. Không cộng trùng hai bộ tình huống. |
| `mini-games`, `lessons` | 16 thử thách cũ trên hai bố cục. Kiểm thử bài tập ghi nhận 21 bài của ba hệ còn lại, 115 lần nhận thưởng. |
| `ui`, `rhythm`, `memories` | Home, cài đặt, chăm, bảng luyện tập, XP, ngủ, đèn nắng, thành tích, E9, album và xuất ảnh đều đạt trên hai bố cục. |
| `PetCampaign.sh`, `PetGlassIntro.sh`, `PetLife.sh` | 8.779, 9.176 và 191.955 kiểm tra. Có lượt dở, nhận thưởng lặp, đổi thứ tự tập trước hoặc sau C04, 40 vòng ôn xen kẽ, nâng cấp save và giới hạn lực. |
| `PetDays.sh`, `PetCareHistory.sh`, `PetGestures.sh`, `PetStarRoutes.sh` | Kiểm tra đổi ngày, giấc ngủ, lịch sử chăm, cử chỉ và 220 bố trí sao từ hai bản ghi bay. |
| `PetTrainingEconomy.sh` | Chia phiên trong ngày và ngủ mỗi tối. Với 2, 4, 6 và 8 lượt thắng một ngày, E9 lần lượt ở ngày 90, 67, 53 và 44. Lịch 4 lượt có 1.920 XP từ Campaign trên tổng 3.052 XP, khoảng 62,9%. |
| Nâng cấp bản sao ngoại tuyến | Đọc, ghi và mở lại bản sao cũ tại E1. Số trang album, chỉ số, XP, danh tính, tiền, tinh thạch và các phòng đã qua giữ nguyên. C04 cho 20 XP và hai trò E1 đã mở. Không đưa tệp lưu của người chơi vào repo. |

Kịch bản chạy từ thư mục gốc bằng `bash Tools/Tests/PetPlayer.sh <tên>` hoặc `sh Tools/Tests/<tên>.sh`. Các thử nghiệm mô hình dùng đồng hồ giả. Tốc độ tiến hoá có thể thay đổi theo thời gian chơi, số lần thua, số lượt bỏ và cách chăm. Chưa có dữ liệu từ người chơi mới để xác nhận các mốc 5 phút và 10 phút.

Ảnh và các đường giải trên lấy từ Unity macOS. Bản iOS được build và ký, cài thành công qua Xcode vào ứng dụng thử COghe trên iPhone 13 Pro Max. Không dùng kết quả trên Mac thay cho số đo khung hình hoặc cảm giác vuốt trực tiếp trên iPhone.
