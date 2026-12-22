# COghe từ E0 tới E10 · Ink Lab

[Ảnh từ Unity và so sánh tương tác](review.html) · [Thiết kế](../../../../PLANS/COGHE_PET_LIFE_GDD.md) · [Quy tắc tiến hoá](../../../../PLANS/pet-life/EVOLUTION.md)

## Chơi thử trên macOS

Mở `Builds/COghePetLife/COghe - Ink Lab.command` để vào thẳng phòng nhuộm với E0. Mở `COghe - Grown Pet.command` để thử trên E10. Hai phiên này dùng dữ liệu tạm. Dùng `COghe.app` khi muốn giữ màu sau khi thoát.

Trong Home, chạm bảng màu bên cạnh quyển sổ. Kéo lọ lên da, giữ ngón tay để loang màu rồi thả. Cũng có thể chọn lọ rồi nhấn vào vị trí muốn tiêm. Tối đa bốn màu trên 32 hạt. Khi đầy, chọn lọ thứ năm, chỉ ô muốn thay rồi mới tiêm. Undo phục hồi một nét, kể cả màu đã thay. Reset đưa bản thử về mực đen. Done lưu vào hồ sơ. Quay lại bỏ bản thử.

## Hình ảnh và dữ liệu

- E0 có mắt trắng, thân thấp, hai râu cảm giác. E1 là hình thái sơ sinh trước đây. E10 dùng bậc trưởng thành cũ. Giữ 12 dòng cơ thể và 32 điểm vật lý, không đổi điều khiển Campaign.
- Tham chiếu từ nhánh `codex/alien-pet-escape-release`. Chế độ C trong `COgheGlassDepthStudy` sử dụng `Art/GlassDepth/B creature.mat`. Màu gốc RGB (0,022 · 0,030 · 0,035), metallic 0,20, smoothness 0,68. Phòng Pet Life dựng ánh phản chiếu bằng shader riêng. Cường độ và vị trí của vệt sáng có thể khác bản Google Play.
- Dùng trực tiếp 12 công thức từ `COgheInks.Catalog`. Tỷ trọng bốn màu được lưu cho từng hạt. Các màu trong dùng trộn alpha khi độ trong trung bình vượt 0,02. Màu mắt và răng được vẽ sau lớp mực.
- Hồ sơ v11 lưu tỷ trọng chính xác của từng hạt trên từng trang. Các bản trước giữ cấp, gen, ví, tiến độ và màu cũ. Cùng số E có thể trông trẻ hơn so với bản trước vì game dựng lại ngoại hình theo thang mới. Mở album để xem màu tại thời điểm tiến hoá. Máy ảnh trên trang mới nhất cho chọn giữa màu lúc nở và màu hiện tại.

## Kiểm thử ngày 18/12/2026

| Phép thử | Kết quả |
|---|---|
| `PetInk.sh` | 393 kiểm tra. Dữ liệu 12 màu qua 10 lần tiến hoá, tải lại, lỗi ghi thiếu, khôi phục bản dự phòng. Tệp mẫu 10.111 byte dưới giới hạn 16.384 byte. |
| `PetLife.sh`, `PetCampaign.sh` | 201.493 và 11.008 kiểm tra. Có hồ sơ v10 đã đạt E9, kiểm tra gen và chỉ số khi nâng cấp. Lịch mô phỏng 2 phòng và 2 bài tập thắng mỗi ngày đạt E9 ngày 66 và E10 ngày 91. |
| `PetDays.sh`, `PetCareHistory.sh`, `PetGlassIntro.sh`, `PetGestures.sh`, `PetTrainingEconomy.sh` | Đạt kiểm thử ngày nuôi, lịch sử chăm, mở đầu, thao tác và kinh tế. |
| `PetPlayer.sh ink` | Đạt trên cửa sổ 430 × 932 và 768 × 1024. Tiêm từng lọ, kiểm tra tiếp xúc, chất trong, 4 màu, đổi màu thứ 5, Undo, Reset, Done, quay lại, tiến hoá, ảnh đôi và tiêm Galaxy trên E10. |
| `PetPlayer.sh story`, `motion`, `memories` | Đạt 10 hoạt cảnh lột xác, tua lại, bỏ qua, giảm chuyển động, ảnh PNG và 1.056 góc kiểm tra chân dung trên mỗi tỷ lệ. |
| `PetPlayer.sh forms`, `care-forms` | Đạt 44 ảnh lớn lên, 30 đối chiếu E10 và 12 dòng × 5 kiểu chăm qua E1–E10. Kiểm tra 480 góc trưởng thành và 480 góc ghép đôi. |
| `PetPlayer.sh intro`, `campaign`, `adult-slime` | Đạt từ intro tới E2 và cả 10 phòng kính trên hồ sơ mới lẫn E10. Giữ thao tác kéo ngược rồi thả. |
| Evolution Lab | 150 ảnh gồm 12 dòng ở bốn mốc, 100 cá thể và một cặp đối chứng. Không ghi nhận trùng hoàn toàn đường viền. 8 trong 4.950 cặp ở nhóm 100 có độ trùng trên 92%. |

Các lệnh kiểm thử nằm trong `Tools/Tests`. Ảnh là ảnh chụp Unity trên macOS. Các mốc cao dùng hồ sơ thử tăng tốc. Chưa đo FPS hay màu trên màn hình điện thoại thật cho bản này.
